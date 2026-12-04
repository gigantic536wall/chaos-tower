using System.Collections.Generic;
using ChaosTower.Gameplay.Balance;
using ChaosTower.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools
{
    // Tools → Balance → Run Simulation: the balance model on the current data (playersPerType × runsPerPlayer runs per
    // player type), printed to the console. Run it after every change of the difficulty or economy data.
    public static class BalanceSimulatorMenu
    {
        [MenuItem("Tools/Balance/Run Simulation")]
        public static void Run()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(DataValidator.GameConfigPath);
            if (config == null || config.balanceModel == null)
            {
                Debug.LogError("[Balance] Нет GameConfig или BalanceModelConfig: Tools → Setup → Rebuild Game Data.");
                return;
            }

            var simulator = new BalanceSimulator(config.difficulty, config.economy, config.run, config.balanceModel);
            List<BalanceReport> reports = simulator.Run();
            Debug.Log($"[Balance] {config.balanceModel.playersPerType} игроков × {config.balanceModel.runsPerPlayer} забегов:\n" +
                      string.Join("\n", reports));
        }
    }
}
