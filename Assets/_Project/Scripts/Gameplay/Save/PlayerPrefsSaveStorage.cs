using System;
using ChaosTower.Core.Interfaces;
using UnityEngine;

namespace ChaosTower.Gameplay.Save
{
    // One local copy under a PlayerPrefs key (SaveService keeps a main and a backup). Saved to disk at once:
    // in WebGL that is IndexedDB, so a reload right after a purchase keeps it.
    public sealed class PlayerPrefsSaveStorage : ISaveStorage
    {
        public const string MainKey = "ct_save";
        public const string BackupKey = "ct_save_backup";

        private readonly string _key;

        public PlayerPrefsSaveStorage(string key)
        {
            _key = key;
        }

        public void Load(Action<string> onLoaded) => onLoaded?.Invoke(PlayerPrefs.HasKey(_key) ? PlayerPrefs.GetString(_key) : null);

        public void Save(string data, bool flush, Action<bool> onDone)
        {
            PlayerPrefs.SetString(_key, data);
            PlayerPrefs.Save();
            onDone?.Invoke(true);
        }
    }
}
