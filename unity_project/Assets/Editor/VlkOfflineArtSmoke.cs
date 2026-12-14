#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    public static class VlkOfflineArtSmoke
    {
        [MenuItem("iOSVN/QA/Check offline PvE paintings")]
        public static void Run()
        {
            // Call the exact runtime selector without making it part of the public game API.
            var runtime = typeof(PrototypeBootstrap).Assembly.GetType("IOSVN.TuTien.Core.VlkOfflineBattleArt", true);
            var load = runtime.GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("Offline battle art loader is missing.");
            Texture2D Resolve(string map, bool cave) => (Texture2D)load.Invoke(null, new object[] { map, cave });

            var paths = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 1; i <= 19; i++)
            {
                var map = "map_" + i.ToString(CultureInfo.InvariantCulture);
                var texture = Resolve(map, false);
                if (texture == null || texture.width < 1024 || texture.height < 720)
                    throw new InvalidOperationException(map + " is missing or too small.");
                string path = AssetDatabase.GetAssetPath(texture);
                if (!path.StartsWith("Assets/Resources/BattleMaps/", StringComparison.Ordinal) || !paths.Add(path))
                    throw new InvalidOperationException(map + " does not resolve to its own battle painting.");
                // A detached view must not need to keep a private copy of the imported texture.
                if (Resolve(map, false) != texture)
                    throw new InvalidOperationException(map + " did not reopen with the same imported texture.");
            }

            var cave = Resolve("map_5", true);
            if (cave == null || AssetDatabase.GetAssetPath(cave) != "Assets/Resources/BattleMaps/battle-pham-boss-cave.png")
                throw new InvalidOperationException("Offline cave does not use the cave painting.");
            foreach (var unknown in new string[] { null, "", "world_pham", "map_0", "map_20", "map_-1" })
                if (Resolve(unknown, false) != null)
                    throw new InvalidOperationException("Unknown province must fall back: " + unknown);

            Debug.Log("VLK_OFFLINE_ART_SMOKE_PASS: 19 unique paintings, cave, safe fallback, repeat load.");
        }
    }
}
#endif
