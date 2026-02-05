#if HuaweiSdk
using System;
using HWWASM;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    public class HuaweiRewardVideoAd: BasePlatformAd
    {
        private RewardedVideoAd _rewardedVideoAd;
        
        private Action<bool> _rewardCallBack;

        private int curShowCount = 0;
        
        private HuaweiPlatformSdk _huaweiPlatformSdk;
        
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }
        
        public HuaweiRewardVideoAd(HuaweiPlatformSdk huaweiPlatformSdk)
        {
            _huaweiPlatformSdk = huaweiPlatformSdk;         
        }
        
        public void ShowAd(Action<bool> callBack,string adId)
        {
            this.adId = adId;
            CreateRewardedVideoAdOption option = new CreateRewardedVideoAdOption
            {
                adUnitId = adId,
                success = res => { },
                fail = res => {
                    ReportAdStatus(EAdCallBackType.AdShowError,"创建激励视频失败: " + res.data + ", code: " + res.code); },
                complete = () => { }
            };
            _rewardedVideoAd = QG.CreateRewardedVideoAd(option);
            this._rewardCallBack = callBack;
            if (curShowCount > 0)
            {
                PreloadAdAndShow();
            }
            else
            {
                LoadAd();
            }
            RegisterAdEvent();
        }

        public override void LoadAd()
        {
            _rewardedVideoAd.Show();
            _rewardedVideoAd.Load();
        }

        public void PreloadAdAndShow()
        {
            _rewardedVideoAd.Load();
        }

        public override void RegisterAdEvent()
        {
            _rewardedVideoAd.OnLoad(() =>
            {
                _rewardedVideoAd.Show();
                MiniGameSdkManager.AddAdShowCount(EAdType.RewardVideo);
                ReportAdStatus(EAdCallBackType.ImpressionAd);
            });
            _rewardedVideoAd.OnError((e) =>
            {
                ReportAdStatus(EAdCallBackType.AdShowError,"error errCode: " + e.errCode + ", errMsg: " + e.errMsg);
            });
            _rewardedVideoAd.OnClose((res) =>
            {
                if (res.isEnded)
                {
                    ReportAdStatus(EAdCallBackType.SendRewarded);
                }
                else
                {
                    ReportAdStatus(EAdCallBackType.CloseAd);
                }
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
            if (_rewardedVideoAd != null)
            {
                _rewardedVideoAd.OffLoad();
                _rewardedVideoAd.OffError();
                _rewardedVideoAd.OffClose();
                _rewardedVideoAd = null;
            }

            _rewardCallBack = null;
            if (_huaweiPlatformSdk.GetPlatformData().PlatformConfigData.WillShowInterstitialWhenRewardVideoShowEnd)
            {
                _huaweiPlatformSdk.ShowInterstitial(false);
            }
        }
    }
}
#endif