using System;
using System.Collections.Generic;
using ChaosTower.Core.Pooling;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Skins;
using UnityEngine;

namespace ChaosTower.Gameplay.Pieces
{
    // One prefab pool per PieceData, prewarmed before the game is ready. One PhysicsMaterial2D per MaterialData,
    // bound to the colliders when an instance is created. The selected skin's sprites go to every instance, pooled or
    // not (a skin is chosen in the menu, so this is never in the middle of a run); colliders never change.
    public sealed class PiecePool : IDisposable
    {
        private readonly Dictionary<PieceData, PrefabPool<Piece>> _pools = new Dictionary<PieceData, PrefabPool<Piece>>();
        private readonly Dictionary<MaterialData, PhysicsMaterial2D> _materials = new Dictionary<MaterialData, PhysicsMaterial2D>();
        private readonly List<Piece> _all = new List<Piece>(256);
        private SkinService _skins;
        private SkinData _skin;

        public PiecePool(PieceSet set, Transform root)
        {
            foreach (PieceData data in set.pieces)
            {
                PhysicsMaterial2D material = MaterialFor(data.material);
                PieceData captured = data;
                _pools[data] = new PrefabPool<Piece>(data.prefab, root, piece => OnCreated(piece, captured, material));
            }
        }

        public int CreatedCount
        {
            get
            {
                int count = 0;
                foreach (PrefabPool<Piece> pool in _pools.Values)
                    count += pool.CreatedCount;
                return count;
            }
        }

        public SkinData Skin => _skin;

        // Follows the selected skin from now on (call before Prewarm, so instances are created in it).
        public void UseSkins(SkinService skins)
        {
            _skins = skins;
            _skins.SelectedChanged += SetSkin;
            SetSkin(_skins.Selected);
        }

        public void Dispose()
        {
            if (_skins != null)
                _skins.SelectedChanged -= SetSkin;
        }

        public void Prewarm(int perPiece)
        {
            foreach (PrefabPool<Piece> pool in _pools.Values)
                pool.Prewarm(perPiece);
        }

        public Piece Get(PieceData data) => _pools[data].Get();

        public void Release(Piece piece)
        {
            piece.ResetForPool();
            _pools[piece.Data].Release(piece);
        }

        public void SetSkin(SkinData skin)
        {
            _skin = skin;
            if (skin == null)
                return;
            for (int i = 0; i < _all.Count; i++)
                _all[i].SetSprite(skin.SpriteFor(_all[i].Data.id));
        }

        private void OnCreated(Piece piece, PieceData data, PhysicsMaterial2D material)
        {
            piece.Bind(data, material);
            if (_skin != null)
                piece.SetSprite(_skin.SpriteFor(data.id));
            _all.Add(piece);
        }

        private PhysicsMaterial2D MaterialFor(MaterialData data)
        {
            if (!_materials.TryGetValue(data, out PhysicsMaterial2D material))
            {
                material = data.CreatePhysicsMaterial();
                _materials[data] = material;
            }
            return material;
        }
    }
}
