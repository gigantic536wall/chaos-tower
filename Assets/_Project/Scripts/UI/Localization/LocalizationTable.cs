using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosTower.UI.Localization
{
    // Every player-visible string in Russian and English (Data/Localization/Loc_Main). Keys are stable ids:
    // data assets (nameKey) and UI code (UiKeys) refer to them.
    [CreateAssetMenu(menuName = "ChaosTower/Localization Table", fileName = "Loc_Main")]
    public sealed class LocalizationTable : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string key;
            [TextArea] public string ru;
            [TextArea] public string en;
        }

        public List<Entry> entries = new List<Entry>();
    }
}
