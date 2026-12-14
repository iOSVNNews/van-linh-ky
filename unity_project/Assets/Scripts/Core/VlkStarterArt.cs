using UnityEngine;

namespace IOSVN.TuTien.Core
{
    internal static class VlkStarterArt
    {
        private const int Cell = 128;
        private static readonly Sprite[] Icons = new Sprite[5];
        private static Texture2D atlas;

        public static Sprite Icon(string key)
        {
            int index;
            switch (key)
            {
                case "go-set": index = 0; break;
                case "van-ti": index = 1; break;
                case "vlk-sword-rain": index = 2; break;
                case "vlk-bamboo-sweep": index = 3; break;
                case "vlk-lay-nuong": index = 4; break;
                default: return null;
            }

            if (Icons[index] != null) return Icons[index];
            if (atlas == null) atlas = Resources.Load<Texture2D>("VLKStory/StarterIcons");
            if (atlas == null || atlas.width != Cell * Icons.Length || atlas.height != Cell) return null;
            var icon = Sprite.Create(atlas, new Rect(index * Cell, 0, Cell, Cell), new Vector2(.5f, .5f),
                100f, 0, SpriteMeshType.FullRect);
            icon.name = "VLK starter · " + key;
            Icons[index] = icon;
            return icon;
        }
    }
}
