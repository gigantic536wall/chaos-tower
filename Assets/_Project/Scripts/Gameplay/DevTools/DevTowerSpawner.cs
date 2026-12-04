#if DEBUG
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Tower;
using UnityEngine;

namespace ChaosTower.Gameplay.DevTools
{
    // Debug only: instantly stacks a column of cubes on the tower (frozen below the chaos zone, like a grown tower)
    // to check performance and the sky at height. The pool grows past its prewarm here; that is expected in debug.
    public sealed class DevTowerSpawner
    {
        private readonly PiecePool _pool;
        private readonly PieceSystem _pieces;
        private readonly TowerService _tower;
        private readonly RunConfig _run;
        private readonly PieceData _cube;

        public DevTowerSpawner(GameContext context)
        {
            _pool = context.PiecePool;
            _pieces = context.Pieces;
            _tower = context.Tower;
            _run = context.Config.run;
            _cube = System.Array.Find(context.Config.pieceSet.pieces, p => p.id == "cube");
        }

        public void AddMeters(int meters)
        {
            if (_cube == null)
                return;
            _tower.FreezeAll(); // the current top ends up inside the new tower: dynamic pieces under static ones explode
            float bottom = _pieces.HighestTop;
            float top = bottom + meters;
            for (int i = 0; i < meters; i++)
            {
                Piece piece = _pool.Get(_cube);
                var position = new Vector2(0f, bottom + i + piece.BottomOffset(0));
                piece.BeginAiming(position, 0f);
                piece.Drop(position, 0f);
                _pieces.Add(piece);
                if (bottom + i + 1f < top - _run.chaosZone)
                    piece.Freeze(_run.frozenBrightness);
            }
            Physics2D.SyncTransforms();
            _tower.UpdateHeight();
        }
    }
}
#endif
