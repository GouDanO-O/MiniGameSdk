#if WxSdk
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxNativeInterstitialAd : BasePlatformAd
    {
        private WXCustomAd _wxCustomAd;
        
        protected override string adType
        {
            get
            {
                return EAdType.NativeInterstitial.ToString();
            }
        }

        public override void ShowAd(string adId)
        {
            base.ShowAd(adId);
            if (_wxCustomAd == null)
            {
                _wxCustomAd = new WXCustomAd(adId,new CustomStyle()
                {
                    left = 10,
                    top = 75,
                    width = 375,
                });
            
                _wxCustomAd.OnLoad((data) =>
                {
                    _wxCustomAd.Show((data) =>
                    {
                        ReportAdStatus(EAdCallBackType.ImpressionAd);
                    }, (failed) =>
                    {
                        
                    });
                });
            
                _wxCustomAd.OnClose(() =>
                {
                    _wxCustomAd.Hide();
                    ReportAdStatus(EAdCallBackType.CloseAd);
                });
            
                _wxCustomAd.OnError((data) =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError,data.errMsg);
                });
            }
            
           
        }
    }
}
#endif


