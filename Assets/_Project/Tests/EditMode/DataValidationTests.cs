using System.Collections.Generic;
using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class DataValidationTests
    {
        private const string GameConfigPath = "Assets/_Project/Data/Config/GameConfig.asset";

        [Test]
        public void ProjectData_IsValid()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            List<string> errors = DataValidation.Validate(config);
            Assert.That(errors, Is.Empty, string.Join("\n", errors));
        }

        [Test]
        public void MvpSet_Has12Pieces_5SafeAnd7Risky()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            int safe = 0, risky = 0;
            foreach (PieceData piece in config.pieceSet.pieces)
            {
                if (piece.pieceClass == PieceClass.Safe) safe++;
                else risky++;
            }
            Assert.That(safe, Is.EqualTo(5));
            Assert.That(risky, Is.EqualTo(7));
        }

        [Test]
        public void DuplicateIds_AreReported()
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            var source = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            config.physics = source.physics;
            config.camera = source.camera;
            config.input = source.input;
            config.run = source.run;
            config.pieceSet = ScriptableObject.CreateInstance<PieceSet>();
            config.pieceSet.pieces = new[] { source.pieceSet.pieces[0], source.pieceSet.pieces[0] };

            List<string> errors = DataValidation.Validate(config);
            Assert.That(errors.Exists(e => e.Contains("повторяется")), Is.True, string.Join("\n", errors));

            Object.DestroyImmediate(config.pieceSet);
            Object.DestroyImmediate(config);
        }
    }
}
