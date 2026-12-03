using System;
using UnityEditor;

namespace TheLastSection.EditorTools
{
    internal sealed class ImportarImagensDePoster : AssetPostprocessor
    {
        private const string Pasta = "Assets/Prefabs/Decoracao/Posters/";

        private void OnPreprocessTexture()
        {
            if (assetPath.StartsWith(Pasta, StringComparison.Ordinal) &&
                assetImporter is TextureImporter textura &&
                textura.textureType == TextureImporterType.Default &&
                textura.textureShape == TextureImporterShape.Texture2D)
            {
                textura.npotScale = TextureImporterNPOTScale.None;
            }
        }
    }
}
