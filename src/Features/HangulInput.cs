using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Nalasmalssami.Util;
using TMPro;
using UnityEngine;
using Regex = Il2CppSystem.Text.RegularExpressions.Regex;

namespace Nalasmalssami.Features
{
    /// <summary>
    /// 핵심 기능: 태그 입력 칸에서 한글이 지워지지 않게 한다.
    ///
    /// 원인(게임 디컴파일로 확인): 태그 창(EditTagWindow)의 입력 칸은 ValidationInputField이고,
    /// 글자가 바뀔 때마다 ValidationError(입력값 검사)가 "허용 문자 목록"에 없는 글자를
    /// 정규식(_replacer)으로 지워 버린다. 이 목록은 프리팹에 저장된 _validationType에서 만들어지는데,
    /// 태그 칸은 영문·숫자 위주라 한글이 즉시 삭제된다.
    ///
    /// 해결: 태그 창이 열릴 때(Show 직전) 그 입력 칸 하나의 _validator/_replacer만
    /// "게임 기본 목록 + 한글 범위"로 바꿔 끼운다. 닉네임 칸 등 다른 입력 칸은 건드리지 않는다.
    /// 정규식은 게임 쪽(Il2CppSystem) Regex로 만들어야 게임 코드가 쓸 수 있다.
    /// </summary>
    internal static class HangulInput
    {
        // 한글 자모(1100–11FF), 호환 자모(3130–318F, 입력 중 'ㄱ','ㅏ' 같은 낱자), 완성형 음절(AC00–D7A3),
        // 확장 자모 A/B(A960–A97F, D7B0–D7FF).
        private const string HangulRanges = @"ᄀ-ᇿ㄰-㆏ꥠ-꥿가-힣ힰ-퟿";

        // 가나(3040–30FF), CJK 기호(3000–303F), 한자(4E00–9FFF, 3400–4DBF), 전각 문자(FF00–FFEF)
        private const string CjkRanges = @"　-〿぀-ヿ㐀-䶿一-鿿＀-￯";

        // TMP 자체 검사 중 한글을 막는 종류(영문·숫자만 받는 Alphanumeric 등)
        private static readonly HashSet<TMP_InputField.CharacterValidation> HangulBlockingValidation = new HashSet<TMP_InputField.CharacterValidation>
        {
            TMP_InputField.CharacterValidation.Alphanumeric, TMP_InputField.CharacterValidation.Regex, TMP_InputField.CharacterValidation.EmailAddress,
        };

        private static readonly Dictionary<int, int> OriginalLimits = new Dictionary<int, int>();
        private static readonly Dictionary<int, TMP_InputField.CharacterValidation> OriginalValidation = new Dictionary<int, TMP_InputField.CharacterValidation>();
        private static bool _gameSettingsLogged;

        /// <summary>지금 열려 있는 태그 창과 그 입력 칸(없으면 null).</summary>
        internal static EditTagWindow CurrentWindow { get; private set; }
        private static ValidationInputField _currentInput;

        private static IMECompositionMode? _imeBefore;

        // 디버그: 직전 프레임의 입력 칸 글자/조합 중 글자 — 바뀔 때만 기록
        private static string _lastText;
        private static string _lastComposition;

        public static string Enable()
        {
            var show = AccessTools.Method(typeof(EditTagWindow), nameof(EditTagWindow.Show), new[] { typeof(TagComponent) });
            var save = AccessTools.Method(typeof(EditTagWindow), nameof(EditTagWindow.Save));
            var close = AccessTools.Method(typeof(EditTagWindow), nameof(EditTagWindow.Close));
            if (show == null || save == null || close == null)
            {
                return "EditTagWindow.Show/Save/Close 를 찾지 못함(게임 버전 변경?)";
            }

            // Show 앞(prefix): 입력 칸에 원래 태그 글자가 들어가기 "전에" 검사 규칙을 바꿔야
            // 이미 한글로 달린 태그를 다시 열었을 때도 지워지지 않는다.
            // Show 뒤(postfix): 게임 Show가 최대 글자 수를 자기 값으로 다시 정하므로 사용자 값은 그 뒤에 한 번 더 넣는다.
            Plugin.Harmony.Patch(show, prefix: new HarmonyMethod(typeof(HangulInput), nameof(ShowPrefix)),
                postfix: new HarmonyMethod(typeof(HangulInput), nameof(ShowPostfix)));
            Plugin.Harmony.Patch(save, prefix: new HarmonyMethod(typeof(HangulInput), nameof(SavePrefix)));
            Plugin.Harmony.Patch(close, postfix: new HarmonyMethod(typeof(HangulInput), nameof(ClosePostfix)));

            // 창이 열린 채로 F12에서 바꿔도 바로 적용
            Settings.OnChanged(() =>
            {
                try
                {
                    if (_currentInput != null)
                    {
                        Apply(_currentInput);
                        _currentInput.ValidateCurrentInput();
                    }

                    if (!Settings.HangulEnabled.Value || !Settings.ForceIme.Value)
                    {
                        RestoreIme();
                    }
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError("[한글 입력] 설정 바로 적용 실패: " + e);
                }
            }, Settings.HangulEnabled, Settings.Charset, Settings.MaxLength, Settings.ForceIme);

            return null;
        }

        public static void ShowPrefix(EditTagWindow __instance)
        {
            try
            {
                CurrentWindow = __instance;
                _currentInput = __instance._tagInput;
                Apply(_currentInput);
                _lastText = null;
                _lastComposition = null;
                if (Dbg.On)
                {
                    Dbg.Log("태그 창", "열림 — " + DescribeState());
                }

                if (_currentInput != null)
                {
                    HangulFont.Ensure(_currentInput.textComponent);
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("[한글 입력] 태그 창 준비 중 오류: " + e);
            }
        }

        /// <summary>입력 칸 하나의 허용 문자 규칙과 최대 글자 수를 현재 설정대로 다시 만든다.</summary>
        private static void Apply(ValidationInputField input)
        {
            if (input == null)
            {
                return;
            }

            string gameSet = ValidationInputField.GetRegexStringFrom(input._validationType) ?? string.Empty;

            Regex validator, replacer;
            if (!Settings.HangulEnabled.Value)
            {
                if (gameSet.Length == 0)
                {
                    return; // 게임 규칙이 비어 있으면(그럴 일은 없지만) 손대지 않음
                }

                validator = new Regex("^[" + gameSet + "]+$");
                replacer = new Regex("[^" + gameSet + "]");
            }
            else if (Settings.Charset.Value == Settings.CharsetAll)
            {
                // 제어 문자(줄바꿈·탭 등)만 막는다.
                validator = new Regex(@"^[^\p{Cc}]+$");
                replacer = new Regex(@"\p{Cc}");
            }
            else
            {
                string allowed = gameSet + HangulRanges;
                if (Settings.Charset.Value == Settings.CharsetCjk)
                {
                    allowed += CjkRanges;
                }

                validator = new Regex("^[" + allowed + "]+$");
                replacer = new Regex("[^" + allowed + "]");
            }

            input._validator = validator;
            input._replacer = replacer;

            int id = input.GetInstanceID();
            ApplyLimit(input, id);
            ApplyTmpValidation(input, id);

            if (!_gameSettingsLogged)
            {
                _gameSettingsLogged = true;
                Plugin.Log.LogInfo($"[한글 입력] 태그 칸 게임 설정 — 허용 규칙: {input._validationType} [{gameSet}], " +
                                   $"TMP 검사: {OriginalValidation[id]}, 최대 글자 수: {OriginalLimits[id]}");
            }
        }

        private static void ApplyLimit(ValidationInputField input, int id)
        {
            if (!OriginalLimits.TryGetValue(id, out int original))
            {
                original = input.characterLimit;
                OriginalLimits[id] = original;
            }

            int wanted = Settings.MaxLength.Value > 0 ? Settings.MaxLength.Value : original;
            if (input.characterLimit != wanted)
            {
                input.characterLimit = wanted;
            }
        }

        /// <summary>
        /// 게임 정규식보다 먼저 TMP 입력 칸 자체가 글자를 거를 수 있다(예: Alphanumeric = 영문·숫자만).
        /// 그런 종류면 한글 허용 중에만 None(검사 안 함)으로 바꾸고, 끄면 원래대로 돌린다.
        /// 실제 허용 문자는 위의 정규식이 계속 관리하므로 아무 글자나 들어가지는 않는다.
        /// </summary>
        private static void ApplyTmpValidation(ValidationInputField input, int id)
        {
            if (!OriginalValidation.TryGetValue(id, out var original))
            {
                original = input.characterValidation;
                OriginalValidation[id] = original;
            }

            var wanted = Settings.HangulEnabled.Value && HangulBlockingValidation.Contains(original)
                ? TMP_InputField.CharacterValidation.None
                : original;
            if (input.characterValidation != wanted)
            {
                input.characterValidation = wanted;
            }
        }

        /// <summary>
        /// 한글 입력기는 마지막 글자를 "조합 중"(밑줄) 상태로 들고 있다. 그 상태에서 저장을 누르면
        /// 입력 칸 text에는 아직 그 글자가 없어서 한 글자가 사라질 수 있다 → 저장 직전에 붙여 준다.
        /// </summary>
        public static void SavePrefix(EditTagWindow __instance)
        {
            try
            {
                if (!Settings.HangulEnabled.Value || !Settings.CommitComposition.Value)
                {
                    return;
                }

                string composing = Input.compositionString;
                ValidationInputField input = __instance._tagInput;
                Dbg.Log("태그 창", $"저장 누름 — 입력 칸 글자='{(input == null ? "?" : input.text)}', 조합 중 글자='{composing}'");
                if (string.IsNullOrEmpty(composing) || input == null)
                {
                    return;
                }

                // Unity 입력기 규칙: compositionString이 비어 있지 않다 = 아직 확정 안 됨 = text에 없음.
                // 커서 위치(stringPosition)에 끼워 넣고, 못 읽으면 끝에 붙인다.
                string text = input.text ?? string.Empty;
                int pos = input.stringPosition;
                int at = pos >= 0 && pos <= text.Length ? pos : text.Length;

                string merged = text.Insert(at, composing);
                int limit = input.characterLimit;
                if (limit > 0 && merged.Length > limit)
                {
                    merged = merged.Substring(0, limit);
                }

                input.text = merged;
                Dbg.Log("태그 창", $"조합 중 글자 붙여서 저장: '{text}' + '{composing}' → '{input.text}'");
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("[한글 입력] 조합 중 글자 붙이기 실패: " + e);
            }
        }

        public static void ShowPostfix(EditTagWindow __instance)
        {
            try
            {
                var input = __instance?._tagInput;
                if (input != null && Settings.MaxLength.Value > 0 && input.characterLimit != Settings.MaxLength.Value)
                {
                    input.characterLimit = Settings.MaxLength.Value;
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("[한글 입력] 최대 글자 수 적용 실패: " + e);
            }
        }

        public static void ClosePostfix(EditTagWindow __instance)
        {
            if (CurrentWindow != null && __instance != null && CurrentWindow.Pointer == __instance.Pointer)
            {
                Dbg.Log("태그 창", "닫힘");
                CurrentWindow = null;
                _currentInput = null;
                RestoreIme();
            }
        }

        /// <summary>
        /// 매 프레임: 태그 입력 칸에 커서가 있으면 IME 조합을 켠다. TMP 입력 칸도 포커스 때 켜지만
        /// 게임이 다른 곳에서 끄는 경우가 있어 한/영 전환이 안 될 수 있다(안전장치).
        /// </summary>
        public static void Tick()
        {
            if (_currentInput == null)
            {
                _currentInput = null; // 파괴된 래퍼도 놓는다
                RestoreIme(); // 창이 Close 없이 사라진 경우(장면 전환 등)에도 원래대로
                return;
            }

            bool focused = _currentInput.isFocused;
            if (Dbg.On)
            {
                WatchTyping(focused);
            }

            if (!Settings.HangulEnabled.Value || !Settings.ForceIme.Value)
            {
                return;
            }

            if (focused && Input.imeCompositionMode != IMECompositionMode.On)
            {
                _imeBefore ??= Input.imeCompositionMode;
                Dbg.Log("입력기", $"IME 강제 켬 (이전: {Input.imeCompositionMode})");
                Input.imeCompositionMode = IMECompositionMode.On;
            }
        }

        /// <summary>디버그: 글자나 조합 중 글자가 바뀔 때마다 기록.</summary>
        private static void WatchTyping(bool focused)
        {
            string text = _currentInput.text ?? string.Empty;
            string composition = Input.compositionString ?? string.Empty;
            if (text == _lastText && composition == _lastComposition)
            {
                return;
            }

            _lastText = text;
            _lastComposition = composition;
            if (Dbg.Limit("글자 입력", 300))
            {
                Dbg.Log("글자 입력", $"입력 칸='{text}' ({text.Length}자), 조합 중='{composition}', 포커스={focused}, IME={Input.imeCompositionMode}");
            }
        }

        /// <summary>상태 기록용: 지금 열린 태그 칸의 규칙·글자 수·입력기 상태.</summary>
        internal static string DescribeState()
        {
            ValidationInputField input = _currentInput;
            if (input == null)
            {
                return "열린 태그 창 없음";
            }

            return $"허용 규칙='{input._validator?.ToString()}', 게임 플래그={input._validationType}, " +
                   $"최대 글자={input.characterLimit}, TMP 검사={input.characterValidation}, " +
                   $"글자='{input.text}', 포커스={input.isFocused}, " +
                   $"IME={Input.imeCompositionMode}(강제 전 값: {(_imeBefore?.ToString() ?? "없음")})";
        }

        private static void RestoreIme()
        {
            if (_imeBefore != null)
            {
                Dbg.Log("입력기", $"IME 원래대로: {_imeBefore.Value}");
                Input.imeCompositionMode = _imeBefore.Value;
                _imeBefore = null;
            }
        }
    }
}
