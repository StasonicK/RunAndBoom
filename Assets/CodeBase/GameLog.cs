using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace CodeBase
{
    // Info logs are compiled out of release builds: calls and their string formatting cost nothing
    // there. Warnings and errors still go through Debug directly.
    public static class GameLog
    {
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(object message) =>
            Debug.Log(message);

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(object message, UnityEngine.Object context) =>
            Debug.Log(message, context);
    }
}
