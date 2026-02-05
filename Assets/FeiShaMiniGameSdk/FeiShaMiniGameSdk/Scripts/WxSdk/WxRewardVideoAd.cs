namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxRewardVideoAd : BasePlatformAd
    {
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }
    }
}