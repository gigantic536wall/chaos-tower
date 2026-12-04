using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Records;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Popups
{
    // A short white flash over the whole screen when the tower beats the record (with the line flash and the toast).
    // Unscaled time: it plays through slow motion. Never blocks input.
    public sealed class FlashView : MonoBehaviour
    {
        [SerializeField] private Image image;

        private RecordService _records;
        private FxConfig _config;
        private float _left;

        public void Init(GameContext context)
        {
            _records = context.Records;
            _config = context.Config.fx;
            _records.NewRecord += OnNewRecord;
            image.raycastTarget = false;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_records != null)
                _records.NewRecord -= OnNewRecord;
        }

        private void Update()
        {
            _left -= Time.unscaledDeltaTime;
            if (_left <= 0f)
            {
                gameObject.SetActive(false);
                return;
            }
            SetAlpha(_config.recordFlashAlpha * _left / _config.recordFlashSeconds);
        }

        private void OnNewRecord(int heightCm)
        {
            _left = _config.recordFlashSeconds;
            SetAlpha(_config.recordFlashAlpha);
            gameObject.SetActive(true);
        }

        private void SetAlpha(float alpha)
        {
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }
    }
}
