using System;
using System.Collections.Generic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using Nalasmalssami.Util;
using TMPro;
using UnityEngine;

namespace Nalasmalssami.Features
{
    /// <summary>
    /// 아이템 칸 태그 글자 모양: ① 밝은 색 막대면 검은 글씨(자동 대비) ② 글자 크기 배율 ③ 굵기 ④ 글자 위치.
    /// GridItemView.UpdateTag(태그 표시 갱신) 뒤에 실행 — 이때 막대 색은 이미 칠해져 있으므로
    /// 어느 모드가 색을 정했든(나랏말싸미/MoreTagColours/게임 기본) 실제 막대 색을 보고 판단한다.
    /// 원래 글자 색·크기·스타일은 칸마다 처음 본 값을 기억해 두고, 설정을 끄면 그대로 돌려놓는다.
    /// </summary>
    internal static class TagStyle
    {
        private static readonly Color DarkText = new Color(0.07f, 0.07f, 0.07f, 1f);

        private sealed class Original
        {
            public Color Color;
            public float Size;
            public float SizeMax;
            public FontStyles Style;
            public Vector4 Margin;
        }

        private static readonly Dictionary<int, Original> Originals = new Dictionary<int, Original>();

        public static string Enable()
        {
            var updateTag = AccessTools.Method(typeof(GridItemView), nameof(GridItemView.UpdateTag));
            if (updateTag == null)
            {
                return "GridItemView.UpdateTag 를 찾지 못함";
            }

            Plugin.Harmony.Patch(updateTag, postfix: new HarmonyMethod(typeof(TagStyle), nameof(UpdateTagPostfix)));
            Settings.OnChanged(GridRefresh.Request,
                Settings.AutoContrast, Settings.ContrastThreshold, Settings.TagFontScale, Settings.TagWeight,
                Settings.TagOffsetX, Settings.TagOffsetY);
            return null;
        }

        public static void UpdateTagPostfix(GridItemView __instance)
        {
            try
            {
                TextMeshProUGUI text = __instance.TagName;
                var bar = __instance._tagColor;
                if (text == null || bar == null)
                {
                    return;
                }

                Original original = Remember(text);

                // ① 글자색: 막대 밝기(사람 눈 기준 가중치)로 판단
                Color barColor = bar.color;
                float brightness = 0.299f * barColor.r + 0.587f * barColor.g + 0.114f * barColor.b;
                Color wantedColor = Settings.AutoContrast.Value && brightness > Settings.ContrastThreshold.Value
                    ? DarkText
                    : original.Color;
                if (text.color != wantedColor)
                {
                    text.color = wantedColor;
                }

                // ② 크기: 자동 크기 글자면 최대 크기를, 아니면 크기를 배율만큼
                float scale = Settings.TagFontScale.Value;
                bool auto = text.enableAutoSizing;
                if (auto)
                {
                    if (Math.Abs(text.fontSizeMax - original.SizeMax * scale) > 0.01f)
                    {
                        text.fontSizeMax = original.SizeMax * scale;
                    }
                }
                else if (Math.Abs(text.fontSize - original.Size * scale) > 0.01f)
                {
                    text.fontSize = original.Size * scale;
                }

                // ③ 굵기: '게임 기본'은 손대지 않고, '굵게'/'안 굵게'는 강제로 켜고 끔
                string weight = Settings.TagWeight.Value;
                FontStyles style = weight == Settings.WeightBold ? original.Style | FontStyles.Bold
                    : weight == Settings.WeightNormal ? original.Style & ~FontStyles.Bold
                    : original.Style;
                if (text.fontStyle != style)
                {
                    text.fontStyle = style;
                }

                // ④ 위치: 여백으로 글자 칸만 민다(막대·폭 계산은 그대로 — 좌우 여백 합이 0이라 글자 폭도 안 변함)
                float x = Settings.TagOffsetX.Value;
                float y = Settings.TagOffsetY.Value;
                Vector4 margin = original.Margin + new Vector4(x, -y, -x, y);
                if (text.margin != margin)
                {
                    text.margin = margin;
                }

                if (Dbg.Limit("태그 글자 모양", 40))
                {
                    string tag = TagAccess.GetTagName(__instance.Item);
                    if (tag != null)
                    {
                        Dbg.Log("태그 글자 모양", $"'{tag}': 막대색=({barColor.r:0.00},{barColor.g:0.00},{barColor.b:0.00}) 밝기={brightness:0.00} " +
                                             $"→ {(wantedColor == DarkText ? "검은 글씨" : "원래 글씨")}, 크기={(auto ? "자동" : "고정")} x{scale:0.00}, " +
                                             $"굵기={weight}(원래 굵게={(original.Style & FontStyles.Bold) != 0}), 위치=({x:0.#},{y:0.#})");
                    }
                }
            }
            catch (Exception e)
            {
                Dbg.Error("태그 글자 모양", e);
            }
        }

        private static Original Remember(TextMeshProUGUI text)
        {
            int id = text.GetInstanceID();
            if (!Originals.TryGetValue(id, out Original original))
            {
                original = new Original
                {
                    Color = text.color,
                    Size = text.fontSize,
                    SizeMax = text.fontSizeMax,
                    Style = text.fontStyle,
                    Margin = text.margin,
                };
                Originals[id] = original;
            }

            return original;
        }
    }
}
