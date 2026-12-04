using System;
using ChaosTower.Core.Physics;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ChaosTower.Tests.PlayMode
{
    // Real data and systems without the scene: platform, piece pool, PhysicsStepper and PieceSystem, advanced
    // synchronously in fixed 1/60 s frames. Tests add the systems they need through OnFrame.
    public sealed class GameHarness : IDisposable
    {
        public const string GameConfigPath = "Assets/_Project/Data/Config/GameConfig.asset";
        public const float Frame = 1f / 60f;

        private readonly GameObject _platform;
        private readonly GameObject _root;
        private readonly SimulationMode2D _previousMode;
        private readonly Vector2 _previousGravity;

        public GameHarness(int prewarmPerPiece = 4)
        {
            _previousMode = Physics2D.simulationMode;
            _previousGravity = Physics2D.gravity;
            Config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            Config.physics.Apply();

            _platform = new GameObject("TestPlatform") { layer = LayerMask.NameToLayer("Platform") };
            _platform.transform.position = new Vector3(0f, -0.5f, 0f); // top surface at y = 0
            var platformCollider = _platform.AddComponent<BoxCollider2D>();
            platformCollider.size = new Vector2(Config.run.platformWidth, 1f);
            platformCollider.sharedMaterial = Config.pieceSet.pieces[0].material.CreatePhysicsMaterial();

            _root = new GameObject("TestPieces");
            Pool = new PiecePool(Config.pieceSet, _root.transform);
            Pool.Prewarm(prewarmPerPiece);
            Physics = new PhysicsStepper(Config.physics.StepSeconds, Config.physics.maxStepsPerFrame, dt => Physics2D.Simulate(dt));
            Pieces = new PieceSystem(Physics, Pool, Config.physics, Config.run);
        }

        public GameConfig Config { get; }
        public PiecePool Pool { get; }
        public PhysicsStepper Physics { get; }
        public PieceSystem Pieces { get; }

        // Extra logic ticked after PieceSystem every frame (tower, run controller…).
        public event Action<float> OnFrame;

        public PieceData Data(string id) => Array.Find(Config.pieceSet.pieces, p => p.id == id);

        public Piece Drop(string id, float x, float bottomY, int quarterTurns = 0)
        {
            Piece piece = Pool.Get(Data(id));
            var position = new Vector2(x, bottomY + piece.BottomOffset(quarterTurns));
            piece.BeginAiming(position, quarterTurns * 90f);
            piece.Drop(position, quarterTurns * 90f);
            Pieces.Add(piece);
            Physics2D.SyncTransforms();
            return piece;
        }

        public void Run(float seconds)
        {
            int frames = Mathf.CeilToInt(seconds / Frame);
            for (int i = 0; i < frames; i++)
            {
                Physics.Tick(Frame);
                Pieces.Tick(Frame);
                OnFrame?.Invoke(Frame);
            }
        }

        public void Dispose()
        {
            Pieces.Dispose();
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_platform);
            Physics2D.simulationMode = _previousMode;
            Physics2D.gravity = _previousGravity;
        }
    }
}
