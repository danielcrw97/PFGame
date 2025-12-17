using UnityEngine;

namespace PFGame.Debug
{
    public static class GameLogger
    {
        [System.Diagnostics.Conditional("ENABLE_LOGS")]
        public static void Log(string message, UnityEngine.Object context = null)
        {
            UnityEngine.Debug.Log(message, context);
        }

        [System.Diagnostics.Conditional("ENABLE_LOGS")]
        public static void LogWarning(string message, UnityEngine.Object context = null)
        {
            UnityEngine.Debug.LogWarning(message, context);
        }

        [System.Diagnostics.Conditional("ENABLE_LOGS")]
        public static void LogError(string message, UnityEngine.Object context = null)
        {
            UnityEngine.Debug.LogError(message, context);
        }
    }
}
