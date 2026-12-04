using System.Collections.Generic;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Skins;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Hud
{
    // The two cards: tap to select. Each shows the piece in the current skin and its name; the safe card is teal, the
    // risky one orange with «×3»; the selected card is bright with a gold frame, the other dimmed. Labels are built
    // once per piece and language: the cards change every move from inside the tick, so no string building there.
    public sealed class CardsView : MonoBehaviour
    {
        [SerializeField] private Button safeButton;
        [SerializeField] private Button riskyButton;
        [SerializeField] private TMP_Text safeLabel;
        [SerializeField] private TMP_Text riskyLabel;
        [SerializeField] private Image safeBackground;
        [SerializeField] private Image riskyBackground;
        [SerializeField] private Image safeIcon;
        [SerializeField] private Image riskyIcon;
        [SerializeField] private Image safeFrame;
        [SerializeField] private Image riskyFrame;
        [SerializeField] private Color safeColor = new Color(0.16f, 0.62f, 0.58f, 1f);
        [SerializeField] private Color riskyColor = new Color(0.95f, 0.47f, 0.18f, 1f);
        [SerializeField] private Color emptyColor = new Color(0.3f, 0.32f, 0.4f, 0.6f);
        [SerializeField] private float idleDim = 0.55f;

        private readonly Dictionary<PieceData, string> _names = new Dictionary<PieceData, string>();
        private readonly Dictionary<PieceData, string> _riskyLabels = new Dictionary<PieceData, string>();
        private AimController _aim;
        private LocalizationService _localization;
        private SkinService _skins;

        public void Init(AimController aim, LocalizationService localization, SkinService skins)
        {
            _aim = aim;
            _localization = localization;
            _skins = skins;
            _aim.HandChanged += Show;
            _localization.LanguageChanged += OnLanguageChanged;
            safeButton.onClick.AddListener(SelectSafe);
            riskyButton.onClick.AddListener(SelectRisky);
            safeIcon.preserveAspect = riskyIcon.preserveAspect = true;
        }

        private void OnDestroy()
        {
            if (_aim == null)
                return;
            _aim.HandChanged -= Show;
            _localization.LanguageChanged -= OnLanguageChanged;
        }

        private void SelectSafe() => _aim.SelectCard(0);

        private void SelectRisky() => _aim.SelectCard(1);

        private void OnLanguageChanged()
        {
            _names.Clear();
            _riskyLabels.Clear();
            if (_aim.Hand.Safe != null)
                Show(_aim.Hand);
        }

        private void Show(Hand hand)
        {
            SkinData skin = _skins.Selected;
            bool risky = hand.IsRiskySelected;

            safeLabel.text = NameOf(hand.Safe);
            safeIcon.sprite = skin.SpriteFor(hand.Safe.id);
            safeBackground.color = Dim(safeColor, !risky);
            safeIcon.color = risky ? new Color(1f, 1f, 1f, 0.6f) : Color.white;
            safeFrame.enabled = !risky;

            riskyButton.interactable = hand.HasRisky;
            riskyLabel.text = hand.HasRisky ? RiskyLabel(hand.Risky) : "—";
            riskyIcon.enabled = hand.HasRisky;
            if (hand.HasRisky)
            {
                riskyIcon.sprite = skin.SpriteFor(hand.Risky.id);
                riskyIcon.color = risky ? Color.white : new Color(1f, 1f, 1f, 0.6f);
            }
            riskyBackground.color = hand.HasRisky ? Dim(riskyColor, risky) : emptyColor;
            riskyFrame.enabled = hand.HasRisky && risky;
        }

        private Color Dim(Color color, bool selected) =>
            selected ? color : new Color(color.r * idleDim, color.g * idleDim, color.b * idleDim, 0.85f);

        private string NameOf(PieceData piece)
        {
            if (!_names.TryGetValue(piece, out string name))
            {
                name = _localization.Get(piece.nameKey);
                _names[piece] = name;
            }
            return name;
        }

        private string RiskyLabel(PieceData piece)
        {
            if (!_riskyLabels.TryGetValue(piece, out string label))
            {
                label = NameOf(piece) + "\n<color=#FFE066>" + _localization.Get(UiKeys.RiskyMark) + "</color>";
                _riskyLabels[piece] = label;
            }
            return label;
        }
    }
}
