using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Nalasmalssami.Util;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Nalasmalssami.Features
{
    /// <summary>
    /// 한글이 네모(□)로 보이는 것을 막는다. TextMeshPro(TMP)는 글꼴에 없는 글자를
    /// "예비 글꼴(fallback)" 목록에서 찾으므로, 한글이 들어 있는 글꼴을 그 목록에 붙인다.
    ///
    /// 찾는 순서: ① 이미 그 글꼴로 한글을 그릴 수 있으면 아무것도 안 함
    ///            ② 게임이 불러 둔 TMP 글꼴 중 한글이 있는 것
    ///            ③ 윈도우 글꼴(맑은 고딕 등)로 동적 TMP 글꼴을 만듦
    /// 붙이는 곳: TMP_Settings.fallbackFontAssets(전역 예비 목록). 끄면 붙였던 것만 뺀다.
    ///
    /// 아이템 칸 태그: 한글 태그는 칸 글꼴을 한글을 직접 가진 글꼴로 바꿔 끼우고, 넘침 방식을 Overflow로 바꾼다
    /// (1.1.2~1.1.5 인게임 확인: 한글 글꼴은 키가 커서 납작한 태그 칸에서 잘리면 줄 전체가 숨는다).
    /// </summary>
    internal static class HangulFont
    {
        private const char Probe = '한';
        private static readonly string[] OsFonts = { "Malgun Gothic", "맑은 고딕", "Gulim", "굴림", "Noto Sans CJK KR", "Noto Sans KR" };

        private sealed class Swap
        {
            public TextMeshProUGUI Text;
            public TMP_FontAsset Font;      // 원래 글꼴(바꿔 끼웠을 때만)
            public Material Material;       // 원래 재질
            public bool FontSwapped;
            public TextOverflowModes? Overflow; // 원래 넘침 방식(바꿨을 때만)
        }

        private static readonly Dictionary<int, Swap> Swaps = new Dictionary<int, Swap>();

        // 정밀 검사: 한글 태그가 처음 보인 칸을 몇 프레임 뒤(크기 조정 끝난 뒤) 한 번 자세히 기록
        private static GridItemView _probeView;
        private static int _probeFrame;
        private static bool _probed;

        private static TMP_FontAsset _directFont;  // 한글이 "자기 안에" 들어 있는 글꼴(예비 글꼴을 거치지 않음)
        private static bool _directResolved;
        private static bool _diagLogged;
        private static bool _checked;
        private static TMP_FontAsset _added;

        public static string Enable()
        {
            // 태그 창을 안 열어도, 인벤토리에 한글 태그가 보이는 순간 한 번 검사한다.
            var updateTag = AccessTools.Method(typeof(GridItemView), nameof(GridItemView.UpdateTag));
            if (updateTag == null)
            {
                return "GridItemView.UpdateTag 를 찾지 못함";
            }

            Plugin.Harmony.Patch(updateTag, postfix: new HarmonyMethod(typeof(HangulFont), nameof(UpdateTagPostfix)));

            Settings.FontFallback.SettingChanged += (_, __) =>
            {
                if (Settings.FontFallback.Value)
                {
                    _checked = false; // 다음 태그 표시 때 다시 검사
                }
                else
                {
                    Remove();
                    RestoreAll(fontsOnly: false);
                }

                GridRefresh.Request();
            };

            Settings.TagLook.SettingChanged += (_, __) =>
            {
                RestoreAll(fontsOnly: true);
                GridRefresh.Request();
            };

            return null;
        }

        public static void UpdateTagPostfix(GridItemView __instance)
        {
            if (!Settings.FontFallback.Value)
            {
                return;
            }

            try
            {
                TextMeshProUGUI tagText = __instance.TagName;
                Ensure(tagText);
                FixTagFont(__instance, tagText);
            }
            catch (Exception e)
            {
                _checked = true;
                Dbg.Error("한글 글꼴 검사", e);
            }
        }

        private static void FixTagFont(GridItemView view, TextMeshProUGUI tagText)
        {
            if (tagText == null)
            {
                return;
            }

            int id = tagText.GetInstanceID();
            string tag = tagText.text ?? string.Empty;
            bool needsHangul = tag.Any(c => c > 0x7F);
            Swaps.TryGetValue(id, out Swap swap);
            FixOverflow(id, tagText, needsHangul, ref swap);

            if (!needsHangul)
            {
                if (swap != null && swap.FontSwapped)
                {
                    RestoreFont(swap); // 영어 태그 → 원래 글꼴
                }

                return;
            }

            if (!_probed && _probeView == null)
            {
                _probeView = view;
                _probeFrame = Time.frameCount + 15;
            }

            TMP_FontAsset current = swap != null && swap.FontSwapped ? swap.Font : tagText.font;
            char sample = tag.First(c => c > 0x7F);

            // 1.1.5: 글자 내용과 상관없이 설정(태그 한글 모양)으로만 정한다(굵기가 바뀌어 보이던 문제).
            TextMeshProUGUI caption = view.Caption;
            TMP_FontAsset direct;
            Material material = null;
            string how;
            if (Settings.TagLook.Value == Settings.LookOutline && caption != null && caption.font != null)
            {
                direct = caption.font;
                material = caption.fontSharedMaterial;
                how = "이름 글자처럼(테두리)";
            }
            else
            {
                if (HasChar(current, sample, searchFallbacks: false))
                {
                    return; // 칸 글꼴이 직접 그릴 수 있음
                }

                direct = ResolveDirectFont(view);
                how = "깔끔하게(한글 글꼴)";
            }

            LogDiagOnce(view, current, direct, sample, how);
            if (direct == null)
            {
                return;
            }

            if (Same(direct, tagText.font) && (material == null || Same(material, tagText.fontSharedMaterial)))
            {
                return; // 이미 같음
            }

            swap ??= Swaps[id] = new Swap { Text = tagText };
            if (!swap.FontSwapped)
            {
                swap.Font = tagText.font;
                swap.Material = tagText.fontSharedMaterial;
                swap.FontSwapped = true;
            }

            Material before = tagText.fontSharedMaterial;
            tagText.font = direct;
            if (material != null)
            {
                tagText.fontSharedMaterial = material;
            }

            if (Dbg.Limit("한글 글꼴 교체", 20))
            {
                Dbg.Log("한글 글꼴", $"태그 '{tag}' 칸 글꼴 교체({how}): {Name(current)} → {Name(direct)}, 재질 {Name(before)} → {Name(material ?? before)}");
            }
        }

        private static bool Same(Object a, Object b) => a != null && b != null && a.Pointer == b.Pointer;

        /// <summary>한글을 자기 안에 가진 글꼴 찾기: 아이템 이름 칸 글꼴 → 그 예비 글꼴들 → 태그 칸 예비 글꼴들 → 게임에 불러 둔 글꼴.</summary>
        private static TMP_FontAsset ResolveDirectFont(GridItemView view)
        {
            if (_directResolved)
            {
                return _directFont;
            }

            _directResolved = true;
            var candidates = new List<TMP_FontAsset>();
            AddWithFallbacks(candidates, view.Caption == null ? null : view.Caption.font);
            AddWithFallbacks(candidates, view.TagName == null ? null : view.TagName.font);

            foreach (TMP_FontAsset font in candidates)
            {
                if (HasChar(font, Probe, searchFallbacks: false))
                {
                    _directFont = font;
                    return font;
                }
            }

            _directFont = FindLoadedHangulFont() ?? CreateFromOsFont();
            return _directFont;
        }

        private static void AddWithFallbacks(List<TMP_FontAsset> list, TMP_FontAsset font)
        {
            if (font == null || list.Any(f => Same(f, font)))
            {
                return;
            }

            list.Add(font);
            var table = font.fallbackFontAssetTable;
            if (table == null)
            {
                return;
            }

            for (int i = 0; i < table.Count; i++)
            {
                TMP_FontAsset f = table[i];
                if (f != null && !list.Any(x => Same(x, f)))
                {
                    list.Add(f);
                }
            }
        }

        private static void LogDiagOnce(GridItemView view, TMP_FontAsset tagFont, TMP_FontAsset direct, char sample, string how)
        {
            if (_diagLogged)
            {
                return;
            }

            _diagLogged = true;
            TMP_FontAsset captionFont = view.Caption == null ? null : view.Caption.font;
            Plugin.Log.LogInfo(
                $"[한글 글꼴] 태그 칸 글꼴={Name(tagFont)} (직접 '{sample}' 있음={HasChar(tagFont, sample, false)}, 예비 포함={HasChar(tagFont, sample, true)}), " +
                $"이름 칸 글꼴={Name(captionFont)} (직접={HasChar(captionFont, sample, false)}), " +
                $"바꿔 끼울 글꼴={(direct == null ? "못 찾음" : Name(direct))} ({how})");
        }

        /// <summary>바꿔 끼운 글꼴·재질(그리고 fontsOnly가 아니면 넘침 방식까지) 원래대로.</summary>
        private static void RestoreAll(bool fontsOnly)
        {
            foreach (Swap swap in Swaps.Values.ToList())
            {
                if (swap.Text == null)
                {
                    continue;
                }

                if (swap.FontSwapped)
                {
                    RestoreFont(swap);
                }

                if (!fontsOnly && swap.Overflow.HasValue)
                {
                    swap.Text.overflowMode = swap.Overflow.Value;
                    swap.Overflow = null;
                }
            }

            if (!fontsOnly)
            {
                Swaps.Clear();
            }
        }

        private static void RestoreFont(Swap swap)
        {
            if (swap.Text != null)
            {
                swap.Text.font = swap.Font;
                if (swap.Material != null)
                {
                    swap.Text.fontSharedMaterial = swap.Material;
                }
            }

            swap.FontSwapped = false;
            swap.Font = null;
            swap.Material = null;
        }

        /// <summary>
        /// 1.1.2 인게임 로그: 글꼴을 한글 글꼴로 바꿔도 칸 태그 한글이 안 보임 → 한글 글꼴은 위아래 높이가 커서
        /// 납작한 태그 칸에 "세로로 안 들어감" → 넘침 방식이 잘라내기면 그 줄 전체를 숨김.
        /// → 한글 태그일 때만 넘침 방식을 Overflow(넘쳐도 그냥 그림)로, 영어 태그·기능 끔이면 원래대로.
        /// </summary>
        private static void FixOverflow(int id, TextMeshProUGUI tagText, bool needsHangul, ref Swap swap)
        {
            if (needsHangul)
            {
                TextOverflowModes now = tagText.overflowMode;
                if (now == TextOverflowModes.Overflow)
                {
                    return;
                }

                swap ??= Swaps[id] = new Swap { Text = tagText };
                swap.Overflow ??= now;
                tagText.overflowMode = TextOverflowModes.Overflow;
                if (Dbg.Limit("한글 넘침", 10))
                {
                    Dbg.Log("한글 글꼴", $"태그 칸 넘침 방식 {now} → Overflow");
                }
            }
            else if (swap != null && swap.Overflow.HasValue)
            {
                tagText.overflowMode = swap.Overflow.Value;
                swap.Overflow = null;
            }
        }

        /// <summary>Plugin 매 프레임 — 예약된 정밀 검사를 한 번 실행.</summary>
        internal static void Tick()
        {
            if (_probeView == null || Time.frameCount < _probeFrame)
            {
                return;
            }

            GridItemView view = _probeView;
            _probeView = null;
            _probed = true;
            try
            {
                Plugin.Log.LogInfo("[한글 글꼴][정밀 검사] 태그 글자: " + DescribeText(view.TagName));
                Plugin.Log.LogInfo("[한글 글꼴][정밀 검사] 이름 글자: " + DescribeText(view.Caption));
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning("[한글 글꼴][정밀 검사] 실패: " + e.Message);
            }
        }

        /// <summary>TMP 글자 한 칸의 상태를 한 줄로: 글꼴·재질·색·크기·켜짐·넘침·보이는 글자 수.</summary>
        private static string DescribeText(TextMeshProUGUI text)
        {
            if (text == null)
            {
                return "없음";
            }

            var sb = new StringBuilder();
            TMP_FontAsset font = text.font;
            Material mat = text.fontSharedMaterial;
            sb.Append($"글자='{text.text}', 글꼴={Name(font)}(방식={(font == null ? "?" : font.atlasPopulationMode.ToString())})");
            sb.Append($", 재질={Name(mat)}(셰이더={(mat == null ? "없음" : Name(mat.shader))})");
            sb.Append($", 색={text.color}, 크기={text.fontSize}, 자동크기={text.enableAutoSizing}");
            sb.Append($", 켜짐={text.gameObject.activeInHierarchy}/{text.enabled}, 칸={text.rectTransform.rect.size}");
            sb.Append($", 넘침={text.overflowMode}, 여백={text.margin}, 보이는 글자수={text.textInfo?.characterCount}");
            return sb.ToString();
        }

        private static string Name(Object o) => o == null ? "없음" : o.name;

        /// <summary>sampleText의 글꼴로 한글을 못 그리면 예비 글꼴을 붙인다. 한 번만 실제로 검사.</summary>
        public static void Ensure(TMP_Text sampleText)
        {
            if (_checked || !Settings.FontFallback.Value || sampleText == null)
            {
                return;
            }

            _checked = true;
            TMP_FontAsset font = sampleText.font;
            bool ok = HasChar(font, Probe, searchFallbacks: true);
            Plugin.Log.LogInfo($"[한글 글꼴] 검사 — 글자 칸 글꼴: {Name(font)}, 예비 글꼴 포함 한글 가능: {ok}");
            if (ok)
            {
                Plugin.Log.LogInfo("[한글 글꼴] 게임 글꼴에 한글이 있어 그대로 씁니다.");
                return;
            }

            TMP_FontAsset hangul = FindLoadedHangulFont() ?? CreateFromOsFont();
            if (hangul == null)
            {
                Plugin.Log.LogWarning("[한글 글꼴] 한글 글꼴을 찾지 못했습니다 — 한글이 네모로 보일 수 있습니다.");
                return;
            }

            var list = TMP_Settings.fallbackFontAssets;
            if (list == null)
            {
                Plugin.Log.LogWarning("[한글 글꼴] TMP 전역 예비 글꼴 목록이 없습니다(TMP_Settings 미로드).");
                return;
            }

            if (!list.Contains(hangul))
            {
                list.Add(hangul);
                _added = hangul;
            }

            Plugin.Log.LogInfo($"[한글 글꼴] 예비 글꼴 추가: {hangul.name}");
            GridRefresh.Request();
        }

        private static bool HasChar(TMP_FontAsset font, char c, bool searchFallbacks)
        {
            if (font == null)
            {
                return false;
            }

            try
            {
                return font.HasCharacter(c, searchFallbacks, true);
            }
            catch
            {
                return false;
            }
        }

        private static TMP_FontAsset FindLoadedHangulFont()
        {
            foreach (Object o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<TMP_FontAsset>()))
            {
                TMP_FontAsset font = o.TryCast<TMP_FontAsset>();
                if (HasChar(font, Probe, searchFallbacks: false))
                {
                    Plugin.Log.LogInfo($"[한글 글꼴] 게임에 들어 있는 한글 글꼴 발견: {font.name}");
                    return font;
                }
            }

            return null;
        }

        private static TMP_FontAsset CreateFromOsFont()
        {
            string[] installed = Font.GetOSInstalledFontNames();
            string family = OsFonts.FirstOrDefault(f => installed.Contains(f));
            if (family == null)
            {
                return null;
            }

            try
            {
                TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(family, "Regular", 90);
                if (asset == null)
                {
                    asset = TMP_FontAsset.CreateFontAsset(Font.CreateDynamicFontFromOSFont(family, 36));
                }

                if (asset != null && HasChar(asset, Probe, searchFallbacks: false))
                {
                    asset.name = "Nalasmalssami-" + family;
                    Plugin.Log.LogInfo($"[한글 글꼴] 윈도우 글꼴로 만듦: {family}");
                    return asset;
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[한글 글꼴] 윈도우 글꼴({family})로 만들기 실패: {e.Message}");
            }

            return null;
        }

        /// <summary>상태 기록용</summary>
        internal static string DescribeState()
        {
            int count = TMP_Settings.fallbackFontAssets?.Count ?? -1;
            return $"검사 완료={_checked}, 우리가 붙인 예비 글꼴={Name(_added)}, " +
                   $"TMP 전역 예비 글꼴 수={count}, 태그 칸 교체용 글꼴={(_directResolved ? Name(_directFont) : "아직 안 찾음")}, " +
                   $"교체한 칸 {Swaps.Values.Count(s => s.FontSwapped)}개, 넘침 바꾼 칸 {Swaps.Values.Count(s => s.Overflow.HasValue)}개";
        }

        private static void Remove()
        {
            var list = TMP_Settings.fallbackFontAssets;
            if (_added != null && list != null && list.Contains(_added))
            {
                list.Remove(_added);
                Plugin.Log.LogInfo("[한글 글꼴] 예비 글꼴 제거.");
            }

            _added = null;
        }
    }
}
