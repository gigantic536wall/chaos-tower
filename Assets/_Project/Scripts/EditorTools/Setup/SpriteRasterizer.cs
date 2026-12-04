using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Draws simple white shapes into sprite assets (4 × 4 supersampled coverage) for greybox pieces and UI icons.
    public static class SpriteRasterizer
    {
        private const int Samples = 4;

        // inside(point) gets coordinates in units, from (0, 0) at the bottom-left to (width, height) / pixelsPerUnit.
        public static Sprite Write(string path, int width, int height, float pixelsPerUnit, Vector2 pivot,
            Func<Vector2, bool> inside, SpriteMeshType meshType = SpriteMeshType.Tight, Vector4 border = default)
        {
            AssetUtil.EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < Samples; sy++)
                    for (int sx = 0; sx < Samples; sx++)
                    {
                        var point = new Vector2((x + (sx + 0.5f) / Samples) / pixelsPerUnit, (y + (sy + 0.5f) / Samples) / pixelsPerUnit);
                        if (inside(point))
                            hits++;
                    }
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)(255 * hits / (Samples * Samples)));
                }
            }
            return Save(path, texture, pixels, pixelsPerUnit, pivot, meshType, border);
        }

        // A coloured sprite: color(point) gives the RGBA of a pixel centre (the caller anti-aliases the alpha).
        public static Sprite WriteColored(string path, int width, int height, float pixelsPerUnit, Vector2 pivot,
            Func<Vector2, Color> color, SpriteMeshType meshType = SpriteMeshType.Tight)
        {
            AssetUtil.EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = color(new Vector2((x + 0.5f) / pixelsPerUnit, (y + 0.5f) / pixelsPerUnit));
            return Save(path, texture, pixels, pixelsPerUnit, pivot, meshType, default);
        }

        private static Sprite Save(string path, Texture2D texture, Color32[] pixels, float pixelsPerUnit, Vector2 pivot,
            SpriteMeshType meshType, Vector4 border)
        {
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = meshType;
            settings.spriteBorder = border; // 9-slice (left, bottom, right, top) in pixels
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
