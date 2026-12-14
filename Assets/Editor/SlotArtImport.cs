using UnityEditor;

namespace Jackpot
{
    public sealed class SlotArtImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/UI/Resources/SlotArt/", System.StringComparison.Ordinal))
                return;

            // The cabinet uses source pixel coordinates to locate the bezel and lever.
            var texture = (TextureImporter)assetImporter;
            texture.npotScale = TextureImporterNPOTScale.None;
            texture.mipmapEnabled = false;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.alphaIsTransparency = true;
        }
    }
}
