#if HuaweiSdk
using HWWASM;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    public class HuaweiBannerAd : BasePlatformAd
    {
        private BannerAd _bannerAd;
        
        private HuaweiPlatformSdk _huaweiPlatformSdk;
        
        protected override string adType
        {
            get
            {
                return EAdType.Banner.ToString();
            }
        }

        public HuaweiBannerAd(HuaweiPlatformSdk huaweiPlatformSdk)
        {
            _huaweiPlatformSdk = huaweiPlatformSdk;         
        }
        
        public void ShowAd(string adId,double topHeight,int bannerFreshTime)
        {
            if (bannerFreshTime <= 30)
            {
                bannerFreshTime = 30;
            }
            CreateBannerOption option = new CreateBannerOption
            {
                adUnitId = adId,
                style = new BannerStyle{
                    top = topHeight,
                    left = 0,
                    width = 360,
                    height = 57,
                    realWidth = 360,
                    realHeight = 57
                },
                adIntervals = bannerFreshTime,
                success = (data) => {  },
                fail = () =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError);
                },
                complete = () => { }
            };
            _bannerAd = QG.CreateBannerAd(option);
            LoadAd();
            RegisterAdEvent();
        }

        public override void LoadAd()
        {
            _bannerAd.Show();
        }

        public override void RegisterAdEvent()
        {
            _bannerAd.OnLoad(() =>
            {
                ReportAdStatus(EAdCallBackType.ImpressionAd);
            });
            
            _bannerAd.OnClose(() =>
            {
                HideBanner();
                ReportAdStatus(EAdCallBackType.CloseAd);
            });
            
            _bannerAd.OnError((error) =>
            {
                ReportAdStatus(EAdCallBackType.AdShowError,"code:"+error.errCode+",msg:"+error.errMsg);
            });
        }

        public void HideBanner()
        {
            _bannerAd.Hide();
        }

        public override void DisposeAd()
        {
            _bannerAd.OffLoad();
            _bannerAd.OffClose();
            _bannerAd.OffError();
           _bannerAd.Destroy();
           _bannerAd = null;
        }
    }
}
#endif