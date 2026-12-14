using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    internal static class VlkOfflineBattleArt
    {
        private static readonly string[] ProvinceResources =
        {
            "battle-pham-small-monster", "VLK-PvE-map-02", "VLK-Van-Son-PvE", "battle-vlk-coast",
            "VLK-PvE-map-05", "VLK-PvE-map-06", "VLK-PvE-map-07", "VLK-PvE-map-08", "VLK-PvE-map-09",
            "VLK-PvE-map-10", "VLK-PvE-map-11", "VLK-PvE-map-12", "VLK-PvE-map-13", "VLK-PvE-map-14",
            "VLK-PvE-map-15", "VLK-PvE-map-16", "VLK-PvE-map-17", "VLK-PvE-map-18", "VLK-PvE-map-19",
        };

        internal static string ResourceKey(string mapId, bool cave)
        {
            if (cave) return "battle-pham-boss-cave";
            const string prefix = "map_";
            if (mapId == null || !mapId.StartsWith(prefix, StringComparison.Ordinal) ||
                !int.TryParse(mapId.Substring(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var province) ||
                province < 1 || province > ProvinceResources.Length)
                return null;
            return ProvinceResources[province - 1];
        }

        internal const string CaveRedraw = "VLK-Repaint-Cave-Thach-Tam";
        internal const string HighlandDuelRedraw = "VLK-Repaint-PvP-An-Thien-Dai";

        // Display-only registry: allowlisted illustration keys, never paths from the server.
        internal static string PreferredResourceKey(string mapId, bool cave)
        {
            if (cave) return CaveRedraw;
            switch (mapId)
            {
                case "map_1": return "VLK-Repaint-Thanh-Coi-Trong-Mua";
                case "map_2": return "VLK-Repaint-U-Gieng-Am";
                case "map_3": return "VLK-Repaint-Van-Khe-Thac-Nguoc";
                case "map_4": return "VLK-Repaint-Hai-Trieu-Khuyet";
                default: return null;
            }
        }

        internal static Texture2D Load(string mapId, bool cave, GameObject owner = null)
        {
            return LoadGround(PreferredResourceKey(mapId, cave), owner) ?? LoadGround(ResourceKey(mapId, cave), owner);
        }

        private static Texture2D LoadGround(string key, GameObject owner)
        {
            if (key == null) return null;
            return VlkDownloadedBattleArt.Load(key, owner) ?? Resources.Load<Texture2D>("BattleMaps/" + key);
        }
    }

    /// <summary>Cache lifetime follows the owning battle view, not the whole game session.</summary>
    internal sealed class VlkDownloadedBattleArt : MonoBehaviour
    {
        private Texture2D painting;
        internal Texture2D Painting => painting;

        internal static Texture2D Load(string key, GameObject owner)
        {
            if (owner == null || string.IsNullOrEmpty(key)) return null;
            var existing = owner.GetComponent<VlkDownloadedBattleArt>();
            if (existing != null && existing.painting != null && existing.painting.name == key) return existing.painting;
            var bytes = QuyCocBatHoang.Patching.AssetDownloadManager.Instance?.ReadVerifiedBattleArt(key);
            if (bytes == null) return null;

            // Keep names unchanged: scene-specific layers and props key off the original art name.
            var texture = new Texture2D(2, 2, TextureFormat.RGB24, true) { name = key };
            if (!texture.LoadImage(bytes, true))
            {
                Destroy(texture);
                return null;
            }
            texture.filterMode = FilterMode.Trilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            var lifetime = existing != null ? existing : owner.AddComponent<VlkDownloadedBattleArt>();
            if (lifetime.painting != null) Destroy(lifetime.painting);
            lifetime.painting = texture;
            return texture;
        }

        private void OnDestroy()
        {
            if (painting != null) Destroy(painting);
        }
    }

    /// <summary>Center-crop the regional scenery without scaling the fight surface or touch coordinates.</summary>
    internal sealed class VlkHuntGroundCrop : MonoBehaviour
    {
        private RawImage paint;

        internal void Bind(RawImage image)
        {
            paint = image;
            Apply();
        }

        private void OnRectTransformDimensionsChange() => Apply();

        private void Apply()
        {
            if (paint == null || paint.texture == null) return;
            var area = paint.rectTransform.rect.size;
            if (area.x <= 0 || area.y <= 0) return;
            paint.uvRect = ProvinceWorld.TextureUv(paint.texture, area.x / area.y);
        }
    }
}
