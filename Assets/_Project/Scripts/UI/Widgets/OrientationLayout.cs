using System;
using UnityEngine;

namespace ChaosTower.UI.Widgets
{
    // Two placements of one element: portrait (phone) and landscape (PC). UIRoot applies the right one when the screen
    // turns, without restarting the run (requirement 1.9).
    [RequireComponent(typeof(RectTransform))]
    public sealed class OrientationLayout : MonoBehaviour
    {
        [Serializable]
        public struct Placement
        {
            public Vector2 anchor;
            public Vector2 position;
            public Vector2 size;
        }

        [SerializeField] private Placement portrait;
        [SerializeField] private Placement landscape;

        public void Set(Placement portraitPlacement, Placement landscapePlacement)
        {
            portrait = portraitPlacement;
            landscape = landscapePlacement;
        }

        public void Apply(bool isPortrait)
        {
            Placement p = isPortrait ? portrait : landscape;
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = p.anchor;
            rect.anchoredPosition = p.position;
            rect.sizeDelta = p.size;
        }
    }
}
