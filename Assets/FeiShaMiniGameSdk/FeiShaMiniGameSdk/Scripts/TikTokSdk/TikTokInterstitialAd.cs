using TTSDK;
using UnityEngine;

#if TikTokSdk
namespace Core.FeiShaMiniGameSdk.TikTokSdk
{
    public class TikTokInterstitialAd : BasePlatformAd
    {
        private TTInterstitialAd _ttInterstitialAd;
        
        private float _lastShowTime = 0f;
        private const float MIN_INTERVAL = 30f; // 最小间隔30秒
        
        protected override string adType
        {
            get
            {
                return EAdType.Interstitial.ToString();
            }
        }
        
        public override void ShowAd(string adId)
        {
            if (Time.time - _lastShowTime < MIN_INTERVAL)
            {
                LogUtility.Log($"距离上次展示不足 {MIN_INTERVAL} 秒，请稍后再试");
                return;
            }
            
            base.ShowAd(adId);
            _ttInterstitialAd = TT.CreateInterstitialAd(new CreateInterstitialAdParam
            {
                InterstitialAdId  = adId  
            });

            _ttInterstitialAd.OnClose += () =>
            {
                ReportAdStatus(EAdCallBackType.CloseAd);
                _lastShowTime = Time.time;
                _ttInterstitialAd = null;
            };

            _ttInterstitialAd.OnError += (code, message) =>
            {
                ReportAdStatus(EAdCallBackType.AdShowError, "code:"+code+"---msg:"+message);
                _ttInterstitialAd = null;
            };
            
            _ttInterstitialAd.Show();
        }

        public override void DisposeAd()
        {
            base.DisposeAd();
            _ttInterstitialAd?.Destroy();
        }
    }
}
#endif
