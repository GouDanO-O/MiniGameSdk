using UnityEngine;
#if WxSdk
using WeChatWASM;
#endif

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
#if WxSdk
                WX.WriteLog(message);
#else
                Debug.Log($"{message}");
#endif

            }
        }

        public static void LogWarning(string message)
        {
            if (_showLog)
            {
#if WxSdk
                WX.WriteWarn(message);
#else
                Debug.LogWarning($"{message}");
#endif

            }
        }

        public static void LogError(string message)
        {
#if WxSdk
            WX.WriteWarn(message);
#else
            Debug.LogError($"{message}");
#endif

        }
    }
}
