#if WxSdk
using System;
using Core.FeiShaMiniGameSdk.Interface;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxNativeInterstitialAd : BasePlatformAd
    {
        private WXCustomAd _wxCustomAd;
        
        private WxPlatformSdk _platformSdk;
        
        private bool _isShowingAd = false;

        private Action<WXADLoadResponse> _onCustomAdLoadAction;

        private Action _onCustomAdCloseAction;
        
        private Action<WXADErrorResponse> _onCustomAdErrorAction;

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
            if(_isShowingAd)
                return;
            
            this.DisposeAd();
            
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
                
            _onCustomAdLoadAction = (data) =>
            {
                if (_wxCustomAd != null)
                {
                    _wxCustomAd.Show((successData) =>
                    {
                        ReportAdStatus(EAdCallBackType.ImpressionAd);
                    }, (failed) =>
                    {
                        _isShowingAd = false;
                    });
                }
            };
                
            _onCustomAdCloseAction = () =>
            {
                if (_wxCustomAd != null)
                {
                    _wxCustomAd.Hide();
                }

                _isShowingAd = false;
                ReportAdStatus(EAdCallBackType.CloseAd);
            };
                
            _onCustomAdErrorAction = (error) =>
            {
                _isShowingAd = false;
                ReportAdStatus(EAdCallBackType.AdShowError,error.errMsg);
            };
                
            _wxCustomAd.OnLoad(_onCustomAdLoadAction);
            _wxCustomAd.OnClose(_onCustomAdCloseAction);
            _wxCustomAd.OnError(_onCustomAdErrorAction);
        }
        
        public override void DisposeAd()
        {
            base.DisposeAd();
            if (this._wxCustomAd != null)
            {
                _wxCustomAd.Hide();
                _wxCustomAd.OffLoad(_onCustomAdLoadAction);
                _wxCustomAd.OffClose(_onCustomAdCloseAction);
                _wxCustomAd.OffError(_onCustomAdErrorAction);
                _wxCustomAd.Destroy();
                _wxCustomAd = null;
            }
        }
    }
    
}
#endif


