using System;

namespace ChaosTower.Core.Interfaces
{
    // Where a save envelope lives (local PlayerPrefs, platform cloud). Callbacks may come immediately or later.
    public interface ISaveStorage
    {
        // The stored text, or null when there is nothing readable.
        void Load(Action<string> onLoaded);

        void Save(string data, bool flush, Action<bool> onDone);
    }
}
