using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>Painted art for named offline provinces. The same IDs can name different animals or receive different art.</summary>
    internal static class VlkHuntFauna
    {
        private static readonly HashSet<string> ThanhSpecies = new HashSet<string>(StringComparer.Ordinal)
        {
            "ty_tho_yeu", "ty_chuot_dat", "ty_ran_co", "ty_ong_vang",
            "da_lang", "doc_phong", "thanh_xa", "thanh_lang_vuong"
        };
        private static readonly HashSet<string> USpecies = new HashSet<string>(StringComparer.Ordinal)
        {
            "ty_hai_sam", "ty_kiem_diep", "loi_oa_thu", "trieu_quoc_ma_chu",
            "thanh_xa", "ty_ech_doc", "ty_ho_ly_con", "thac_nguyet_ho"
        };
        private static readonly HashSet<string> VanSpecies = new HashSet<string>(StringComparer.Ordinal)
        {
            "ty_soi_con", "doc_giac_bao", "thiet_giap_cu_te", "phong_lang",
            "ty_hoa_ho", "ngu_loi_hac_ung", "sat_luc_huyet_buc", "hoa_ho",
            "ty_loi_trung", "ty_nhen_to", "ban_son_trung", "hac_ma_nghi",
            "u_hon", "am_cot_ma_xa", "bat_trao_hoa_thu", "huyet_nhuc_khoi_loi"
        };
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>(StringComparer.Ordinal);

        internal static string ResourcePath(string provinceId, string monsterId, bool cave)
        {
            if (cave || string.IsNullOrEmpty(monsterId)) return null;
            if (provinceId == "map_1" && ThanhSpecies.Contains(monsterId))
                return "Art/ThanhChau/Fauna/" + monsterId;
            if (provinceId == "map_2" && USpecies.Contains(monsterId))
                return "Art/UChau/Fauna/" + monsterId;
            if (provinceId == "map_3" && VanSpecies.Contains(monsterId))
                return "Art/VanChau/Fauna/" + monsterId;
            return null;
        }

        internal static Sprite Find(string provinceId, string monsterId, bool cave = false)
        {
            var key = ResourcePath(provinceId, monsterId, cave);
            if (key == null) return null;
            if (Cache.TryGetValue(key, out var sprite) && sprite != null && sprite.texture != null) return sprite;
            var art = Resources.Load<Texture2D>(key);
            if (art == null) return null;
            sprite = Sprite.Create(art, new Rect(0, 0, art.width, art.height), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = provinceId + "_" + monsterId;
            Cache[key] = sprite;
            return sprite;
        }

        internal static Vector2 AppearanceSize(string id)
        {
            switch (id)
            {
                case "da_lang": case "doc_phong": case "thiet_giap_cu_te": case "ban_son_trung": case "bat_trao_hoa_thu":
                    return new Vector2(244, 200);
                case "u_hon": case "huyet_nhuc_khoi_loi": return new Vector2(192, 224);
                case "doc_giac_bao": case "phong_lang": case "ngu_loi_hac_ung": case "am_cot_ma_xa":
                    return new Vector2(220, 204);
                case "thanh_xa": case "thanh_lang_vuong": case "thac_nguyet_ho": case "trieu_quoc_ma_chu":
                    return new Vector2(220, 200);
                default: return new Vector2(168, 156);
            }
        }
    }

    /// <summary>Small, throttled mesh pose; never changes actor transform, clocks or hit detection.</summary>
    internal sealed class VlkHuntPaintPose : BaseMeshEffect
    {
        private const int Columns = 6, Rows = 5;
        private float poseTime, attackFrom = float.NegativeInfinity, hitFrom = float.NegativeInfinity;
        private float nextMesh;
        private enum Pose { Ground, Coiled, Hover, Heavy, Glide, Spectral, Skitter }
        private Pose posture;

        internal void SetSpecies(string id)
        {
            switch (id)
            {
                case "da_lang": case "thanh_xa": case "ty_ran_co": case "am_cot_ma_xa": posture = Pose.Coiled; break;
                case "ty_ong_vang": case "ty_kiem_diep": case "ty_ho_ly_con": case "hoa_ho": posture = Pose.Hover; break;
                case "doc_phong": case "thanh_lang_vuong": case "loi_oa_thu": case "ty_hai_sam":
                case "thiet_giap_cu_te": case "ban_son_trung": case "bat_trao_hoa_thu": posture = Pose.Heavy; break;
                case "ty_hoa_ho": case "ngu_loi_hac_ung": case "sat_luc_huyet_buc": posture = Pose.Glide; break;
                case "u_hon": case "huyet_nhuc_khoi_loi": posture = Pose.Spectral; break;
                case "ty_loi_trung": case "ty_nhen_to": case "hac_ma_nghi": posture = Pose.Skitter; break;
                default: posture = Pose.Ground; break;
            }
        }
        internal void Attack() => attackFrom = Time.unscaledTime;
        internal void Hit() => hitFrom = Time.unscaledTime;

        private void LateUpdate()
        {
            var now = Time.unscaledTime;
            if (now < nextMesh || graphic == null) return;
            nextMesh = now + 1f / 30f;
            poseTime = now;
            graphic.SetVerticesDirty();
        }

        internal static float Pulse(float elapsed, float duration) =>
            elapsed >= 0f && elapsed < duration ? Mathf.Sin(Mathf.PI * elapsed / duration) : 0f;

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || mesh.currentVertCount != 4) return;
            // A Simple Image uses BL, TL, TR, BR. Preserve its aspect-fit quad and vertex colors.
            var bl = new UIVertex(); var tl = new UIVertex(); var tr = new UIVertex(); var br = new UIVertex();
            mesh.PopulateUIVertex(ref bl, 0); mesh.PopulateUIVertex(ref tl, 1);
            mesh.PopulateUIVertex(ref tr, 2); mesh.PopulateUIVertex(ref br, 3);
            if (br.position.x <= bl.position.x || tl.position.y <= bl.position.y) return;
            var width = br.position.x - bl.position.x;
            var height = tl.position.y - bl.position.y;
            var lunge = Pulse(poseTime - attackFrom, .34f);
            var recoil = Pulse(poseTime - hitFrom, .28f);
            var breath = Mathf.Sin(poseTime * (posture == Pose.Heavy ? 2.4f : 3f));
            float drift = 0f;
            float flicker = 0f;
            switch (posture)
            {
                case Pose.Hover: drift = (Mathf.Sin(poseTime * 8f) + 1f) * .041f; flicker = Mathf.Sin(poseTime * 36f) * .019f; break;
                case Pose.Glide: drift = (Mathf.Sin(poseTime * 3.8f) + 1f) * .051f; flicker = Mathf.Sin(poseTime * 6f) * .022f; break;
                case Pose.Spectral: drift = (Mathf.Sin(poseTime * 2.9f) + 1f) * .058f; break;
            }
            var coiled = posture == Pose.Coiled;
            var strike = posture == Pose.Heavy ? .082f : .125f;
            mesh.Clear();
            for (int iy = 0; iy <= Rows; iy++)
            {
                float y = iy / (float)Rows;
                for (int ix = 0; ix <= Columns; ix++)
                {
                    float x = ix / (float)Columns;
                    var v = bl;
                    v.position = Vector3.Lerp(Vector3.Lerp(bl.position, br.position, x), Vector3.Lerp(tl.position, tr.position, x), y);
                    // Originals face left for the field. The arena controller expects right-facing art.
                    v.uv0 = Vector4.Lerp(Vector4.Lerp(br.uv0, bl.uv0, x), Vector4.Lerp(tr.uv0, tl.uv0, x), y);
                    var bend = y * y;
                    float tail = coiled ? Mathf.Sin(poseTime * 4.5f - x * 5f) * .025f * y * (1f - x) : 0f;
                    if (posture == Pose.Skitter) tail += Mathf.Sin(poseTime * 19f - x * 11f) * .014f * (1f - y) * x;
                    v.position.x += width * (bend * (.012f * breath + strike * lunge - .084f * recoil) + tail);
                    v.position.y += height * (bend * (.017f * breath - .047f * lunge + .025f * recoil + flicker * (1f - x)) + drift);
                    mesh.AddVert(v);
                    if (iy == 0 || ix == 0) continue;
                    int topRight = iy * (Columns + 1) + ix;
                    int bottomRight = topRight - (Columns + 1);
                    mesh.AddTriangle(bottomRight - 1, topRight - 1, topRight);
                    mesh.AddTriangle(topRight, bottomRight, bottomRight - 1);
                }
            }
        }
    }
}
