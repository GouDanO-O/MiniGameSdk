#if HuaweiSdk
using HWWASM;
#elif WxSdk
            
#endif


namespace Core.FeiShaMiniGameSdk
{
    public static class LinkUtility
    {
        public static void OpenLink(string url)
        {
#if HuaweiSdk
            OpenDeeplinkOption openDeeplinkOption = new OpenDeeplinkOption
            {
                uri = url,
            };
            QG.OpenDeeplink(openDeeplinkOption);
#elif WxSdk
            
#endif

        }
    }
}