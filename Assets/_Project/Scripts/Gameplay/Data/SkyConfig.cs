using System;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Sky zones by tower height (Docs/GAME_DESIGN.md → «Кривая сложности»): screen gradient colours and the zone name
    // for the toast. A zone blends in over blendDistance metres above its fromHeight.
    [CreateAssetMenu(menuName = "ChaosTower/Sky Config", fileName = "SkyConfig")]
    public sealed class SkyConfig : ScriptableObject
    {
        [Serializable]
        public struct Zone
        {
            [Tooltip("м")] public float fromHeight;
            public string nameKey;
            public Color topColor;
            public Color bottomColor;
        }

        public Zone[] zones =
        {
            new Zone { fromHeight = 0f, nameKey = "sky.yard", topColor = new Color(0.42f, 0.70f, 0.95f), bottomColor = new Color(0.74f, 0.89f, 0.99f) },
            new Zone { fromHeight = 12f, nameKey = "sky.clouds", topColor = new Color(0.33f, 0.56f, 0.88f), bottomColor = new Color(0.64f, 0.80f, 0.96f) },
            new Zone { fromHeight = 25f, nameKey = "sky.stratosphere", topColor = new Color(0.11f, 0.17f, 0.45f), bottomColor = new Color(0.40f, 0.52f, 0.84f) },
            new Zone { fromHeight = 40f, nameKey = "sky.space", topColor = new Color(0.02f, 0.02f, 0.07f), bottomColor = new Color(0.10f, 0.08f, 0.24f) },
        };

        [Tooltip("м: переход к следующей зоне")]
        [Min(0.1f)] public float blendDistance = 3f;

        // Index of the zone the height is in.
        public int ZoneAt(float height)
        {
            int index = 0;
            for (int i = 1; i < zones.Length; i++)
                if (height >= zones[i].fromHeight)
                    index = i;
            return index;
        }

        public void ColorsAt(float height, out Color top, out Color bottom)
        {
            int i = ZoneAt(height);
            if (i == 0)
            {
                top = zones[0].topColor;
                bottom = zones[0].bottomColor;
                return;
            }
            float t = Mathf.Clamp01((height - zones[i].fromHeight) / blendDistance);
            top = Color.Lerp(zones[i - 1].topColor, zones[i].topColor, t);
            bottom = Color.Lerp(zones[i - 1].bottomColor, zones[i].bottomColor, t);
        }
    }
}
