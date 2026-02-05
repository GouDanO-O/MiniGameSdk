#if WxSdk
using System;
using System.Collections.Generic;
using WeChatWASM;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxPlatformSdk : BasePlatformSdk
    {
        private WxPlatformData _wxPlatformData;
        
        private WxInterstitialAd _wxInterstitialAd;

        private WxRewardVideoAd _wxRewardVideoAd;

        private WxNativeInterstitialAd _wxNativeInterstitialAd;

        protected override int LoginProgressCount
        {
            get
            {
                return 1;
            }
        }

        protected override void InitSdkInternal()
        {
            _curLoginParameterCount = 0;
            WX.InitSDK((int code) =>
            {
                
            });
        }

        public override void ConnectToServer()
        {
            
        }

        protected bool CanIUseThis(string methodName)
        {
            return WX.CanIUse(methodName);
        }

        public override bool WillShowPrivacyThenInit()
        {
            return _wxPlatformData.WillShowPrivacyThenInit;
        }

        protected override void StartTimeCheck()
        {
            
        }

        public override void ExitGame()
        {
            
        }

        public override void AddToShortCut()
        {
            
        }

        public override void ShareThisGame()
        {
            
        }

        public override List<string> GetReconsumeErrorOrders()
        {
            return null;
        }

        protected override void SdkLoginInternal()
        {
            
        }
        
        protected override bool CantAutoShow(EAdType adType)
        {
            if (_curAdShowCountDict.ContainsKey(adType))
            {
                int curMaxCount = _wxPlatformData.GetAdMaxAutoShowCount(adType);

                if (curMaxCount > 0)
                {
                    if (_curAdShowCountDict[adType] > curMaxCount)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        #region IAA

        public override void ShowNativeInterstitial(bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.NativeInterstitial))
                {
                    return;
                }
            }
            
            _wxNativeInterstitialAd.ShowAd(_wxPlatformData.GetAdId(EAdType.NativeInterstitial));
        }

        public override void ShowInterstitial(bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.Interstitial))
                {
                    return;
                }
            }
            
            _wxInterstitialAd.ShowAd(_wxPlatformData.GetAdId(EAdType.Interstitial));
        }

        public override void ShowRewardVideo(Action<bool> callBack, bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.RewardVideo))
                {
                    return;
                }
            }
            
            _wxRewardVideoAd.ShowAd(callBack,_wxPlatformData.GetAdId(EAdType.RewardVideo));
        }

        #endregion
    }
}
#endif
