using System;
using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    /// <summary>
    /// Figure sheets composed from the same layers and colours as the portrait (Resources/Avatar3/w_*):
    /// 20 frames of 112x128 facing left — 8 walk, 4 idle (wind flutter), 4 attack (the weapon or
    /// sword seal thrusts forward), 3 cast (hand raised) and 1 hurt. Facing right is the mirrored
    /// sprite (QCBH style: characters only turn left/right). The frame is wide so a held weapon
    /// stays inside it at full reach; the figure stands on the centre line.
    /// </summary>
    public static class HeroSprites
    {
        public const int FrameW = 112, FrameH = 128;
        public const int WalkFrames = 8, IdleFrames = 4, AttackFrames = 4, CastFrames = 3, Total = 20;
        public const int AttackStart = 12, CastStart = 16, HurtFrame = 19;
        public static readonly Vector2 Pivot = new Vector2(.5f, 6f / FrameH);
        private static readonly Dictionary<string, Sprite[]> Cache = new Dictionary<string, Sprite[]>();

        private static readonly Dictionary<string, Color32> Named = new Dictionary<string, Color32>(StringComparer.OrdinalIgnoreCase)
        {
            { "Tóc đen", new Color32(30, 26, 30, 255) }, { "Tóc bạc", new Color32(214, 214, 222, 255) }, { "Tóc nâu", new Color32(90, 58, 40, 255) },
            { "Áo xanh ngọc", new Color32(63, 111, 106, 255) }, { "Áo xích hắc", new Color32(122, 42, 58, 255) }, { "Áo bạch lam", new Color32(96, 136, 178, 255) },
            { "Mắt lục", new Color32(58, 143, 122, 255) }, { "Mắt hổ phách", new Color32(216, 160, 48, 255) }, { "Mắt lam", new Color32(48, 160, 208, 255) },
        };

        public static Color32 ParseColor(string value, Color32 fallback)
        {
            if (string.IsNullOrEmpty(value)) return fallback;
            if (Named.TryGetValue(value.Trim(), out var named)) return named;
            if (ColorUtility.TryParseHtmlString(value.StartsWith("#") ? value : "#" + value, out var parsed)) return parsed;
            return fallback;
        }

        private static readonly string[] WeaponColors = { "#a9a391", "#7fd08a", "#64b5f0", "#b69cff", "#f0a24e", "#ff6a5c" };

        public static Color32 Shade(Color32 c, float f) => new Color32((byte)Mathf.Clamp(c.r * f, 0, 255), (byte)Mathf.Clamp(c.g * f, 0, 255), (byte)Mathf.Clamp(c.b * f, 0, 255), c.a);

        /// <summary>Builds a full look for players created before the layered creator existed.</summary>
        public static LookSpec LegacyLook(bool female, string hair, string outfit, string eyes)
        {
            var look = AvatarComposer.Default(female);
            look.Set("hc", "#" + ColorUtility.ToHtmlStringRGB(ParseColor(hair, new Color32(30, 26, 30, 255))));
            var robe = "#" + ColorUtility.ToHtmlStringRGB(ParseColor(outfit, new Color32(63, 111, 106, 255)));
            look.Set("oc", robe);
            look.Set("ec", "#" + ColorUtility.ToHtmlStringRGB(ParseColor(eyes, new Color32(58, 143, 122, 255))));
            return look;
        }

        // Hand-designed looks for the named world NPCs and demons, in an old-Vietnamese palette:
        // earth brown (#7a5230), indigo (#2a3f66 / #4f6f98), vermilion (#a8321e), turmeric gold (#d8a52a),
        // ivory (#ece4d0) and bronze (#b8894a). Keys: to outfit, ha hair, hat, bd beard, ma mark, au aura;
        // oc robe, tc trim, pc trousers, bc belt, hc hair, sk skin. Anything not listed here falls back to
        // RandomLook, so a new outfit/hat index only needs to be changed in this table once its art exists.
        private static readonly Dictionary<string, string> DesignedNpcLooks = new Dictionary<string, string>
        {
            { "story_tan_mien",       "to=1;ha=4;hat=0;ma=0;au=0;oc=#2a3f66;tc=#ece4d0;pc=#1e1a1a;bc=#b8894a" },
            { "story_ba_tan",         "to=5;ha=6;hat=4;ma=0;au=0;oc=#7a5230;tc=#b8894a;pc=#4a3420;bc=#2a2420;hac=#7a5230" },
            { "story_du_hoai",        "to=5;ha=0;hat=0;bd=3;ma=0;au=0;oc=#b8894a;tc=#7a5230;pc=#4a3420;bc=#5a6a3a" },
            { "npc_han_lap",          "to=1;ha=4;hat=0;bd=2;ma=0;au=0;oc=#5a6a3a;tc=#ece4d0;pc=#2a2420;bc=#a8321e" },
            { "npc_tuyet_ky",         "to=2;ha=7;hat=0;ma=0;au=3;oc=#2a3f66;tc=#ece4d0;pc=#1e1a1a;bc=#a8321e" },
            { "npc_tieu_viem",        "to=5;ha=7;hat=0;ma=1;au=2;oc=#6a1e18;tc=#d8a52a;pc=#2a2420;bc=#d8a52a" },
            { "npc_bach_tieu_thuan",  "to=0;ha=2;hat=0;ma=0;au=0;oc=#4f6f98;tc=#ece4d0;pc=#2a3f66;bc=#7a5230" },
            { "npc_le_phi_vu",        "to=0;ha=5;hat=0;bd=4;ma=0;au=0;oc=#7a5230;tc=#b8894a;pc=#2a2420;bc=#4a3020" },
            { "npc_tuyet_co",         "to=1;ha=0;hat=0;ma=4;au=1;hc=#d8d8e0;oc=#ece4d0;tc=#4f6f98;pc=#ece4d0;bc=#4f6f98" },
            { "npc_van_phieu",        "to=2;ha=8;hat=0;ma=0;au=1;oc=#4a8a7a;tc=#ece4d0;pc=#1e1a1a;bc=#d8a52a" },
            { "npc_thanh_ha",         "to=1;ha=9;hat=0;ma=3;au=0;oc=#7aa070;tc=#ece4d0;pc=#4a3020;bc=#d8a52a" },
            { "npc_lam_kinh_vu",      "to=3;ha=0;hat=1;ma=0;au=5;oc=#b8894a;tc=#ece4d0;pc=#2a2420;bc=#a8321e" },
            { "npc_bich_dao",         "to=1;ha=3;hat=0;ma=5;au=0;oc=#3a2a5a;tc=#e0c0a0;pc=#1e1a1a;bc=#a8321e" },
            { "npc_duong_qua",        "to=2;ha=7;hat=0;bd=0;ma=0;au=5;oc=#2a2420;tc=#b8894a;pc=#1e1a1a;bc=#6a1e18" },
            { "npc_tieu_long_nu",     "to=1;ha=0;hat=0;ma=4;au=1;hc=#1e1a1a;oc=#ece4d0;tc=#4f6f98;pc=#ece4d0;bc=#4f6f98" },
            { "npc_thach_hao",        "to=3;ha=7;hat=0;ma=2;au=3;oc=#2a3f66;tc=#d8a52a;pc=#2a2420;bc=#d8a52a" },
            { "npc_diep_pham",        "to=3;ha=5;hat=5;ma=0;au=1;oc=#7a5230;tc=#d8a52a;pc=#2a2420;bc=#a8321e" },
            { "npc_nang_cung_uyen",   "to=1;ha=3;hat=0;ma=4;au=0;oc=#2a3f66;tc=#ece4d0;pc=#1e1a1a;bc=#4f6f98" },
            { "npc_tu_truc",          "to=4;ha=9;hat=0;bd=1;ma=0;au=0;oc=#4f6f98;tc=#ece4d0;pc=#2a3f66;bc=#7a5230" },
            { "npc_dong_phuong",      "to=5;ha=3;hat=0;ma=1;au=2;oc=#6a1e18;tc=#d8a52a;pc=#1e1a1a;bc=#d8a52a" },
            { "npc_doc_co",           "to=2;ha=7;hat=0;bd=3;ma=0;au=5;hc=#d8d8e0;oc=#4a3020;tc=#b8894a;pc=#1e1a1a;bc=#2a2420" },
            { "npc_thanh_van_tu",     "to=1;ha=0;hat=3;bd=3;ma=0;au=3;hc=#e8e0c8;oc=#4f6f98;tc=#ece4d0;pc=#2a3f66;bc=#d8a52a" },
            { "npc_da_nguyet",        "to=5;ha=1;hat=0;ma=4;au=4;oc=#2a3f66;tc=#d8a52a;pc=#1e1a1a;bc=#d8a52a" },
            { "demon_cuc_am",         "to=5;ha=7;hat=0;bd=3;ma=2;au=1;sk=#e0e8f0;oc=#2a1a3a;tc=#7a4a9a;pc=#1a1620;bc=#7a4a9a" },
            { "demon_luc_duc",        "to=1;ha=3;hat=0;bd=0;ma=5;au=0;oc=#7a2a4a;tc=#e0a0b0;pc=#2a1a22;bc=#d8a52a" },
            { "demon_huyet_tich",     "to=0;ha=2;hat=0;bd=0;ma=1;au=2;oc=#6a1a1a;tc=#c03030;pc=#1e1212;bc=#4a1010" },
            { "demon_cot_ma",         "to=3;ha=7;hat=0;bd=0;ma=0;au=0;sk=#e0e8f0;hc=#e8e0c8;oc=#5a5a50;tc=#d8d4c0;pc=#3a3a34;bc=#d8d4c0" },
            { "demon_sat_luc",        "to=3;ha=7;hat=0;bd=0;ma=1;au=2;oc=#2a2a2e;tc=#a03030;pc=#1a1a1c;bc=#a03030" },
            { "demon_u_minh",         "to=1;ha=0;hat=0;ma=4;au=1;sk=#e0e8f0;oc=#2a2a4a;tc=#8ab0e0;pc=#1a1a2a;bc=#8ab0e0" },
            { "demon_van_cot",        "to=5;ha=1;hat=5;bd=3;ma=0;au=1;oc=#1e1a24;tc=#b8894a;pc=#14101a;bc=#b8894a" },
            { "demon_huyet_ba",       "to=5;ha=7;hat=0;bd=0;ma=1;au=2;oc=#6a0e1a;tc=#302030;pc=#1a0a10;bc=#a8321e" },
            { "demon_cuu_u_lao",      "to=5;ha=0;hat=1;bd=3;ma=0;au=1;sk=#e0e8f0;oc=#20243a;tc=#8ab0e0;pc=#14161e;bc=#8ab0e0" },
            { "demon_bach_cot_tien",  "to=1;ha=3;hat=0;ma=5;au=0;sk=#e0e8f0;oc=#f0f0ec;tc=#b8b8c0;pc=#d8d8d8;bc=#b8b8c0" },
            { "demon_thien_ma_ton",   "to=5;ha=7;hat=5;bd=0;ma=2;au=2;oc=#1a1020;tc=#b03080;pc=#120a16;bc=#b03080" },
            { "demon_da_xoa",         "to=3;ha=7;hat=0;bd=0;ma=1;au=2;sk=#c8d8c0;oc=#3a2a1e;tc=#a03030;pc=#1e1612;bc=#a03030" },
            { "npc_bach_hoa",         "to=1;ha=5;hat=0;ma=3;au=0;oc=#c88a8a;tc=#ece4d0;pc=#4a3020;bc=#d8a52a" },
            { "npc_dan_hoang",        "to=1;ha=0;hat=1;bd=3;ma=0;au=4;hc=#d8d8e0;oc=#5a6a3a;tc=#d8a52a;pc=#2a2420;bc=#a8321e" },
            { "npc_huyen_vu",         "to=3;ha=2;hat=0;bd=4;ma=0;au=1;oc=#2a2f3a;tc=#b8894a;pc=#2a2420;bc=#b8894a" },
            { "npc_linh_lung",        "to=5;ha=1;hat=0;ma=1;au=2;oc=#c0603a;tc=#ece4d0;pc=#2a1a14;bc=#d8a52a" },
            { "npc_loi_chan",         "to=2;ha=6;hat=0;bd=2;ma=0;au=3;oc=#3a2a5a;tc=#d8a52a;pc=#1e1a1a;bc=#d8a52a" },
            { "npc_luyen_khi_ton",    "to=0;ha=5;hat=0;bd=4;ma=0;au=0;oc=#4a3020;tc=#b8894a;pc=#2a2420;bc=#2a2420" },
            { "npc_phu_thanh",        "to=4;ha=4;hat=4;bd=1;ma=0;au=0;oc=#ece4d0;tc=#a8321e;pc=#2a3f66;bc=#a8321e" },
            { "npc_phuong_hoang",     "to=5;ha=3;hat=0;ma=1;au=2;oc=#a8321e;tc=#d8a52a;pc=#2a1a14;bc=#d8a52a" },
            { "npc_tam_thien",        "to=2;ha=8;hat=0;bd=0;ma=0;au=5;oc=#5a7a8a;tc=#ece4d0;pc=#1e1a1a;bc=#a8321e" },
            { "npc_thien_dao",        "to=1;ha=0;hat=5;bd=3;ma=2;au=4;hc=#e8e0c8;oc=#ece4d0;tc=#d8a52a;pc=#ece4d0;bc=#d8a52a" },
            { "npc_thien_hoa",        "to=5;ha=7;hat=0;bd=0;ma=1;au=2;oc=#8a2a1a;tc=#d8a52a;pc=#2a1a14;bc=#d8a52a" },
            { "npc_tieu_dao",         "to=4;ha=6;hat=2;bd=2;ma=0;au=1;oc=#2a3f66;tc=#ece4d0;pc=#4f6f98;bc=#7a5230" },
            { "npc_tuyet_lien",       "to=1;ha=0;hat=0;ma=3;au=1;oc=#ece4d0;tc=#4f6f98;pc=#ece4d0;bc=#4f6f98" },
            { "npc_vo_cuc",           "to=0;ha=1;hat=0;bd=3;ma=0;au=1;oc=#2a2a30;tc=#ece4d0;pc=#ece4d0;bc=#2a2a30" },
        };

        /// <summary>
        /// The look of a named NPC: the hand-designed one above when the id is listed (missing keys filled from
        /// RandomLook), otherwise the deterministic random look.
        /// </summary>
        public static LookSpec NpcLook(string id, bool female)
        {
            var random = RandomLook(id, female);
            if (!string.IsNullOrEmpty(id) && DesignedNpcLooks.TryGetValue(id, out var text))
                return LookSpec.Parse(text).Fill(random);
            return random;
        }

        /// <summary>A deterministic NPC look derived from an id.</summary>
        public static LookSpec RandomLook(string seed, bool female)
        {
            var rng = new System.Random(seed?.GetHashCode() ?? 1);
            var look = AvatarComposer.Default(female);
            look.Set("template", rng.Next(10));
            foreach (var pair in AvatarComposer.Counts)
            {
                var v = rng.Next(pair.Value);
                if (pair.Key == "hat" && rng.NextDouble() < .45) v = 0;
                if (pair.Key == "bd" && (female || rng.NextDouble() < .6)) v = 0;
                if (pair.Key == "ey" && v == 7) v = 0;
                if (pair.Key == "au" && rng.NextDouble() < .55) v = 0;
                look.Set(pair.Key, v);
            }
            if (rng.NextDouble() < .6)       // most wanderers carry a weapon in hand
            {
                look.Set("wp", 4 + rng.Next(7));
                look.Set("wc", WeaponColors[rng.Next(WeaponColors.Length)]);
            }
            look.Set("hc", AvatarComposer.HairColors[rng.Next(6)]);
            look.Set("ec", AvatarComposer.EyeColors[rng.Next(AvatarComposer.EyeColors.Length)]);
            // Harmonious Xianxia color themes
            var palettes = new[]
            {
                new { tc = "#e8e4dc", oc = "#2f5f63", pc = "#20242a", sc = "#2a2a30", bc = "#1e2226", hac = "#ffd36a", ac = "#ffd36a" },
                new { tc = "#f4eef6", oc = "#b0c8ea", pc = "#e8e2ea", sc = "#e0d8e0", bc = "#8a3a5a", hac = "#ffd36a", ac = "#ffd36a" },
                new { tc = "#f0e8f4", oc = "#5a4a8a", pc = "#302a3a", sc = "#282230", bc = "#4a3a6a", hac = "#e0d8f0", ac = "#ffd36a" },
                new { tc = "#282428", oc = "#20242a", pc = "#1a1c20", sc = "#181a1c", bc = "#7a2a3a", hac = "#c8a050", ac = "#ffd36a" },
                new { tc = "#f2ece6", oc = "#a03030", pc = "#2a2022", sc = "#221a1c", bc = "#c8a050", hac = "#ffd36a", ac = "#ffd36a" },
                new { tc = "#e8f0f4", oc = "#3060a0", pc = "#202838", sc = "#1a2030", bc = "#2f5f63", hac = "#ffd36a", ac = "#ffd36a" }
            };
            var pal = palettes[rng.Next(palettes.Length)];
            look.Set("tc", pal.tc);
            look.Set("oc", pal.oc);
            look.Set("pc", pal.pc);
            look.Set("sc", pal.sc);
            look.Set("bc", pal.bc);
            look.Set("hac", pal.hac);
            look.Set("ac", pal.ac);
            look.Set("auc", AvatarComposer.AuraColors[rng.Next(AvatarComposer.AuraColors.Length)]);
            return look;
        }

        /// <summary>All 20 frames for one look, facing left (see the layout above).</summary>
        public static Sprite[] Get(LookSpec look)
        {
            var key = look.ToString();
            if (Cache.TryGetValue(key, out var cached) && cached != null && cached[0] != null) return cached;
            var w = FrameW * Total;
            var h = FrameH;
            var pixels = AvatarComposer.ComposePixels(look, "w_", w, h, FrameW, 1, 1);
            if (pixels == null) return Fallback();
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Hero" };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var frames = new Sprite[Total];
            for (var i = 0; i < Total; i++) frames[i] = Sprite.Create(texture, new Rect(i * FrameW, 0, FrameW, FrameH), Pivot, 16f);
            if (Cache.Count > 48) Cache.Clear();
            Cache[key] = frames;
            return frames;
        }

        /// <summary>The frame to show: walking cycles 0-7, standing breathes through 8-11.</summary>
        public static int FrameIndex(bool moving, float time) => moving ? (int)(time * 11f) % WalkFrames : WalkFrames + (int)(time * 4f) % IdleFrames;

        /// <summary>Attack frame for progress 0..1 (wind-up, strike, reach, recover).</summary>
        public static int AttackFrame(float t) => AttackStart + Mathf.Clamp((int)(Mathf.Clamp01(t) * AttackFrames), 0, AttackFrames - 1);

        /// <summary>Cast frame for progress 0..1: the hand rises, then holds high.</summary>
        public static int CastFrame(float t) => CastStart + Mathf.Clamp((int)(Mathf.Clamp01(t) * 3.6f), 0, CastFrames - 1);

        private static Sprite[] Fallback()
        {
            var texture = Texture2D.whiteTexture;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, 0f));
            var frames = new Sprite[Total];
            for (var i = 0; i < Total; i++) frames[i] = sprite;
            return frames;
        }
    }
}
