#if HuaweiSdk
using HWWASM;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    public class HuaweiInterstitialAd : BasePlatformAd
    {
        private InterstitialAd _interstitialAd;
        
        private HuaweiPlatformSdk _huaweiPlatformSdk;
        
        protected override string adType
        {
            get
            {
                return EAdType.Interstitial.ToString();
            }
        }
        
        public HuaweiInterstitialAd(HuaweiPlatformSdk huaweiPlatformSdk)
        {
            _huaweiPlatformSdk = huaweiPlatformSdk;         
        }
        
        public override void ShowAd(string adId)
        {
            CreateInterstitialAdOption option = new CreateInterstitialAdOption
            {
                adUnitId = adId,
                success = (data) => { },
                fail = () =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError, $"CreateInterstitialAd fail");
                },
                complete = () => { }
            };
            _interstitialAd = QG.CreateInterstitialAd(option);
            base.ShowAd(adId);
        }

        public override void LoadAd()
        {
            _interstitialAd.Load();
        }

        public override void RegisterAdEvent()
        {
            _interstitialAd.OnLoad(() =>
            {
                _interstitialAd.Show();
                MiniGameSdkManager.AddAdShowCount(EAdType.Interstitial);
                ReportAdStatus(EAdCallBackType.ImpressionAd);
            });
            
            _interstitialAd.OnClose(() =>
            {
                ReportAdStatus(EAdCallBackType.CloseAd);
                DisposeAd();
            });
            
            _interstitialAd.OnClick(() =>
            {
                ReportAdStatus(EAdCallBackType.ClickAd);
            });
            
            _interstitialAd.OnError((error) =>
            {
                ReportAdStatus(EAdCallBackType.AdShowError, "code"+error.errCode+",msg:"+error.errMsg);
                DisposeAd();
            });
        }

        public override void DisposeAd()
        {
            _interstitialAd.OffLoad();
            _interstitialAd.OffClose();
            _interstitialAd.OffClick();
            _interstitialAd.OffError();
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }
    }
}
#endif