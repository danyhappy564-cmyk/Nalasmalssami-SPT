// 이 파일의 동작 원리와 대부분의 코드는 FalconPilot의 "SPT Tag over name"(MIT)에서 가져왔다.
// 원본: https://github.com/FalconPilot/spt-tag-over-name  (Copyright (c) 2026 FalconPilot)
// 바뀐 점: F12 설정을 바꾸면 인벤토리를 다시 열지 않아도 바로 적용(GridRefresh), 주석 한글화.
using System;
using System.Collections.Generic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using Nalasmalssami.Util;
using UnityEngine;

namespace Nalasmalssami.Features
{
    /// <summary>
    /// 게임 기본 동작을 뒤집는다: 태그가 있으면 태그 글자 대신 "아이템 짧은 이름"을 숨긴다.
    ///
    /// 게임(GridItemView.ResizeTag): 남는 폭 = 칸 폭 - 이름 글자 폭 - 2. 40px 미만이면 태그 글자를 숨기고 색 막대만 남김.
    /// 여기선: 태그가 있으면 이름(Caption)을 비워서 남는 폭이 항상 충분하게 만든다.
    /// 한글 태그는 영어보다 글자당 폭이 넓어 잘리기 쉬워서 특히 유용하다.
    /// </summary>
    internal static class TagOverName
    {
        // ResizeTag는 비동기(한 프레임 쉬고 이름 폭을 잼)라 끝난 뒤 다시 배치해야 한다.
        // 이 게임 판의 Task는 게임 쪽 형식이라 이어 붙이기 대신 몇 프레임 뒤에 다시 잡는다.
        private static readonly List<(GridItemView View, int Frame)> Pending = new List<(GridItemView, int)>();

        public static string Enable()
        {
            var updateName = AccessTools.Method(typeof(GridItemView), nameof(GridItemView.UpdateItemName));
            var updateTag = AccessTools.Method(typeof(GridItemView), nameof(GridItemView.UpdateTag));
            if (updateName == null || updateTag == null)
            {
                return "GridItemView.UpdateItemName/UpdateTag 를 찾지 못함";
            }

            // ResizeTag는 이 게임 판에서 UpdateTag 안에 합쳐져(인라인) 따로 패치하면 안 불릴 수 있다 → UpdateTag 뒤에서 예약
            Plugin.Harmony.Patch(updateName, postfix: new HarmonyMethod(typeof(TagOverName), nameof(UpdateItemNamePostfix)));
            Plugin.Harmony.Patch(updateTag, postfix: new HarmonyMethod(typeof(TagOverName), nameof(UpdateTagPostfix)));

            Settings.HideNameWhenTagged.SettingChanged += (_, __) => GridRefresh.Request();
            return null;
        }

        // 짧은 이름은 GridItemView.UpdateItemName(이름 글자 쓰기)에서만 쓰인다 → 직후에 태그가 있으면 비운다.
        public static void UpdateItemNamePostfix(GridItemView __instance)
        {
            try
            {
                if (Settings.HideNameWhenTagged.Value && HasVisibleTag(__instance))
                {
                    SetCaptionText(__instance, string.Empty);
                }
            }
            catch (Exception e)
            {
                Dbg.Error("태그를 이름 위에", e);
            }
        }

        // UpdateTag(태그 표시 갱신)는 ResizeTag를 부르고, ResizeTag는 한 프레임 뒤 이름 폭을 잰다.
        // 그래서 여기서도 이름을 비우고, 태그가 지워졌거나 설정이 꺼졌으면 이름을 되살린다.
        public static void UpdateTagPostfix(GridItemView __instance)
        {
            try
            {
                if (Settings.HideNameWhenTagged.Value && HasVisibleTag(__instance))
                {
                    SetCaptionText(__instance, string.Empty);
                    // 게임 ResizeTag는 한 프레임 쉬고 폭을 잰다 → 2프레임 뒤와 6프레임 뒤에 다시 배치
                    Pending.Add((__instance, Time.frameCount + 2));
                    Pending.Add((__instance, Time.frameCount + 6));
                }
                else if (__instance.Caption != null && string.IsNullOrEmpty(__instance.Caption.text))
                {
                    __instance.UpdateItemName();
                }
            }
            catch (Exception e)
            {
                Dbg.Error("태그를 이름 위에", e);
            }
        }

        internal static void Tick()
        {
            if (Pending.Count == 0)
            {
                return;
            }

            int now = Time.frameCount;
            for (int i = Pending.Count - 1; i >= 0; i--)
            {
                (GridItemView view, int frame) = Pending[i];
                if (frame > now)
                {
                    continue;
                }

                Pending.RemoveAt(i);
                try
                {
                    if (view != null && Settings.HideNameWhenTagged.Value && HasVisibleTag(view))
                    {
                        ForceTagLayout(view);
                    }
                }
                catch (Exception e)
                {
                    Dbg.Error("태그를 이름 위에 배치", e);
                }
            }
        }

        // GridItemView.ResizeTag의 "폭이 충분할 때" 분기를 그대로 재현: 막대 폭 = clamp(글자 폭 + 12, 40, 칸 폭 - 2)
        private static void ForceTagLayout(GridItemView view)
        {
            var tagName = view.TagName;
            var tagColor = view._tagColor;
            RectTransform viewRect = view.RectTransform;
            if (tagName == null || tagColor == null || viewRect == null)
            {
                return;
            }

            float max = viewRect.sizeDelta.x - 2f;
            if (max < 40f)
            {
                return; // 칸이 너무 좁음: 게임도 태그 글자를 안 보여 줌
            }

            tagName.gameObject.SetActive(true);
            float width = Mathf.Clamp(tagName.preferredWidth + 12f, 40f, max);
            RectTransform bar = tagColor.rectTransform;
            bar.sizeDelta = new Vector2(width, bar.sizeDelta.y);
        }

        // GridItemView.UpdateTag와 같은 기준: 태그 UI가 있고, 태그 이름이 비어 있지 않을 때만 "보이는 태그"
        internal static bool HasVisibleTag(GridItemView view)
        {
            if (view == null || view._tagColor == null || view.TagName == null || view.Caption == null)
            {
                return false;
            }

            return TagAccess.GetTagName(view.Item) != null;
        }

        private static void SetCaptionText(GridItemView view, string text)
        {
            var caption = view.Caption;
            if (caption == null)
            {
                return;
            }

            caption.text = text;
            // 이름을 비운 뒤 TMP가 바로 다시 계산하게 해서, 한 프레임 뒤 ResizeTag가 읽는 폭이 0이 되게 한다.
            caption.ForceMeshUpdate(true, false);
        }
    }
}
