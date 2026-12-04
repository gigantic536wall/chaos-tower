using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Skins;
using UnityEngine;

namespace ChaosTower.Gameplay.Tower
{
    // The platform's look follows the selected skin. The collider lives on the platform root, the sprite on a child
    // at scale 1 (the sprite is drawn at the platform's real size).
    public sealed class PlatformView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;

        private SkinService _skins;

        public void Init(SkinService skins)
        {
            _skins = skins;
            _skins.SelectedChanged += Apply;
            Apply(_skins.Selected);
        }

        private void OnDestroy()
        {
            if (_skins != null)
                _skins.SelectedChanged -= Apply;
        }

        private void Apply(SkinData skin)
        {
            if (skin != null && skin.platformSprite != null)
                visual.sprite = skin.platformSprite;
        }
    }
}
