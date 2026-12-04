using ChaosTower.Core.Platform;
using UnityEngine;

namespace ChaosTower.PlatformYandex
{
    // Before the first scene: on the Yandex Games site the game runs on YandexPlatformService (D14). In the editor
    // and on a local or LAN test server (no SDK there — the template skips YaGames.init) it keeps the simulation.
    public static class YandexPlatformRegistration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (IsLocalHost(Application.absoluteURL))
                return;
            var service = new YandexPlatformService();
            PlatformFactory.Override = () => service;
#endif
        }

        // Same rule as IsLocalHost() in Assets/WebGLTemplates/YandexGames/index.html.
        public static bool IsLocalHost(string url)
        {
            if (string.IsNullOrEmpty(url))
                return true;
            string host = new System.Uri(url).Host;
            return host == "localhost" || host == "127.0.0.1" || host.EndsWith(".local") || host.StartsWith("10.")
                   || host.StartsWith("192.168.") || IsPrivate172(host);
        }

        private static bool IsPrivate172(string host)
        {
            if (!host.StartsWith("172."))
                return false;
            string[] parts = host.Split('.');
            return parts.Length > 1 && int.TryParse(parts[1], out int second) && second >= 16 && second <= 31;
        }
    }
}
