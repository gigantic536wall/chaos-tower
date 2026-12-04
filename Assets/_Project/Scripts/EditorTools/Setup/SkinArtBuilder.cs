using System.Collections.Generic;
using ChaosTower.Gameplay.Data;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace ChaosTower.EditorTools.Setup
{
    // Tools → Setup → Rebuild Skins: draws every piece and the platform for the six skins (SkinPainters), one sprite
    // atlas per skin (all pieces of a run share one texture), and the SkinData assets in GameConfig.skins.
    // Prices and unlock ways of existing SkinData are kept (they are tuned there); sprites are always redrawn.
    public static class SkinArtBuilder
    {
        public const int PixelsPerUnit = 64;
        private const string PieceFolder = "Assets/_Project/Art/Sprites/Pieces";
        private const string PlatformFolder = "Assets/_Project/Art/Sprites/Platform";
        private const string AtlasFolder = "Assets/_Project/Art/Atlases";
        private const string SkinFolder = "Assets/_Project/Data/Skins";
        private const string ConfigPath = "Assets/_Project/Data/Config/GameConfig.asset";

        private sealed class SkinSpec
        {
            public string Id;
            public string Folder;
            public SkinUnlock Unlock;
            public int Price;
        }

        // Docs/GAME_DESIGN.md → «Скины»; the first one is the start skin (GameProgress.StartSkin).
        private static readonly SkinSpec[] Skins =
        {
            new SkinSpec { Id = "wood", Folder = "Wood", Unlock = SkinUnlock.Start },
            new SkinSpec { Id = "candy", Folder = "Candy", Unlock = SkinUnlock.Coins, Price = 150 },
            new SkinSpec { Id = "stone", Folder = "Stone", Unlock = SkinUnlock.Coins, Price = 400 },
            new SkinSpec { Id = "neon", Folder = "Neon", Unlock = SkinUnlock.Coins, Price = 900 },
            new SkinSpec { Id = "gold", Folder = "Gold", Unlock = SkinUnlock.Coins, Price = 2000 },
            new SkinSpec { Id = "cubes", Folder = "Cubes", Unlock = SkinUnlock.Ads },
        };

        [MenuItem("Tools/Setup/Rebuild Skins")]
        public static void Rebuild()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            if (config == null || config.run == null)
            {
                Debug.LogError("[SkinArtBuilder] Нет GameConfig: сначала Tools → Setup → Rebuild Scene.");
                return;
            }
            AssetUtil.EnsureFolder(SkinFolder);
            AssetUtil.EnsureFolder(AtlasFolder);
            List<PieceShapes.Spec> shapes = PieceShapes.All();
            var skins = new List<SkinData>();
            foreach (SkinSpec spec in Skins)
                skins.Add(BuildSkin(spec, shapes, config.run.platformWidth));
            config.skins = skins.ToArray();
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            Debug.Log($"[SkinArtBuilder] Скинов: {skins.Count}, фигур в каждом: {shapes.Count}.");
        }

        // The start skin's sprite of a piece (prefab default); drawn when missing.
        public static Sprite StartSprite(PieceShapes.Spec shape, int index)
        {
            SkinSpec start = Skins[0];
            string path = PiecePath(start, shape);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            return sprite != null ? sprite : DrawPiece(start, shape, index);
        }

        public static Sprite StartPlatform(float width)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlatformPath(Skins[0]));
            return sprite != null ? sprite : DrawPlatform(Skins[0], width);
        }

        private static SkinData BuildSkin(SkinSpec spec, List<PieceShapes.Spec> shapes, float platformWidth)
        {
            string assetPath = $"{SkinFolder}/Skin_{spec.Folder}.asset";
            bool existed = AssetDatabase.LoadAssetAtPath<SkinData>(assetPath) != null;
            var skin = AssetUtil.EnsureAsset<SkinData>(assetPath);
            skin.id = spec.Id;
            skin.nameKey = "skin." + spec.Id;
            if (!existed)
            {
                skin.unlock = spec.Unlock;
                skin.price = spec.Price;
                skin.adViews = 3;
            }

            var sprites = new SkinData.PieceSprite[shapes.Count];
            for (int i = 0; i < shapes.Count; i++)
                sprites[i] = new SkinData.PieceSprite { pieceId = shapes[i].Id, sprite = DrawPiece(spec, shapes[i], i) };
            skin.sprites = sprites;
            skin.platformSprite = DrawPlatform(spec, platformWidth);
            skin.preview = sprites[0].sprite; // the cube
            EditorUtility.SetDirty(skin);
            BuildAtlas(spec, skin.platformSprite);
            return skin;
        }

        private static Sprite DrawPiece(SkinSpec skin, PieceShapes.Spec shape, int index)
        {
            Rect bounds = shape.Bounds;
            return Draw(PiecePath(skin, shape), bounds, shape.Distance, SkinPainters.For(skin.Id), index,
                shape.Class == PieceClass.Risky, false);
        }

        private static Sprite DrawPlatform(SkinSpec skin, float width)
        {
            var box = new PieceShapes.Box(0f, 0f, width, 1f);
            Rect bounds = Rect.MinMaxRect(-width * 0.5f, -0.5f, width * 0.5f, 0.5f);
            return Draw(PlatformPath(skin), bounds, p => PieceShapes.RoundedBoxDistance(box, p, 0.12f), SkinPainters.For(skin.Id), -1,
                false, true);
        }

        private static Sprite Draw(string path, Rect bounds, System.Func<Vector2, float> distance,
            SkinPainters.Painter painter, int index, bool risky, bool platform)
        {
            int width = Mathf.CeilToInt(bounds.width * PixelsPerUnit);
            int height = Mathf.CeilToInt(bounds.height * PixelsPerUnit);
            const float e = 0.5f / PixelsPerUnit;
            var pivot = new Vector2(-bounds.xMin / bounds.width, -bounds.yMin / bounds.height);
            return SpriteRasterizer.WriteColored(path, width, height, PixelsPerUnit, pivot, local =>
            {
                Vector2 p = local + bounds.min;
                float d = distance(p);
                float alpha = Mathf.Clamp01(0.5f - d * PixelsPerUnit);
                if (alpha <= 0f)
                    return new Color(0f, 0f, 0f, 0f);
                var normal = new Vector2(distance(p + new Vector2(e, 0f)) - distance(p - new Vector2(e, 0f)),
                    distance(p + new Vector2(0f, e)) - distance(p - new Vector2(0f, e)));
                var point = new SkinPainters.Point
                {
                    P = p, Depth = Mathf.Max(0f, -d), Normal = normal.sqrMagnitude > 0f ? normal.normalized : Vector2.up,
                    Index = index, Risky = risky, Platform = platform, Height01 = local.y / bounds.height,
                };
                Color c = painter(point);
                c.a = alpha;
                return c;
            });
        }

        // One atlas per skin: the pieces' folder and the platform. Recreated on every rebuild (nothing references it).
        private static void BuildAtlas(SkinSpec skin, Sprite platform)
        {
            string path = $"{AtlasFolder}/Skin_{skin.Folder}.spriteatlasv2";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
                AssetDatabase.DeleteAsset(path);
            var atlas = new SpriteAtlasAsset();
            atlas.Add(new Object[] { AssetDatabase.LoadAssetAtPath<Object>($"{PieceFolder}/{skin.Folder}"), platform });
            SpriteAtlasAsset.Save(atlas, path);
            AssetDatabase.ImportAsset(path);
            var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(path);
            importer.includeInBuild = true;
            importer.packingSettings = new SpriteAtlasPackingSettings
            {
                blockOffset = 1, padding = 4, enableRotation = false, enableTightPacking = false,
            };
            importer.textureSettings = new SpriteAtlasTextureSettings
            {
                readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Bilinear,
            };
            importer.SaveAndReimport();
        }

        private static string PiecePath(SkinSpec skin, PieceShapes.Spec shape) => $"{PieceFolder}/{skin.Folder}/{shape.Name}.png";

        private static string PlatformPath(SkinSpec skin) => $"{PlatformFolder}/Platform_{skin.Folder}.png";
    }
}
