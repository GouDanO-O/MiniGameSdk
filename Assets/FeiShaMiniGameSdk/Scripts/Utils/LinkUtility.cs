using HWWASM;

namespace Core.FeiShaMiniGameSdk
{
    public static class LinkUtility
    {
        public static void OpenLink(string url)
        {
            OpenDeeplinkOption openDeeplinkOption = new OpenDeeplinkOption
            {
                uri = url,
            };
            QG.OpenDeeplink(openDeeplinkOption);
        }
    }
}