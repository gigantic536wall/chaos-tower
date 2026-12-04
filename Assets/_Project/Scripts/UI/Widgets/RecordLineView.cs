using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Ticking;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Widgets
{
    // A line in the world at the record the run started with, labelled «Рекорд 23,2 м» / «Best 23.2 m». Hidden in the
    // first run (no record yet). Flashes gold when the tower beats it. The label is built when a run starts.
    public sealed class RecordLineView : MonoBehaviour, ITickable
    {
        private const float FlashSeconds = 1.2f;

        [SerializeField] private SpriteRenderer line;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.75f);
        [SerializeField] private Color flashColor = new Color(1f, 0.82f, 0.2f, 1f);

        private RecordService _records;
        private RunController _run;
        private LocalizationService _localization;
        private float _flash;

        public void Init(GameContext context, LocalizationService localization)
        {
            _records = context.Records;
            _run = context.Run;
            _localization = localization;
            _run.StateChanged += OnRunStateChanged;
            _records.NewRecord += OnNewRecord;
            context.Ticks.Register(this, TickPhase.Camera);
            gameObject.SetActive(false);
        }

        public void Tick(float deltaTime)
        {
            if (_flash <= 0f || !gameObject.activeSelf)
                return;
            _flash -= deltaTime;
            float t = Mathf.Clamp01(_flash / FlashSeconds);
            SetColor(Color.Lerp(normalColor, flashColor, t));
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnRunStateChanged;
            _records.NewRecord -= OnNewRecord;
        }

        private void OnRunStateChanged(RunState state)
        {
            if (state != RunState.Playing)
                return;
            int best = _records.RunStartBestCm;
            gameObject.SetActive(best > 0);
            if (best <= 0)
                return;
            transform.position = new Vector3(0f, best / 100f, 0f);
            label.text = UiFormat.Record(_localization, best);
            _flash = 0f;
            SetColor(normalColor);
        }

        private void OnNewRecord(int heightCm) => _flash = FlashSeconds;

        private void SetColor(Color color)
        {
            line.color = color;
            label.color = color;
        }
    }
}
