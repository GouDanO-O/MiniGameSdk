#if WxSdk
using Core.FeiShaMiniGameSdk.Interface;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxNativeInterstitialAd : BasePlatformAd
    {
        private WXCustomAd _wxCustomAd;
        
        private WxPlatformSdk _platformSdk;

        public WxNativeInterstitialAd(WxPlatformSdk platformSdk)
        {
            _platformSdk = platformSdk;
        }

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
                int top = _platformSdk.GetWxPlatformData().PlatformConfigData.NativeInterstitialTopPosition;
                int width = _platformSdk.GetWxPlatformData().PlatformConfigData.NativeInterstitialWidth;
                _wxCustomAd = WX.CreateCustomAd(new WXCreateCustomAdParam()
                {
                    adUnitId = adId,
                    style = new CustomStyle()
                    {
                        left = 10,
                        top = top,
                        width = width,
                    },
                });
                
                LogUtility.Log("宽高:"+top+"--"+width);
            
                _wxCustomAd.OnLoad((data) =>
                {
                    _wxCustomAd.Show((successData) =>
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

            _wxCustomAd.Show();
        }
    }
}
#endif


