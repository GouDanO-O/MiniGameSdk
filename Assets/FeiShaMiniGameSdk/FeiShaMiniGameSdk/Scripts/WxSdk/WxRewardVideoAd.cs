#if WxSdk
using System;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxRewardVideoAd : BasePlatformAd
    {
        private WXRewardedVideoAd _rewardVideoAd;
        
        private Action<bool> _rewardCallBack;
        
        private WxPlatformSdk _wxPlatformSdk;
        
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }
        
        public WxRewardVideoAd(WxPlatformSdk wxPlatformSdk)
        {
            _wxPlatformSdk = wxPlatformSdk;         
        }

        public void ShowAd(Action<bool> callBack, string adId)
        {
            this.adId = adId;
            this._rewardCallBack = callBack;

            if (_rewardVideoAd == null)
            {
                _rewardVideoAd = new WXRewardedVideoAd(adId);
            
                _rewardVideoAd.OnLoad((data) =>
                {
                    _rewardVideoAd.Show((data) =>
                    {
                        ReportAdStatus(EAdCallBackType.ImpressionAd);
                    }, (failed) =>
                    {
                        _rewardVideoAd.Load();
                    });
                });
            
                _rewardVideoAd.OnClose((data) =>
                {
                    if (data.isEnded)
                    {
                        ReportAdStatus(EAdCallBackType.SendRewarded);
                    }
                    else
                    {
                        ReportAdStatus(EAdCallBackType.CloseAd);
                    }
                });
            
                _rewardVideoAd.OnError((data) =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError,data.errMsg);
                });
            }
            
            _rewardVideoAd.Load();
        }
        
        public override void ReportAdStatus(EAdCallBackType callBackType)
        {
            base.ReportAdStatus(callBackType);
            if (callBackType == EAdCallBackType.SendRewarded)
            {
                if (_rewardCallBack != null)
                {
                    _rewardCallBack.Invoke(true);
                }
            }
            else if (callBackType == EAdCallBackType.CloseAd)
            {
                if (_rewardCallBack != null)
                {
                    _rewardCallBack.Invoke(false);
                }
                DisposeAd();
            }
        }
        
        public override void ReportAdStatus(EAdCallBackType callBackType, string msg)
        {
            base.ReportAdStatus(callBackType, msg);
            if (callBackType == EAdCallBackType.AdShowError)
            {
                if (_rewardCallBack != null)
                {
                    _rewardCallBack.Invoke(false);
                }

                DisposeAd();
            }
        }
    }
}
#endif