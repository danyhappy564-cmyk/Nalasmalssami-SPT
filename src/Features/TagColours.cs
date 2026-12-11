// 색상표 확장 방식은 acidphantasm의 "More Tag Colours"(MIT)에서 가져왔다.
// 원본: https://github.com/acidphantasm/acidphantasm-moretagcolours  (Copyright (c) 2025 acidphantasm)
// 바뀐 점: 이름으로 패치하지 않고 게임의 태그 색 표를 바꿔 끼움, 끄기/회색 포함/창 크기를 F12에서 바로 적용, 열려 있는 아이템 칸 즉시 다시 칠하기.
using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Nalasmalssami.Util;
using UnityEngine;

namespace Nalasmalssami.Features
{
    /// <summary>
    /// 태그 색을 게임 기본 7색 → 18색 + 회색 9단계(총 27)로 늘린다.
    /// 태그 색은 프로필에 "번호"로 저장되므로, 번호 순서를 원본 모드와 똑같이 맞춰 두었다
    /// (원본 모드 ↔ 나랏말싸미를 바꿔 써도 같은 태그가 같은 색).
    ///
    /// 이 게임 판은 색 표가 TagComponent.TagColors(정적 배열) 하나다. 아이템 칸 막대 색(EditTagWindow.GetColor)과
    /// 색 선택 창 모두 이 표를 읽으므로, 표를 우리 27색으로 바꿔 끼우면 둘 다 따라온다. 끄면 게임 표로 되돌린다.
    /// '회색 포함'을 끄면 색 선택 창에서 19번 이후 칸만 숨긴다(이미 회색으로 단 태그는 제 색 그대로).
    /// </summary>
    internal static class TagColours
    {
        private static readonly Color[] Greys =
        {
            new Color(0.1f, 0.1f, 0.1f), new Color(0.2f, 0.2f, 0.2f), new Color(0.3f, 0.3f, 0.3f),
            new Color(0.4f, 0.4f, 0.4f), new Color(0.5f, 0.5f, 0.5f), new Color(0.6f, 0.6f, 0.6f),
            new Color(0.7f, 0.7f, 0.7f), new Color(0.8f, 0.8f, 0.8f), new Color(0.9f, 0.9f, 0.9f),
        };

        private static readonly Vector2 BigWindowSize = new Vector2(450f, 260f);
        private static readonly Dictionary<int, Vector2> OriginalWindowSizes = new Dictionary<int, Vector2>();

        /// <summary>게임 기본 색 표(처음 본 것).</summary>
        internal static Il2CppStructArray<Color> Vanilla;

        /// <summary>우리 전체 색 표(항상 27개).</summary>
        private static Il2CppStructArray<Color> _full;

        internal static bool Enabled { get; private set; }

        private static bool Active => Enabled && Settings.ExtraColours.Value;

        public static string Enable()
        {
            Vanilla = TagComponent.TagColors;
            if (Vanilla == null)
            {
                return "TagComponent.TagColors 가 비어 있음(게임 버전 변경?)";
            }

            var show = AccessTools.Method(typeof(EditTagWindow), nameof(EditTagWindow.Show), new[] { typeof(TagComponent) });
            if (show == null)
            {
                return "EditTagWindow.Show(TagComponent) 를 찾지 못함";
            }

            Plugin.Harmony.Patch(show, postfix: new HarmonyMethod(typeof(TagColours), nameof(ShowPostfix)));
            Enabled = true;
            Rebuild();

            var entries = new List<BepInEx.Configuration.ConfigEntryBase> { Settings.ExtraColours, Settings.IncludeGreys };
            entries.AddRange(Settings.Colours);
            Settings.OnChanged(() =>
            {
                Rebuild();
                GridRefresh.Request(); // 인벤토리에 보이는 태그 색을 바로 다시 칠함
            }, entries.ToArray());

            Settings.BiggerWindow.SettingChanged += (_, __) =>
            {
                if (HangulInput.CurrentWindow != null)
                {
                    ApplyWindowSize(HangulInput.CurrentWindow);
                }
            };

            return null;
        }

        private static void Rebuild()
        {
            var full = new Il2CppStructArray<Color>(Settings.Colours.Length + Greys.Length);
            for (int i = 0; i < Settings.Colours.Length; i++)
            {
                full[i] = Settings.Colours[i].Value;
            }

            for (int i = 0; i < Greys.Length; i++)
            {
                full[Settings.Colours.Length + i] = Greys[i];
            }

            _full = full;
            TagComponent.TagColors = Active ? _full : Vanilla;
            Dbg.Log("태그 색상 확장", $"색 표 {TagComponent.TagColors.Length}개로 바꿈(사용={Active})");
        }

        /// <summary>색 선택 창에 보일 칸 수(회색 숨김이면 18). 기능이 꺼져 있으면 -1(손대지 않음).</summary>
        internal static int PickerCount => Active && !Settings.IncludeGreys.Value ? Settings.Colours.Length : -1;

        /// <summary>상태 기록용</summary>
        internal static string DescribeState()
        {
            if (Compat.MoreTagColoursInstalled)
            {
                return "원본 MoreTagColours가 처리";
            }

            return $"사용={Active}, 지금 게임 색 표 {TagComponent.TagColors?.Length ?? 0}개, 우리 표 {_full?.Length ?? 0}개, 게임 기본 {Vanilla?.Length ?? 0}개, 선택 창 칸 제한={PickerCount}";
        }

        public static void ShowPostfix(EditTagWindow __instance)
        {
            try
            {
                ApplyWindowSize(__instance);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("[태그 색상 확장] 창 크기 조절 실패: " + e);
            }
        }

        private static void ApplyWindowSize(EditTagWindow window)
        {
            RectTransform rect = window == null ? null : window.GetComponent<RectTransform>();
            if (rect == null)
            {
                return;
            }

            int id = rect.GetInstanceID();
            if (!OriginalWindowSizes.ContainsKey(id))
            {
                OriginalWindowSizes[id] = rect.sizeDelta;
            }

            rect.sizeDelta = Active && Settings.BiggerWindow.Value ? BigWindowSize : OriginalWindowSizes[id];
            Dbg.Log("태그 색상 확장", $"태그 창 크기 {rect.sizeDelta} (원래 {OriginalWindowSizes[id]})");
        }
    }

    /// <summary>
    /// 색 선택 창(TagColorsPanel.Show) 안전장치 — 항상 켠다(원본 MoreTagColours와 같이 써도).
    /// 게임 코드는 태그의 색 번호로 칸 배열을 바로 꺼내서, 색이 27개였던 모드를 빼고 나면
    /// 20번 색 태그를 열 때 "IndexOutOfRange"로 태그 창이 깨진다. 번호가 범위를 벗어나면 0번으로 고친다.
    /// 다른 모드가 색 목록을 바꾼 "뒤에" 검사해야 하므로 가장 늦게(Priority.Last) 실행한다.
    /// 뒤(postfix)에서는 '회색 포함'을 끈 경우 19번 이후 칸을 숨긴다.
    /// </summary>
    internal static class ColourPanelGuard
    {
        public static string Enable()
        {
            var show = AccessTools.Method(typeof(TagColorsPanel), nameof(TagColorsPanel.Show));
            if (show == null)
            {
                return "TagColorsPanel.Show 를 찾지 못함";
            }

            Plugin.Harmony.Patch(show,
                prefix: new HarmonyMethod(typeof(ColourPanelGuard), nameof(ShowPrefix)) { priority = Priority.Last },
                postfix: new HarmonyMethod(typeof(ColourPanelGuard), nameof(ShowPostfix)));
            return null;
        }

        public static void ShowPrefix(Il2CppStructArray<Color> colors, ref int selectedIndex)
        {
            try
            {
                if (colors != null && colors.Length > 0 && (selectedIndex < 0 || selectedIndex >= colors.Length))
                {
                    Dbg.Log("색 선택 창", $"색 번호 {selectedIndex}가 범위({colors.Length}) 밖 → 0");
                    selectedIndex = 0;
                }
            }
            catch (Exception e)
            {
                Dbg.Error("색 선택 창 안전장치", e);
            }
        }

        public static void ShowPostfix(TagColorsPanel __instance, int selectedIndex)
        {
            try
            {
                int limit = Compat.MoreTagColoursInstalled ? -1 : TagColours.PickerCount;
                var cells = __instance._cells;
                if (cells == null)
                {
                    return;
                }

                for (int i = 0; i < cells.Length; i++)
                {
                    ColorView cell = cells[i];
                    // 이미 그 색으로 단 태그(선택된 칸)는 숨기지 않는다
                    bool show = limit < 0 || i < limit || i == selectedIndex;
                    if (cell != null && cell.gameObject.activeSelf != show)
                    {
                        cell.gameObject.SetActive(show);
                    }
                }
            }
            catch (Exception e)
            {
                Dbg.Error("색 선택 창 회색 숨김", e);
            }
        }
    }
}
