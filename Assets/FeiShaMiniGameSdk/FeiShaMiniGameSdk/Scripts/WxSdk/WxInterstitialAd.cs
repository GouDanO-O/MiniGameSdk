namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxInterstitialAd : BasePlatformAd
    {
        protected override string adType
        {
            get
            {
                return EAdType.Interstitial.ToString();
            }
        }
    }
}