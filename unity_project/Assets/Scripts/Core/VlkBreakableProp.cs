using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>An independent scene object, not pixels moved inside the scenery texture.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class VlkBreakableProp : MaskableGraphic, IPointerClickHandler
    {
        private enum Stage { Intact, Broken, Collected }
        private Stage stage;
        private bool near, aimed, shardsSettled, contactSettled;
        private float contactUntil, brokenAt;
        private Action<VlkBreakableProp> onSelect;
        private RectTransform loot;
        private Color32 stone;
        private Sprite lootIcon;
        private const float PickupDelay = .42f;
        internal int Slot { get; private set; }
        internal string Item { get; private set; }
        internal string Title { get; private set; }
        internal Vector2 Center => rectTransform.localPosition;
        internal bool Intact => stage == Stage.Intact;
        internal bool HasDrop => stage == Stage.Broken;

        internal static VlkBreakableProp Place(RectTransform arena, Vector2 anchor, int slot,
            string title, string item, Sprite icon, Color32 stone, Action<VlkBreakableProp> onSelect)
        {
            var obj = new GameObject("Breakable_" + slot, typeof(RectTransform), typeof(CanvasRenderer), typeof(VlkBreakableProp));
            obj.transform.SetParent(arena, false);
            var prop = obj.GetComponent<VlkBreakableProp>();
            prop.Slot = slot;
            prop.Title = title;
            prop.Item = item;
            prop.stone = stone;
            prop.lootIcon = icon;
            prop.onSelect = onSelect;
            var r = prop.rectTransform;
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = new Vector2(.5f, .25f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = new Vector2(76f, 80f);
            prop.raycastTarget = true;
            return prop;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Intact && eventData.button == PointerEventData.InputButton.Left) onSelect?.Invoke(this);
        }

        internal void Aim(bool value)
        {
            aimed = value;
            SetVerticesDirty();
        }

        internal void Touch(Vector2 feet, float now)
        {
            if (!Intact) return;
            bool touching = (feet - Center).sqrMagnitude <= 62f * 62f;
            if (touching && !near)
            {
                contactUntil = now + .38f;
                contactSettled = false;
            }
            near = touching;
        }

        internal bool InSkillRange(Vector2 feet) => Intact && (feet - Center).sqrMagnitude <= 250f * 250f;

        internal bool Shatter(float now)
        {
            if (!Intact) return false;
            stage = Stage.Broken;
            raycastTarget = false;
            aimed = false;
            brokenAt = now;
            if (lootIcon != null)
            {
                var image = InkUi.Simple(rectTransform, "Dropped_" + Item, lootIcon, Color.white, new Vector2(27f, 27f));
                image.raycastTarget = false;
                loot = image.rectTransform;
                loot.gameObject.SetActive(false);
            }
            SetVerticesDirty();
            return true;
        }

        internal bool CanTake(Vector2 feet, float now) =>
            HasDrop && now - brokenAt >= PickupDelay && (feet - Center).sqrMagnitude <= 56f * 56f;

        internal bool Take()
        {
            if (!HasDrop) return false;
            stage = Stage.Collected;
            if (loot != null) loot.gameObject.SetActive(false);
            SetVerticesDirty();
            return true;
        }

        private void LateUpdate()
        {
            float age = Time.time - brokenAt;
            if (HasDrop && loot != null)
            {
                if (!loot.gameObject.activeSelf && age >= .21f) loot.gameObject.SetActive(true);
                loot.anchoredPosition = new Vector2(0f, 12f + 3f * Mathf.Sin(age * 4f) +
                    33f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((age - .21f) / .21f)));
            }
            if (Intact && !contactSettled)
            {
                contactSettled = Time.time >= contactUntil;
                SetVerticesDirty();
            }
            if (HasDrop && !shardsSettled)
            {
                shardsSettled = age >= .66f;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (stage == Stage.Collected) return;
            var shadow = new Color32(5, 14, 22, 153);
            if (HasDrop)
            {
                var dt = Mathf.Max(0f, Time.time - brokenAt);
                Diamond(mesh, Vector2.zero, new Vector2(18f, 7f), shadow);
                Diamond(mesh, Vector2.zero, new Vector2(13f, 4.2f), new Color32(246, 221, 139, 220));
                if (dt >= .66f) return;
                float t = dt / .66f;
                for (int i = 0; i < 8; i++)
                {
                    var seed = (i - 3.5f) / 3.5f;
                    var p = new Vector2(seed * (10f + 69f * t), 13f + (43f + 18 * (i % 3)) * t - 60f * t * t);
                    var c = stone; c.a = (byte)(228f * (1f - t));
                    Diamond(mesh, p, new Vector2(3f, 5f) * (1f - .53f * t), c);
                }
                return;
            }
            Diamond(mesh, Vector2.zero, new Vector2(27f, 7f), shadow);
            var touch = Mathf.Clamp01((contactUntil - Time.time) / .38f);
            if (aimed || touch > 0f)
                Diamond(mesh, Vector2.zero, new Vector2(26f + 14f * (1f - touch), 8f + 6f * (1f - touch)),
                    new Color32(152, 234, 228, (byte)(aimed ? 108 : Mathf.RoundToInt(touch * 108f))));
            float sway = Mathf.Sin((1f - touch) * 19f) * touch * 5f;
            if (Slot == 0)
            {
                Crystal(mesh, new Vector2(-13f, 1f), 13f, 32f, stone, sway);
                Crystal(mesh, new Vector2(2f, 2f), 15f, 55f, stone, sway);
                Crystal(mesh, new Vector2(16f, 2f), 10f, 24f, stone, sway);
            }
            else
            {
                Crystal(mesh, new Vector2(-10f, 2f), 15f, 27f, stone, sway);
                Crystal(mesh, new Vector2(9f, 1f), 16f, 39f, stone, sway);
            }
        }

        private static void Crystal(VertexHelper mesh, Vector2 foot, float width, float height, Color32 c, float sway)
        {
            var tip = foot + new Vector2(width * .22f + sway, height);
            var ridge = foot + new Vector2(width * .16f, height * .33f);
            var l = foot + new Vector2(-width, height * .35f);
            var r = foot + new Vector2(width, height * .42f);
            Tri(mesh, foot, l, ridge, Color.Lerp(c, Color.black, .55f));
            Tri(mesh, foot, ridge, r, Color.Lerp(c, Color.black, .36f));
            Tri(mesh, l, tip, ridge, Color.Lerp(c, Color.black, .17f));
            Tri(mesh, ridge, tip, r, Color.Lerp(c, Color.white, .3f));
        }

        private static void Diamond(VertexHelper v, Vector2 p, Vector2 extent, Color32 c)
        {
            var a = p + Vector2.up * extent.y;
            var b = p + Vector2.right * extent.x;
            var d = p - Vector2.up * extent.y;
            var e = p - Vector2.right * extent.x;
            Tri(v, a, b, d, c);
            Tri(v, a, d, e, c);
        }

        private static void Tri(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color32 tint)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a, tint, Vector2.zero);
            mesh.AddVert(b, tint, Vector2.zero);
            mesh.AddVert(c, tint, Vector2.zero);
            mesh.AddTriangle(i, i+1, i+2);
        }
    }
}
