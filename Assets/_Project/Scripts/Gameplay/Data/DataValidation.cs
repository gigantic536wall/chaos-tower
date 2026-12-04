using System.Collections.Generic;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Save;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Checks game data for mistakes the compiler cannot see (Docs/ARCHITECTURE.md → «Валидатор»). Used by
    // Tools → Validate Data and by an EditMode test, so broken data fails the tests. Grows with every data type.
    public static class DataValidation
    {
        public const float MinThickness = 0.4f;

        public static List<string> Validate(GameConfig config)
        {
            var errors = new List<string>();
            if (config == null)
            {
                errors.Add("GameConfig не задан.");
                return errors;
            }

            string missing = config.MissingReferences();
            if (missing.Length > 0)
                errors.Add("GameConfig: не заданы " + missing);
            if (config.pieceSet != null && config.physics != null)
                ValidatePieces(config.pieceSet, config.physics, errors);
            if (config.difficulty != null && config.difficulty.bands != null)
                ValidateDifficulty(config.difficulty, errors);
            if (config.sky != null && config.sky.zones != null)
                ValidateSky(config.sky, errors);
            if (config.skins != null && config.pieceSet != null)
                ValidateSkins(config.skins, config.pieceSet, errors);
            return errors;
        }

        private static void ValidateSky(SkyConfig sky, List<string> errors)
        {
            for (int i = 0; i < sky.zones.Length; i++)
                if (i == 0 ? sky.zones[0].fromHeight != 0f : sky.zones[i].fromHeight <= sky.zones[i - 1].fromHeight)
                    errors.Add($"{sky.name}: зоны неба должны начинаться с 0 м и расти (зона {i}).");
        }

        private static void ValidateSkins(SkinData[] skins, PieceSet set, List<string> errors)
        {
            var ids = new HashSet<string>();
            for (int i = 0; i < skins.Length; i++)
            {
                SkinData skin = skins[i];
                if (skin == null)
                {
                    errors.Add($"Скин {i} не задан.");
                    continue;
                }
                if (string.IsNullOrEmpty(skin.id) || !ids.Add(skin.id))
                    errors.Add($"{skin.name}: пустой или повторный id «{skin.id}».");
                if (i == 0 && (skin.id != GameProgress.StartSkin || skin.unlock != SkinUnlock.Start))
                    errors.Add($"Первый скин должен быть стартовым «{GameProgress.StartSkin}».");
                if (skin.unlock == SkinUnlock.Coins && skin.price <= 0)
                    errors.Add($"{skin.name}: скин за монеты без цены.");
                if (skin.platformSprite == null || skin.preview == null)
                    errors.Add($"{skin.name}: нет спрайта платформы или превью.");
                foreach (PieceData piece in set.pieces)
                    if (piece != null && skin.SpriteFor(piece.id) == null)
                        errors.Add($"{skin.name}: нет спрайта фигуры «{piece.id}».");
            }
        }

        private static void ValidateDifficulty(DifficultyConfig difficulty, List<string> errors)
        {
            DifficultyConfig.Band[] bands = difficulty.bands;
            if (bands.Length > 0 && bands[0].fromHeight != 0f)
                errors.Add($"{difficulty.name}: первая полоса должна начинаться с 0 м.");
            for (int i = 0; i < bands.Length; i++)
            {
                string band = $"{difficulty.name}, полоса {i} ({bands[i].fromHeight} м)";
                if (i > 0 && bands[i].fromHeight <= bands[i - 1].fromHeight)
                    errors.Add(band + ": полосы не отсортированы по высоте.");
                ValidatePool(band + ", надёжные", bands[i].safePool, errors);
                ValidatePool(band + ", рискованные", bands[i].riskyPool, errors);
            }
        }

        private static void ValidatePool(string name, WeightedPiece[] pool, List<string> errors)
        {
            int total = 0;
            if (pool != null)
                foreach (WeightedPiece entry in pool)
                {
                    if (entry.piece == null)
                        errors.Add(name + ": пустая фигура.");
                    if (entry.weight > 0)
                        total += entry.weight;
                }
            if (total <= 0)
                errors.Add(name + ": пул пуст (сумма весов 0).");
        }

        private static void ValidatePieces(PieceSet set, PhysicsConfig physics, List<string> errors)
        {
            var ids = new HashSet<string>();
            int pieceLayer = LayerMask.NameToLayer(ProjectLayers.Piece);
            foreach (PieceData data in set.pieces)
            {
                if (data == null)
                {
                    errors.Add($"{set.name}: пустая ссылка на фигуру.");
                    continue;
                }
                string name = data.name;
                if (string.IsNullOrEmpty(data.id))
                    errors.Add($"{name}: пустой id.");
                else if (!ids.Add(data.id))
                    errors.Add($"{name}: id «{data.id}» повторяется.");
                if (string.IsNullOrEmpty(data.nameKey))
                    errors.Add($"{name}: пустой nameKey.");
                if (data.material == null)
                    errors.Add($"{name}: не задан материал.");
                if (data.prefab == null)
                {
                    errors.Add($"{name}: не задан префаб.");
                    continue;
                }
                ValidatePrefab(name, data.prefab, physics, pieceLayer, errors);
            }
        }

        private static void ValidatePrefab(string name, Piece prefab, PhysicsConfig physics, int pieceLayer, List<string> errors)
        {
            GameObject go = prefab.gameObject;
            if (go.layer != pieceLayer)
                errors.Add($"{name}: префаб не на слое {ProjectLayers.Piece}.");

            Rigidbody2D body = go.GetComponent<Rigidbody2D>();
            if (body == null)
                errors.Add($"{name}: нет Rigidbody2D.");
            else if (body.mass < physics.pieceMinMass - 1e-4f || body.mass > physics.pieceMaxMass + 1e-4f)
                errors.Add($"{name}: масса {body.mass:0.00} кг вне {physics.pieceMinMass}–{physics.pieceMaxMass} кг.");

            Collider2D[] colliders = go.GetComponents<Collider2D>();
            if (colliders.Length == 0)
                errors.Add($"{name}: нет коллайдеров.");
            foreach (Collider2D collider in colliders)
            {
                float thickness = Thickness(collider);
                if (thickness < MinThickness - 1e-4f)
                    errors.Add($"{name}: толщина {thickness:0.00} м меньше {MinThickness} м.");
            }

            if (go.GetComponentInChildren<SpriteRenderer>() == null)
                errors.Add($"{name}: нет визуала (SpriteRenderer).");
        }

        // Smallest side of the collider's local box: thin pieces tunnel through each other.
        private static float Thickness(Collider2D collider)
        {
            switch (collider)
            {
                case BoxCollider2D box:
                    return Mathf.Min(box.size.x, box.size.y);
                case PolygonCollider2D polygon:
                    Vector2[] points = polygon.GetPath(0);
                    Vector2 min = points[0], max = points[0];
                    foreach (Vector2 p in points)
                    {
                        min = Vector2.Min(min, p);
                        max = Vector2.Max(max, p);
                    }
                    return Mathf.Min(max.x - min.x, max.y - min.y);
                case CircleCollider2D circle:
                    return circle.radius * 2f;
                default:
                    return float.MaxValue;
            }
        }
    }
}
