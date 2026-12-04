using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Root of all game data; GameBootstrap holds the only reference.
    [CreateAssetMenu(menuName = "ChaosTower/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        public PhysicsConfig physics;
        public CameraConfig camera;
        public InputConfig input;
        public RunConfig run;
        public PieceSet pieceSet;
        public DifficultyConfig difficulty;
        public EconomyConfig economy;
        public AdsConfig ads;
        public QualityConfig quality;
        public FxConfig fx;
        public AudioConfig audio;
        public SkyConfig sky;
        [Tooltip("Все скины; первый — стартовый")]
        public SkinData[] skins;
        [Tooltip("Модель игроков для симулятора баланса (игрой не используется)")]
        public BalanceModelConfig balanceModel;

        // Names of missing references, empty when the config is complete.
        public string MissingReferences()
        {
            string missing = "";
            if (physics == null) missing += " physics";
            if (camera == null) missing += " camera";
            if (input == null) missing += " input";
            if (run == null) missing += " run";
            if (pieceSet == null || pieceSet.pieces == null || pieceSet.pieces.Length == 0) missing += " pieceSet";
            if (difficulty == null || difficulty.bands == null || difficulty.bands.Length == 0) missing += " difficulty";
            if (economy == null) missing += " economy";
            if (ads == null) missing += " ads";
            if (quality == null) missing += " quality";
            if (fx == null) missing += " fx";
            if (audio == null || audio.music == null) missing += " audio";
            if (sky == null || sky.zones == null || sky.zones.Length == 0) missing += " sky";
            if (skins == null || skins.Length == 0) missing += " skins";
            return missing.Trim();
        }
    }
}
