using UnityEngine;

namespace Core.FeiShaMiniGameSdk
{

    public static class LogUtility
    {
        private static bool _showLog = true;

        public static bool ShowLog
        {
            get => _showLog;
            set => _showLog = value;
        }

        public static void Log(string message)
        {
            if (_showLog)
            {
                Debug.Log($"{message}");
            }
        }

        public static void LogWarning(string message)
        {
            if (_showLog)
            {
                Debug.LogWarning($"{message}");
            }
        }

        public static void LogError(string message)
        {
            Debug.LogError($"{message}");
        }
    }
}
