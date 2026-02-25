#if WxSdk
using System;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxInterstitialAd : BasePlatformAd
    {
        private WXInterstitialAd _wxInterstitialAd;
        
        protected override string adType
        {
            get
            {
                return EAdType.Interstitial.ToString();
            }
        }

        public void PreloadAd(string temAdId)
        {
            this.adId = temAdId;
            if (_wxInterstitialAd == null)
            {
                _wxInterstitialAd = WX.CreateInterstitialAd(new WXCreateInterstitialAdParam()
                {
                    adUnitId = temAdId
                });
            
                _wxInterstitialAd.OnLoad((data) =>
                {

                });
            
                _wxInterstitialAd.OnClose(() =>
                {
                    ReportAdStatus(EAdCallBackType.CloseAd);
                });
            
                _wxInterstitialAd.OnError((data) =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError,data.errMsg);
                });
            }
        }
        
        public override void ShowAd(string adId)
        {
            base.ShowAd(adId);
            
            _wxInterstitialAd.Show((data) =>
            {
                ReportAdStatus(EAdCallBackType.ImpressionAd);
            }, (failed) =>
            {
                _wxInterstitialAd.Load();
            });
        }
    }
}
#endif

