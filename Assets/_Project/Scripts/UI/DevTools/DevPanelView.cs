#if DEBUG
using System;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Pieces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.DevTools
{
    // Debug only (editor and development builds): FPS and dynamic-body counter, «+30 м» tower button for phone
    // performance checks. Built at runtime by GameBootstrap, so release scenes contain nothing of it.
    public sealed class DevPanelView : MonoBehaviour
    {
        private const float SampleSeconds = 0.5f;

        private TMP_Text _stats;
        private PieceSystem _pieces;
        private float _time;
        private int _frames;

        public void Build(Transform canvas, GameContext context, Action addTower)
        {
            _pieces = context.Pieces;
            var rect = gameObject.AddComponent<RectTransform>();
            rect.SetParent(canvas, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 1f);
            rect.sizeDelta = new Vector2(360f, 200f);
            rect.anchoredPosition = new Vector2(-40f, -190f); // below the pause button

            _stats = CreateText(rect, "Stats", new Vector2(0f, 0f), 36f);
            var buttonRect = new GameObject("AddTower", typeof(RectTransform)).GetComponent<RectTransform>();
            buttonRect.SetParent(rect, false);
            buttonRect.anchorMin = buttonRect.anchorMax = buttonRect.pivot = new Vector2(1f, 1f);
            buttonRect.sizeDelta = new Vector2(220f, 90f);
            buttonRect.anchoredPosition = new Vector2(0f, -70f);
            var image = buttonRect.gameObject.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.45f);
            buttonRect.gameObject.AddComponent<Button>().onClick.AddListener(() => addTower());
            CreateText(buttonRect, "Label", Vector2.zero, 40f).text = "+30 м";
        }

        private void Update()
        {
            _frames++;
            _time += Time.unscaledDeltaTime;
            if (_time < SampleSeconds || _stats == null)
                return;
            _stats.SetText("{0} FPS  {1} дин.", (float)Mathf.RoundToInt(_frames / _time), (float)_pieces.DynamicCount);
            _frames = 0;
            _time = 0f;
        }

        private static TMP_Text CreateText(RectTransform parent, string name, Vector2 position, float size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.sizeDelta = new Vector2(0f, 60f);
            rect.anchoredPosition = position;
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Right;
            text.raycastTarget = false;
            return text;
        }
    }
}
#endif
