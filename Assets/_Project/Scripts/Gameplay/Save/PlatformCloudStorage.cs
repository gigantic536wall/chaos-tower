using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Platform;

namespace ChaosTower.Gameplay.Save
{
    // The platform's player data (Yandex cloud saves; a PlayerPrefs key in the simulation).
    public sealed class PlatformCloudStorage : ISaveStorage
    {
        private readonly IPlatformService _platform;

        public PlatformCloudStorage(IPlatformService platform)
        {
            _platform = platform;
        }

        public void Load(Action<string> onLoaded) => _platform.LoadCloud(onLoaded);

        public void Save(string data, bool flush, Action<bool> onDone) => _platform.SaveCloud(data, flush, onDone);
    }
}
