#if WxSdk
using System;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxRewardVideoAd : BasePlatformAd
    {
        private WXRewardedVideoAd _rewardVideoAd;
        
        private Action<bool> _rewardCallBack;
        
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }

        public void PreloadAd(string temAdId)
        {
            this.adId = temAdId;
            if (_rewardVideoAd == null)
            {
                _rewardVideoAd = WX.CreateRewardedVideoAd(new WXCreateRewardedVideoAdParam()
                {
                    adUnitId = temAdId
                });
            
                _rewardVideoAd.OnLoad((data) =>
                {
                    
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
        }

        public void ShowAd(Action<bool> callBack, string adId)
        {
            base.ShowAd(callBack, adId);
            this._rewardCallBack = callBack;
            
            _rewardVideoAd.Show((data) =>
            {
                ReportAdStatus(EAdCallBackType.ImpressionAd);
            }, (failed) =>
            {
                _rewardVideoAd.Load();
            });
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

        public override void DisposeAd()
        {
            base.DisposeAd();
        }
    }
}
#endif