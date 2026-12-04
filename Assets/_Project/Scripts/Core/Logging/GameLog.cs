using System.Diagnostics;

namespace ChaosTower.Core.Logging
{
    // Project log with a common prefix. Info is compiled out of release builds (no string building there):
    // in Unity DEBUG = editor or development build.
    public static class GameLog
    {
        private const string Prefix = "[ChaosTower] ";

        [Conditional("DEBUG")]
        public static void Info(string message) => UnityEngine.Debug.Log(Prefix + message);

        public static void Warning(string message) => UnityEngine.Debug.LogWarning(Prefix + message);

        public static void Error(string message) => UnityEngine.Debug.LogError(Prefix + message);
    }
}
