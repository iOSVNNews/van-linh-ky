using System;
using System.Globalization;
using UnityEngine;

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

        internal static Texture2D Load(string mapId, bool cave)
        {
            var key = ResourceKey(mapId, cave);
            // This path does not hold static Texture2D references and never modifies imported art.
            return key == null ? null : Resources.Load<Texture2D>("BattleMaps/" + key);
        }
    }
}
