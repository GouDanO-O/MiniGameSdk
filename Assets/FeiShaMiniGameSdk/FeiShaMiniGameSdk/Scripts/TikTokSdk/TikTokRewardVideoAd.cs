using System;
using TTSDK;

#if TikTokSdk
namespace Core.FeiShaMiniGameSdk.TikTokSdk
{
    public class TikTokRewardVideoAd : BasePlatformAd
    {
        private TTRewardedVideoAd _rewardedAd;
        
        private Action<bool> _rewardCallback;
        
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }

        public void PreloadRewardedAd(string adId)
        {
            _rewardedAd = TT.CreateRewardedVideoAd(new CreateRewardedVideoAdParam
            {
                AdUnitId = "your_ad_unit_id"
            });

            _rewardedAd.OnClose += (isEnded) =>
            {
                _rewardCallback?.Invoke(isEnded);
                _rewardCallback = null;
                // 重新预加载
                PreloadRewardedAd(adId);
            };

            _rewardedAd.OnError += (code, msg) =>
            {
                ReportAdStatus(EAdCallBackType.AdShowError, "code:"+code+"---msg:"+msg);
                _rewardCallback?.Invoke(false);
                _rewardCallback = null;
            };
        }

        public override void ShowAd(Action<bool> callBack, string adId)
        {
            base.ShowAd(callBack, adId);
            _rewardCallback = callBack;
            _rewardedAd?.Show();
        }
    }
}
#endif
