using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Widgets
{
    // One skin in the skins screen: preview, name and the action button. SkinsScreen fills it.
    public sealed class SkinCardView : MonoBehaviour
    {
        [SerializeField] private Image preview;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private Button button;
        [SerializeField] private Image buttonImage;
        [SerializeField] private TMP_Text buttonLabel;
        [SerializeField] private Image frame;

        public Button Button => button;

        public void Set(Sprite sprite, string skinName, string action, Color actionColor, bool interactable, bool selected)
        {
            preview.sprite = sprite;
            preview.preserveAspect = true;
            nameLabel.text = skinName;
            buttonLabel.text = action;
            buttonImage.color = actionColor;
            button.interactable = interactable;
            frame.enabled = selected;
        }
    }
}
