using System.Text;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Records;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // «Рекорды»: the top and the player's neighbours (a gap row between them), the player's row in gold, heights in
    // metres. A guest sees the table and a «Войти» button with a hint. Loading and error are shown in the status line.
    // Rows are built when a page arrives (at most once per minute, the service caches it).
    public sealed class LeaderboardScreen : UiScreen
    {
        private const string PlayerColor = "#FFC93C";

        [SerializeField] private TMP_Text[] rows;
        [SerializeField] private TMP_Text status;
        [SerializeField] private Button loginButton;
        [SerializeField] private Button closeButton;

        private readonly StringBuilder _line = new StringBuilder(64);
        private LeaderboardService _leaderboard;
        private LocalizationService _localization;
        private UIRoot _root;
        private LeaderboardPage _page;
        private bool _failed;

        public void Init(GameContext context, LocalizationService localization, UIRoot root)
        {
            _leaderboard = context.Leaderboard;
            _localization = localization;
            _root = root;
            loginButton.onClick.AddListener(_leaderboard.RequestAuth);
            closeButton.onClick.AddListener(Close);
            _localization.LanguageChanged += Refresh;
        }

        private void OnDestroy()
        {
            if (_leaderboard == null)
                return;
            loginButton.onClick.RemoveListener(_leaderboard.RequestAuth);
            closeButton.onClick.RemoveListener(Close);
            _localization.LanguageChanged -= Refresh;
        }

        public override void Show()
        {
            base.Show();
            _page = null;
            _failed = false;
            Refresh();
            _leaderboard.Load(OnLoaded);
        }

        public override void Hide()
        {
            _leaderboard?.CancelLoad();
            base.Hide();
        }

        private void Close() => _root.CloseScreen(this);

        private void OnLoaded(LeaderboardPage page)
        {
            _page = page;
            _failed = page == null;
            Refresh();
        }

        private void Refresh()
        {
            if (!IsOpen)
                return;
            bool guest = !_leaderboard.IsAuthorized;
            loginButton.gameObject.SetActive(guest);
            status.text = _failed ? _localization.Get(UiKeys.LeaderboardError)
                : _page == null ? _localization.Get(UiKeys.LeaderboardLoading)
                : guest ? _localization.Get(UiKeys.LeaderboardLoginHint)
                : "";

            int row = 0;
            int previousRank = 0;
            if (_page != null)
                foreach (LeaderboardEntry entry in _page.Entries)
                {
                    if (previousRank > 0 && entry.Rank > previousRank + 1 && row < rows.Length)
                        rows[row++].text = "...";
                    if (row >= rows.Length)
                        break;
                    rows[row++].text = Line(entry);
                    previousRank = entry.Rank;
                }
            for (; row < rows.Length; row++)
                rows[row].text = "";
        }

        private string Line(LeaderboardEntry entry)
        {
            _line.Clear();
            if (entry.IsPlayer)
                _line.Append("<color=").Append(PlayerColor).Append('>');
            _line.Append(entry.Rank).Append(".  ");
            // A player name is shown as is: <noparse> keeps tags in it from styling the table.
            _line.Append("<noparse>")
                .Append(string.IsNullOrEmpty(entry.Name) ? _localization.Get(UiKeys.AnonymousPlayer) : entry.Name.Replace("</noparse>", ""))
                .Append("</noparse>");
            _line.Append("  —  ").Append(UiFormat.Height(_localization, entry.Score));
            if (entry.IsPlayer)
                _line.Append("</color>");
            return _line.ToString();
        }
    }
}
