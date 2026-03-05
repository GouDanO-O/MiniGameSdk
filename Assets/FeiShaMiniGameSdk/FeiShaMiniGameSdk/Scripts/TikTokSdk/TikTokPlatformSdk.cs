#if TikTokSdk
using System;
using System.Collections.Generic;
using Core.FeiShaMiniGameSdk.Net;
using TTSDK;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.TikTokSdk
{
    public class TikTokPlatformSdk : BasePlatformSdk
    {
        private TikTokPlatformData _tikTokPlatformData;
        
        private TikTokInterstitialAd _tikTokInterstitialAd;
        
        private TikTokRewardVideoAd _tikTokRewardVideoAd;
        
        protected override int LoginProgressCount
        {
            get
            {
                return 1;
            }
        }
        protected override void InitSdkInternal()
        {
            if (this._tikTokPlatformData == null)
            {
                this._tikTokPlatformData = new TikTokPlatformData();
            }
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
            TT.InitSDK((code, env) =>
            {
                if (code == 0)
                {
                    GlobalEvents.Emit(SdkEventNames.SdkLoginOverAndStartConnectToServer);
                }
            });
        }

        public override void ConnectToServer()
        {
            NetManager.Instance.ConnectWithBackLogin(
                DictToJson(SerializeConnectWithBackData()),
                (response) =>
                {
                    LogUtility.Log("登录成功: " + response);
                    GlobalEvents.Emit(SdkEventNames.SdkCompleteInitOver, response);
                },
                (error) =>
                {
                    LogUtility.LogError("登录失败: " + error);
                });
        }

        public override bool WillShowPrivacyThenInit()
        {
            return false;
        }

        protected override void StartTimeCheck()
        {
            
        }

        public override void CompleteInitOver(string netJson)
        {
            base.CompleteInitOver(netJson);
            this._tikTokPlatformData.AnalysisAdData(netJson);
            this._tikTokInterstitialAd = new TikTokInterstitialAd();
            this._tikTokRewardVideoAd = new TikTokRewardVideoAd();
            
            this._tikTokInterstitialAd.ShowAd(_tikTokPlatformData.GetAdId(EAdType.Interstitial));
            this._tikTokRewardVideoAd.PreloadRewardedAd(_tikTokPlatformData.GetAdId(EAdType.RewardVideo));
        }

        public override void ExitGame()
        {
            
        }

        public override void AddToShortCut(Action<bool> callback)
        {
            TT.AddShortcut(
                csCallback: (success) =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(success);
                    }
                    LogUtility.Log($"创建快捷方式: {(success ? "成功" : "失败")}");
                }
            );
        }

        public override void CanGetShortCutReward(Action<bool> callback)
        {
            TT.GetShortcutMissionReward(new GetShortcutMissionRewardParam
            {
                Success = (result) =>
                {
                    if (result.CanReceiveReward)
                    {
                        if (callback != null)
                        {
                            callback.Invoke(true);
                        }
                        Debug.Log("用户可以领取快捷方式奖励");
                    }
                    else
                    {
                        if (callback != null)
                        {
                            callback.Invoke(false);
                        }
                        Debug.Log("用户暂不可领取奖励");
                    }
                },
                Fail = (error) =>
                {
                    if (callback != null)
                    {
                        callback.Invoke(false);
                    }
                    Debug.Log($"获取失败: {error.ErrMsg}");
                },
                Complete = () =>
                {
                    Debug.Log("请求完成");
                }
            });
        }

        public override void ShareThisGame()
        {
            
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
            
            _tikTokInterstitialAd.ShowAd(_tikTokPlatformData.GetAdId(EAdType.Interstitial));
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
            
            _tikTokRewardVideoAd.ShowAd(callBack,_tikTokPlatformData.GetAdId(EAdType.RewardVideo));
        }

        public override List<string> GetReconsumeErrorOrders()
        {
            return null;
        }
        
        protected override bool CantAutoShow(EAdType adType)
        {
            if (_curAdShowCountDict.ContainsKey(adType))
            {
                int curMaxCount = _tikTokPlatformData.GetAdMaxAutoShowCount(adType);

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
    }
}
#endif
