using System;
using ChaosTower.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Tools → Setup → Rebuild Game Data: creates the difficulty curve and the economy with the plan's starting numbers
    // (Docs/GAME_DESIGN.md) if they are missing. Existing assets are kept: tuned values must not be overwritten.
    public static class GameDataBuilder
    {
        private const string ConfigFolder = "Assets/_Project/Data/Config";
        private static readonly string[] Stable = { "cube", "brick", "plate", "trapezoid", "bar" };
        private static readonly string[] Risky = { "column", "triangle", "l", "t", "z", "semicircle", "beam" };

        [MenuItem("Tools/Setup/Rebuild Game Data")]
        public static void Rebuild()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigFolder + "/GameConfig.asset");
            if (config == null || config.pieceSet == null)
            {
                Debug.LogError("[GameDataBuilder] Нет GameConfig или PieceSet: сначала Rebuild Scene и Rebuild Pieces.");
                return;
            }

            string difficultyPath = ConfigFolder + "/DifficultyConfig.asset";
            var difficulty = AssetDatabase.LoadAssetAtPath<DifficultyConfig>(difficultyPath);
            if (difficulty == null)
            {
                difficulty = AssetUtil.EnsureAsset<DifficultyConfig>(difficultyPath);
                difficulty.bands = new[]
                {
                    // Yard: no wind, 5 stable safe pieces.
                    Band(config, 0f, 0, 1f, 1f, Pool(config, Stable, 1)),
                    // Clouds: wind 1, falls ×1.6.
                    Band(config, 12f, 1, 1.6f, 1f, Pool(config, Stable, 1)),
                    // Stratosphere: wind 2, 15% of safe cards are Г or Т.
                    Band(config, 25f, 2, 2.3f, 1.15f, Combine(Pool(config, Stable, 17), Pool(config, new[] { "l", "t" }, 8))),
                    // Space: wind 3, 30% awkward safe cards.
                    Band(config, 40f, 3, 3f, 1.3f, Combine(Pool(config, Stable, 14), Pool(config, new[] { "l", "t", "z" }, 10))),
                };
                EditorUtility.SetDirty(difficulty);
            }

            var economy = AssetUtil.EnsureAsset<EconomyConfig>(ConfigFolder + "/EconomyConfig.asset");
            var balanceModel = AssetUtil.EnsureAsset<BalanceModelConfig>(ConfigFolder + "/BalanceModelConfig.asset");
            var ads = AssetUtil.EnsureAsset<AdsConfig>(ConfigFolder + "/AdsConfig.asset");
            var sky = AssetUtil.EnsureAsset<SkyConfig>(ConfigFolder + "/SkyConfig.asset");
            var fx = AssetUtil.EnsureAsset<FxConfig>(ConfigFolder + "/FxConfig.asset");
            var quality = AssetUtil.EnsureAsset<QualityConfig>(ConfigFolder + "/QualityConfig.asset");

            config.difficulty = difficulty;
            config.economy = economy;
            config.ads = ads;
            config.sky = sky;
            config.fx = fx;
            config.quality = quality;
            config.balanceModel = balanceModel;
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            Debug.Log("[GameDataBuilder] Сложность, экономика и реклама на месте.");
        }

        private static DifficultyConfig.Band Band(GameConfig config, float from, int wind, float fallRisk, float awkward,
            WeightedPiece[] safePool) => new DifficultyConfig.Band
        {
            fromHeight = from,
            windLevel = wind,
            safePool = safePool,
            riskyPool = Pool(config, Risky, 1),
            fallRiskMultiplier = fallRisk,
            safeAwkwardMultiplier = awkward,
        };

        private static WeightedPiece[] Pool(GameConfig config, string[] ids, int weight)
        {
            var pool = new WeightedPiece[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                PieceData piece = Array.Find(config.pieceSet.pieces, p => p.id == ids[i]);
                if (piece == null)
                    Debug.LogError($"[GameDataBuilder] Нет фигуры «{ids[i]}».");
                pool[i] = new WeightedPiece { piece = piece, weight = weight };
            }
            return pool;
        }

        private static WeightedPiece[] Combine(WeightedPiece[] a, WeightedPiece[] b)
        {
            var result = new WeightedPiece[a.Length + b.Length];
            a.CopyTo(result, 0);
            b.CopyTo(result, a.Length);
            return result;
        }
    }
}
