using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>Painted combat HUD pieces (Resources/Art/BattleHud): joystick, button rings, item slot, bar frame.</summary>
    internal static class BattleHudArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string name, Vector4 border = default)
        {
            if (Cache.TryGetValue(name, out var s) && s != null && s.texture != null) return s;
            var t = Resources.Load<Texture2D>("Art/BattleHud/" + name);
            if (t == null) return null;
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, border);
            s.name = "BattleHud_" + name;
            Cache[name] = s;
            return s;
        }

        public static Sprite StickBase => Get("stick_base");
        public static Sprite StickKnob => Get("stick_knob");
        public static Sprite AttackRing => Get("attack_ring");
        public static Sprite SkillRing => Get("skill_ring");
        public static Sprite ItemSlot => Get("item_slot");
        /// <summary>Bar frame, 994x95 texels: end caps ~95 texels, rim ~26 texels.</summary>
        public static Sprite BarFrame => Get("bar_frame", new Vector4(95, 26, 95, 26));
        public const float BarTexHeight = 95f;
    }
    /// <summary>One lacquer HUD treatment for offline, PvE and PvP. Decorations never receive pointer events.</summary>
    internal static class VlkCombatHudSkin
    {
        public static readonly Color32 Ivory = new Color32(249, 234, 207, 255);
        public static readonly Color32 Health = new Color32(194, 66, 56, 255);
        public static readonly Color32 Energy = new Color32(42, 135, 151, 255);
        public static readonly Color32 Bronze = new Color32(208, 170, 106, 255);
        public static readonly Color32 Jade = new Color32(143, 213, 185, 255);
        public const float StatusCenter = .48f;
        public const float StatusHalf = 206f;
        public const float SkillRadius = 48f;
        public static readonly Vector2 AttackCenter = new Vector2(-86f, 94f);
        public static readonly Vector2 DodgeCenter = new Vector2(-212f, 94f);
        public static readonly Vector2[] SkillCenters = {
            new Vector2(-338f, 94f), new Vector2(-464f, 94f), new Vector2(-338f, 240f),
            new Vector2(-212f, 240f), new Vector2(-86f, 240f)
        };

        private static Image Layer(string name, RectTransform parent, Vector2 min, Vector2 max, Vector2 insets, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = insets; rect.offsetMax = -insets;
            var art = go.GetComponent<Image>();
            art.color = color;
            art.raycastTarget = false;
            return art;
        }

        public static void Plate(RectTransform parent, Color edge)
        {
            var back = Layer("LacquerPlate", parent, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            ModernUi.Fill(back, 13f);
            UiGradient.Apply(back, new Color32(30, 49, 48, 247), new Color32(10, 23, 27, 249));
            back.transform.SetAsFirstSibling();
            var trim = Layer("MetalEdge", back.rectTransform, Vector2.zero, Vector2.one, Vector2.one, edge);
            ModernUi.Ring(trim, 12f, 1.2f);
        }

        public static void Control(Image surface, float radius, Color fill, Color accent, bool clickable)
        {
            ModernUi.Fill(surface, radius);
            surface.color = Color.white;
            surface.raycastTarget = clickable;
            UiGradient.Apply(surface, Color.Lerp(fill, Color.white, .16f), Color.Lerp(fill, new Color32(9, 20, 23, 255), .58f));
            var trim = Layer("LacquerRing", surface.rectTransform, Vector2.zero, Vector2.one, Vector2.one, accent);
            ModernUi.Ring(trim, Mathf.Max(5, radius-1), 2f);
            var bezel = Layer("InsetBezel", surface.rectTransform, Vector2.zero, Vector2.one, Vector2.one*5, new Color32(247, 234, 201, 79));
            ModernUi.Ring(bezel, Mathf.Max(5, radius-5), 1f);
        }

        public static Image Meter(PrototypeBootstrap owner, RectTransform parent, Vector2 offMin, Vector2 offMax, Color fillTint, out Text text, out Image trail)
        {
            var track = owner.BattleAnchored("Meter", parent, Vector2.zero, new Vector2(1, 0), offMin, offMax);
            var bed = Layer("MeterBack", track, Vector2.zero, Vector2.one, new Vector2(7, 1), new Color32(8, 19, 22, 250));
            ModernUi.Fill(bed, 6f);
            var insets = new Vector2(10, 4);
            trail = Layer("DamageTrail", track, Vector2.zero, Vector2.one, insets, new Color32(244, 214, 162, 223));
            Horizontal(trail);
            trail.fillAmount = 0f;
            var fill = Layer("MeterFill", track, Vector2.zero, Vector2.one, insets, Color.white);
            Horizontal(fill);
            // Shade the actual Filled mesh so highlights disappear as the meter empties.
            UiGradient.Apply(fill, Color.Lerp(fillTint, Color.white, .19f), fillTint);
            var rim = Layer("MeterEdge", track, Vector2.zero, Vector2.one, new Vector2(7, 1), new Color32(180, 147, 91, 209));
            ModernUi.Ring(rim, 6f, 1f);
            text = owner.BattleText(track, "Value", "", ModernUi.SemiBold, Mathf.Clamp(Mathf.RoundToInt((offMax.y-offMin.y)*.57f), 14, 21),
                Ivory, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            text.gameObject.AddComponent<Outline>().effectColor = Color.black;
            return fill;
        }

        private static void Horizontal(Image image)
        {
            image.sprite = InkUi.White;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }
}
