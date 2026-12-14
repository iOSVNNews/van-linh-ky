#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    internal sealed class LoginArtImportSettings : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            bool fauna = assetPath.StartsWith("Assets/Resources/Art/ThanhChau/Fauna/", System.StringComparison.Ordinal) ||
                assetPath.StartsWith("Assets/Resources/Art/UChau/Fauna/", System.StringComparison.Ordinal) ||
                assetPath.StartsWith("Assets/Resources/Art/VanChau/Fauna/", System.StringComparison.Ordinal);
            bool repaintedArena = assetPath.StartsWith("Assets/Resources/BattleMaps/VLK-Repaint-", System.StringComparison.Ordinal);
            if (!fauna && !repaintedArena && assetPath != "Assets/Resources/Brand/LoginLandscapePixel.png" &&
                assetPath != "Assets/Resources/Brand/VLKRedrawThanhVan.png" &&
                assetPath != "Assets/Resources/Brand/VLKCreatorStudio.png" &&
                assetPath != "Assets/Resources/Brand/VLKCreatorPortraits.png" &&
                assetPath != "Assets/Resources/Brand/VLKAtlasPham.jpg" &&
                assetPath != "Assets/Resources/Brand/VLKAtlasTien.jpg") return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Bilinear;   // painted backdrop (was pixel art)
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = fauna ? 512 : 2048;
            if (fauna)
            {
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = true;
                importer.isReadable = false;
            }
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
#endif
