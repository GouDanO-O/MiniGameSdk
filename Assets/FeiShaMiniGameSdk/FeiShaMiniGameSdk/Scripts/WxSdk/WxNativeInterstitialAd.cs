namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxNativeInterstitialAd: BasePlatformAd
    {
        protected override string adType
        {
            get
            {
                return EAdType.NativeInterstitial.ToString();
            }
        }
    }
}