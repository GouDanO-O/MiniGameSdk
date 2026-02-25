#if WxSdk
using System;
using System.Collections.Generic;
using Core.FeiShaMiniGameSdk.Net;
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
            this._wxPlatformData = new WxPlatformData();
            if (WillShowPrivacyThenInit())
            {
                GlobalEvents.Emit(SdkEventNames.ShowPrivacy);
            }
            else
            {
                GlobalEvents.Emit(SdkEventNames.SdkInitOverTryLogin);
            }
        }
        
        protected override void SdkLoginInternal()
        {
            _curLoginParameterCount = 0;
            WX.InitSDK((int code) =>
            {
                NetManager.Instance.ConnectWithBackLogin(
                    DictToJson(SerializeConnectWithBackData(code)),
                    (response) =>
                    {
                        LogUtility.Log("登录成功: " + response);
                        GlobalEvents.Emit(SdkEventNames.SdkCompleteInitOver, response);
                    },
                    (error) =>
                    {
                        LogUtility.LogError("登录失败: " + error);
                    });
            });
        }

        public override void ConnectToServer()
        {
        }

        protected Dictionary<string, string> SerializeConnectWithBackData(int code)
        {
            var sdkConfig = MiniGameSdkManager.GetSdkConfig();
            
            return new Dictionary<string, string>
            {
                { "code", code.ToString() },
                { "scene", "" },
                { "clickid", "" },
                { "appVersion", sdkConfig.AppVersion },
                { "brand", "" },
                { "packageName", sdkConfig.PackageName },
                { "appId", sdkConfig.AppId },
                { "playerId", sdkConfig.PlayerId },
                { "oaid", sdkConfig.OAID },
                { "localId", sdkConfig.LocalId },
                { "ot", sdkConfig.OpenCount.ToString() },
                { "sdkVersion", sdkConfig.SdkVersion },
                { "platform", PlatformType.ToString().ToLower() }
            };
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
            WX.ExitMiniProgram(new ExitMiniProgramOption()
            {
                success =
                {
                    
                }
            });
        }

        public override void AddToShortCut()
        {
            
        }

        public override void ShareThisGame()
        {
            WX.ShareAppMessage(new ShareAppMessageOption()
            {
                imageUrl = "",
                title =  ""
            });
        }

        public override List<string> GetReconsumeErrorOrders()
        {
            return null;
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

        public override void CompleteInitOver(string netJson)
        {
            base.CompleteInitOver(netJson);
            this._wxPlatformData.AnalysisAdData(netJson);
            this._wxInterstitialAd = new WxInterstitialAd();
            this._wxNativeInterstitialAd = new WxNativeInterstitialAd(this);
            this._wxRewardVideoAd = new WxRewardVideoAd();
            
            this._wxInterstitialAd.PreloadAd(_wxPlatformData.GetAdId(EAdType.Interstitial));
            this._wxRewardVideoAd.PreloadAd(_wxPlatformData.GetAdId(EAdType.RewardVideo));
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

        public WxPlatformData GetWxPlatformData()
        {
            return _wxPlatformData;
        }
    }
}
#endif
