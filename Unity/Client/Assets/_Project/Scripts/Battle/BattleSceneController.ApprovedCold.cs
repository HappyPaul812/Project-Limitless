using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace ProjectLimitless.Battle
{
    /// <summary>승인된 냉기 아이콘과 정지 VFX만 찾습니다. 피해·턴·해제 규칙을 만들거나 변경하지 않습니다.</summary>
    public static class BattleApprovedColdAssets
    {
        static readonly Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        public static bool IsCold(string id) => id == "cold.chill" || id == "cold.frostbite" || id == "cold.necrosis";
        static string Name(string id) => id == "cold.chill" ? "Chill" : id == "cold.frostbite" ? "Frostbite" : "Necrosis";
        public static Sprite Icon(string id)
        {
            if (!IsCold(id)) return null;
            if (!icons.TryGetValue(id, out Sprite sprite)) icons[id] = sprite = Resources.Load<Sprite>("Battle/Cold/Icons/" + Name(id));
            return sprite;
        }
        public static Sprite Vfx(string id) => IsCold(id) ? Resources.Load<Sprite>("Battle/Cold/VFX/" + Name(id)) : null;
        /// <summary>표시 호출자가 선택한 정지 VFX 하나에만 B안을 적용합니다. 상태 수명/동시 우선순위는 결정하지 않습니다.</summary>
        public static void PlaceVfx(Image body, Image effect, int screenPixels, Camera camera)
        {
            Canvas.ForceUpdateCanvases();
            float scale = body.canvas.scaleFactor;
            effect.raycastTarget = false; effect.preserveAspect = true;
            var rect = effect.rectTransform; rect.anchorMin = rect.anchorMax = body.rectTransform.anchorMin;
            rect.pivot = Vector2.one * .5f; rect.sizeDelta = Vector2.one * screenPixels / scale;
            rect.anchoredPosition = body.rectTransform.anchoredPosition + new Vector2(0, -38);
            if (screenPixels == 128) { rect.anchoredPosition -= new Vector2(0, 24 / scale); effect.transform.SetSiblingIndex(body.transform.GetSiblingIndex()); }
            else
            {
                // 투명 캔버스 가장자리가 아니라 실제 가시 알파 사이를 화면 8px로 분리합니다.
                Rect b = Visible(body, camera), v = Visible(effect, camera);
                rect.anchoredPosition += new Vector2(0, (b.yMin - 8 - v.yMax) / scale);
            }
        }
        public static Rect Visible(Image image, Camera camera)
        {
            Sprite sprite = image.sprite; Texture2D t = sprite.texture; Rect s = sprite.rect;
            var tmp = RenderTexture.GetTemporary(t.width, t.height, 0); var previous = RenderTexture.active;
            Graphics.Blit(t, tmp); RenderTexture.active = tmp;
            var copy = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false); copy.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); copy.Apply();
            Color32[] px = copy.GetPixels32(); int lx = (int)s.xMax, ly = (int)s.yMax, hx = (int)s.x, hy = (int)s.y;
            for (int y = (int)s.y; y < s.yMax; y++) for (int x = (int)s.x; x < s.xMax; x++) if (px[y * t.width + x].a > 8) { lx = Math.Min(lx, x); ly = Math.Min(ly, y); hx = Math.Max(hx, x); hy = Math.Max(hy, y); }
            RenderTexture.active = previous; RenderTexture.ReleaseTemporary(tmp); UnityEngine.Object.Destroy(copy);
            Rect r = image.GetPixelAdjustedRect(); float factor = image.preserveAspect ? Mathf.Min(r.width / s.width, r.height / s.height) : r.width / s.width;
            Vector2 min = r.center - s.size * factor * .5f; Vector3 p0 = image.transform.TransformPoint(min + new Vector2(lx - s.x, ly - s.y) * factor); Vector3 p1 = image.transform.TransformPoint(min + new Vector2(hx + 1 - s.x, hy + 1 - s.y) * factor);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(camera, p0), b = RectTransformUtility.WorldToScreenPoint(camera, p1); return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }
    }
    public sealed partial class BattleSceneController
    {
        bool statusHudExpanded;

        /// <summary>이미 계산된 상태를 읽기 쉽게 배치하고, 같은 진영의 다음 줄과 겹치지 않게 합니다.</summary>
        private void ApplyExpandedStatusRow(CombatantHpRow row)
        {
            var background = row.Background.rectTransform;
            if (background.sizeDelta.y < 80)
            {
                background.sizeDelta = new Vector2(background.sizeDelta.x, 82);
                var resourceRects = new[] { row.Name.rectTransform, row.HpValue.rectTransform,
                    row.HpFill.transform.parent.GetComponent<RectTransform>(), row.MpValue?.rectTransform,
                    row.MpFill?.transform.parent.GetComponent<RectTransform>() };
                foreach (var rect in resourceRects)
                {
                    if (rect == null) continue;
                    rect.anchorMin = new Vector2(rect.anchorMin.x, 1);
                    rect.anchorMax = new Vector2(rect.anchorMax.x, 1);
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -10.24f);
                }
                statusHudExpanded = true;
                ReflowExpandedStatusHud();
            }

            for (int i = 0; i < row.StatusBadges.Count; i++)
            {
                var badge = row.StatusBadges[i];
                var root = badge.Root.GetComponent<RectTransform>();
                root.SetParent(background, false);
                float width = (background.rect.width - 8) / (i < 3 ? 3 : 2);
                root.anchorMin = root.anchorMax = new Vector2(0, 1);
                root.pivot = Vector2.one * .5f;
                root.sizeDelta = new Vector2(width, 22);
                root.anchoredPosition = new Vector2(4 + width * .5f + (i < 3 ? i : i - 3) * width, i < 3 ? -34 : -61);

                var icon = badge.Icon.rectTransform;
                icon.anchorMin = icon.anchorMax = new Vector2(0, .5f);
                icon.pivot = Vector2.one * .5f;
                bool electric = badge.Icon.sprite != null && badge.Icon.sprite.name.StartsWith("Status_") &&
                    (badge.Icon.sprite.name.Contains("Disruption") || badge.Icon.sprite.name.Contains("ShortCircuit") ||
                     badge.Icon.sprite.name.Contains("ConductiveMark"));
                icon.anchoredPosition = new Vector2(electric ? 11 : 8, 0);
                icon.sizeDelta = new Vector2(electric ? 20 : 14, electric ? 20 : 14);

                var label = badge.Label;
                var text = label.rectTransform;
                text.anchorMin = text.anchorMax = new Vector2(0, .5f);
                text.pivot = new Vector2(0, .5f);
                float left = badge.Icon.sprite == null ? 2f : electric ? 24f : 17f;
                text.anchoredPosition = new Vector2(left, 0);
                text.sizeDelta = new Vector2(width - left - 2f, 22);
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.resizeTextForBestFit = false;
                label.fontSize = 14;
                while (label.fontSize > 10 && label.preferredWidth > text.rect.width)
                    label.fontSize--;
            }
        }

        private void ReflowExpandedStatusHud()
        {
            var hud = (RectTransform)hpHudTransform;
            // 기존 HUD의 상단은 고정합니다. 각 줄은 가장 높은 참가자 행만큼 공간을 확보합니다.
            float offset = 21;
            foreach (var group in combatantHpRows.Values.GroupBy(row => row.Background.rectTransform.anchorMin.y)
                         .OrderByDescending(group => group.Key))
            {
                float height = group.Max(row => row.Background.rectTransform.sizeDelta.y);
                foreach (var row in group)
                {
                    RectTransform rect = row.Background.rectTransform;
                    rect.anchoredPosition = new Vector2(0, (1f - group.Key) * hud.rect.height - offset - rect.sizeDelta.y * .5f);
                }
                foreach (string titleName in new[] { "EnemiesTitle", "AlliesTitle" })
                {
                    if (hpHudTransform.Find(titleName) is RectTransform title && Mathf.Approximately(title.anchorMin.y, group.Key))
                        title.anchoredPosition = new Vector2(0, (1f - group.Key) * hud.rect.height - offset - 16);
                }
                offset += height + 4;
            }

            float oldHeight = hud.rect.height;
            float updatedHeight = Mathf.Max(125, offset + 4);
            hud.sizeDelta += new Vector2(0, updatedHeight - oldHeight);
            hud.anchoredPosition -= new Vector2(0, (updatedHeight - oldHeight) * .5f);
            foreach (Transform child in hpHudTransform)
            {
                var rect = (RectTransform)child;
                rect.anchoredPosition += new Vector2(0, (1f - rect.anchorMin.y) * (updatedHeight - oldHeight));
            }
            EnsureApprovedHudFieldGap();
        }

        private void EnsureApprovedHudFieldGap()
        {
            if (battlefieldTransform == null || hpHudTransform == null) return;
            var field = (RectTransform)battlefieldTransform;
            var hud = (RectTransform)hpHudTransform;
            // HUD와 전장이 같은 Canvas의 기준 좌표를 사용하므로 카메라/배치 창 해상도에 의존하지 않습니다.
            const float referenceHeight = 720f;
            float fieldTop = field.anchorMin.y * referenceHeight + BattlefieldHeight * .5f;
            float hudBottom = hud.anchorMin.y * referenceHeight + hud.anchoredPosition.y - hud.rect.height * .5f;
            float trim = Mathf.Max(0f, fieldTop - hudBottom + 8f);
            float height = BattlefieldHeight - trim;
            if (Mathf.Approximately(field.sizeDelta.y, height)) return;
            field.sizeDelta = new Vector2(field.sizeDelta.x, height);
            field.anchoredPosition = new Vector2(field.anchoredPosition.x, -trim * .5f);
            LayoutFormation(allies);
            LayoutFormation(enemies);
        }
    }
}
