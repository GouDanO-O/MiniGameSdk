using System;
using System.Collections.Generic;
using System.Threading.Tasks;
#if HuaweiSdk
using Core.FeiShaMiniGameSdk.HuaweiSdk;
#elif WxSdk
using Core.FeiShaMiniGameSdk.WxSdk;
#endif
using Core.FeiShaMiniGameSdk.Interface;
using Core.FeiShaMiniGameSdk.TikTokSdk;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// 小游戏SDK管理器
    /// 统一管理各平台SDK的初始化、登录、广告等功能
    /// 先初始化,在初始化中判断是否需要展示隐私政策
    /// 如果需要,就先展示,同意隐私协议后,下发事件,进行登录
    /// 如果不需要或者已经同意了隐私协议,那么就直接进行登录
    /// </summary>
    public static class MiniGameSdkManager
    {
        private static EMiniGamePlatformType _curPlatformType = EMiniGamePlatformType.Unknown;

        private static EInitState _initState = EInitState.NotInitialized;

        private static IPlatformSdk _platformSdk;

        private static SdkConfig _config;

        /// <summary>
        /// 当前平台类型
        /// </summary>
        public static EMiniGamePlatformType CurrentPlatform => _curPlatformType;

        #region 初始化

        /// <summary>
        /// 初始化SDK
        /// </summary>
        public static void InitAsync(string appId, string packageName, string appVersion, EMiniGamePlatformType platformType = EMiniGamePlatformType.Huawei)
        {
            if (_initState == EInitState.Initializing)
            {
                LogUtility.LogWarning("SDK正在初始化中，请勿重复调用");
                return;
            }

            if (_initState == EInitState.Initialized)
            {
                LogUtility.LogWarning("SDK已初始化完成");
                return;
            }

            _initState = EInitState.Initializing;
            _curPlatformType = platformType;
            _config = new SdkConfig();
            _config.AppId = appId;
            _config.PackageName = packageName;
            _config.AppVersion = appVersion;
            LogUtility.ShowLog = _config.EnableLog;
            try
            {

                if (platformType != EMiniGamePlatformType.TikTok)
                {
                    RegisterEvent();
                    InitLocalData();
                    _platformSdk = CreatePlatformSdk(platformType);
                    LogUtility.Log($"[MiniGameSdk] 开始初始化SDK, 平台: {platformType}, AppId: {_config.AppId}");
                    if (_platformSdk == null)
                    {
                        _initState = EInitState.Failed;
                        return;
                    }

                    _platformSdk.InitSdk();
                }
                else
                {
                    RegisterEvent();
                    _platformSdk = CreatePlatformSdk(platformType);
                    LogUtility.Log($"[MiniGameSdk] 开始初始化SDK, 平台: {platformType}, AppId: {_config.AppId}");
                    if (_platformSdk == null)
                    {
                        _initState = EInitState.Failed;
                        return;
                    }

                    _platformSdk.InitSdk();
                }

            }
            catch (Exception e)
            {
                _initState = EInitState.Failed;
                LogUtility.LogError($"[MiniGameSdk] 初始化异常: {e}");
            }
        }

        /// <summary>
        /// 创建平台
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        private static IPlatformSdk CreatePlatformSdk(EMiniGamePlatformType platformType)
        {
            try
            {
                Debug.Log("CreatePlatformSdk");

                switch (platformType)
                {
                    case EMiniGamePlatformType.Huawei:
#if HuaweiSdk
                    return new HuaweiPlatformSdk();
#endif
                        break;
                    case EMiniGamePlatformType.WeChat:
#if WxSdk
                    return new WxPlatformSdk();
#endif
                        break;
                    case EMiniGamePlatformType.TikTok:
#if TikTokSdk
                        return new TikTokPlatformSdk();
#endif
                        break;
                    default:
                        return null;
                }
                return null;
            }
            catch (Exception e)
            {
                Debug.LogError($"[MiniGameSdk] 创建平台异常: {e}");
                return null;
            }

        }

        #endregion

        public static void Login()
        {
            _platformSdk.Login();
        }

        public static void ConnectToServer()
        {
            if (CurrentPlatform == EMiniGamePlatformType.TikTok)
            {
                InitLocalData();
            }
            _platformSdk.ConnectToServer();
        }

        /// <summary>
        /// 注册事件
        /// </summary>
        private static void RegisterEvent()
        {
            Debug.Log("RegisterEvent");

            GlobalEvents.On(SdkEventNames.SdkInitOverTryLogin, () =>
            {
                LogUtility.Log("[Event] SdkInitOverTryLogin 触发");
                Login();
            });
            GlobalEvents.On(SdkEventNames.SdkLoginOverAndStartConnectToServer, ConnectToServer);
            GlobalEvents.On<string>(SdkEventNames.SdkCompleteInitOver, (data) =>
            {
                CompleteInitOver(data);
            });
            GlobalEvents.On(SdkEventNames.AgreePrivacy, () =>
            {
                LogUtility.Log("[Event] AgreePrivacy 触发");
                Login();
            });
            GlobalEvents.On(SdkEventNames.DisagreePrivacy, ExitGame);
            GlobalEvents.On(SdkEventNames.TryExitGame, ExitGame);
        }

        /// <summary>
        /// 初始化本地数据
        /// </summary>
        private static void InitLocalData()
        {
            Debug.Log("InitLocalData");

            _config.OpenCount = StorageUtility.GetOpenCount();
            _config.LocalId = StorageUtility.GetLocalId();
            LogUtility.Log($"[MiniGameSdk] 本地数据初始化完成: OpenCount={_config.OpenCount}, LocalId={_config.LocalId}");
            Debug.Log($"[MiniGameSdk] 本地数据初始化完成: OpenCount={_config.OpenCount}, LocalId={_config.LocalId}");

        }

        /// <summary>
        /// SDK初始化和登录完毕
        /// </summary>
        /// <param name="netJson"></param>
        private static void CompleteInitOver(string netJson)
        {
            LogUtility.Log("SDK初始化和登录完毕");
            _initState = EInitState.Initialized;
            _platformSdk.CompleteInitOver(netJson);
            SceneManager.LoadScene("EmptyStart");
        }

        #region IAA
        /// <summary>
        /// 获取SDK配置
        /// </summary>
        /// <returns></returns>
        public static SdkConfig GetSdkConfig()
        {
            return _config;
        }

        /// <summary>
        /// Banner广告
        /// </summary>
        public static void ShowBannerAd(bool isAutoShow = false)
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            _platformSdk.ShowBanner(isAutoShow);
        }

        public static void ShowNativeInterstitial(bool isAutoShow = false)
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            _platformSdk.ShowNativeInterstitial(isAutoShow);
        }

        /// <summary>
        /// 加载并显示插屏广告
        /// </summary>
        public static void ShowInterstitialAd(bool isAutoShow = false)
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            _platformSdk.ShowInterstitial(isAutoShow);
        }

        /// <summary>
        /// 显示激励视频广告
        /// </summary>
        public static void ShowRewardedAd(Action<bool> callback, bool isAutoShow = false)
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            _platformSdk.ShowRewardVideo(callback, isAutoShow);
        }

        /// <summary>
        /// 多重激励
        /// </summary>
        /// <param name="callBack"></param>
        /// <param name="showCount"></param>
        /// <param name="isAutoShow"></param>
        public static void ShowMultipleRewardVideoAd(Action<bool> callBack, int showCount = 1, bool isAutoShow = false)
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            _platformSdk.ShowMultipleRewardVideo(callBack, showCount, isAutoShow);
        }

        /// <summary>
        /// 游戏结束调用展示的广告
        /// 0--不展示
        /// 1--插屏
        /// 2--激励
        /// 3--插屏激励轮询
        /// </summary>
        public static void GameOverShowAd()
        {
            if (_initState != EInitState.Initialized)
            {
                LogUtility.LogError("未初始化");
                return;
            }
            
            _platformSdk.GameOverShowAd();
        }

        #endregion

        #region IAP

        /// <summary>
        /// 购买商品
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="callback"></param>
        public static void PurchasingIap(string productId, Action<bool> callback)
        {
            if (_initState != EInitState.Initialized)
            {
                return;
            }
            _platformSdk.PurchasingIap(productId, callback);
        }

        /// <summary>
        /// 正式进入游戏时调用
        /// 用来获取所有补单成功的订单号列表
        /// 防止有订单用户购买了,但是没下发奖励
        /// </summary>
        /// <returns></returns>
        public static List<string> GetReconsumeErrorOrders()
        {
            if (_initState != EInitState.Initialized)
            {
                return null;
            }

            return _platformSdk.GetReconsumeErrorOrders();
        }

        #endregion

        public static void AddAdShowCount(EAdType adType)
        {
            _platformSdk.AddAdShowCount(adType);
        }

        public static void AddAdShowCount(string adType)
        {
            if (adType == nameof(EAdType.Banner))
            {
                _platformSdk.AddAdShowCount(EAdType.Banner);
            }
            else if (adType == nameof(EAdType.Interstitial))
            {
                _platformSdk.AddAdShowCount(EAdType.Interstitial);
            }
            else if (adType == nameof(EAdType.RewardVideo))
            {
                _platformSdk.AddAdShowCount(EAdType.RewardVideo);
            }
            else if (adType == nameof(EAdType.NativeInterstitial))
            {
                _platformSdk.AddAdShowCount(EAdType.NativeInterstitial);
            }
        }

        private static void ExitGame()
        {
            _platformSdk.ExitGame();
            UnRegisterSdk();
        }

        public static void AddToShortCut(Action<bool> callback)
        {
            _platformSdk.AddToShortCut(callback);
        }

        public static void CanGetShortCutReward(Action<bool> callback)
        {
            _platformSdk.CanGetShortCutReward(callback);
        }

        public static void ShartThisGame()
        {
            //TODO 
            //_platformSdk.ShareThisGame();
        }

        public static void AddToSideBar(Action<bool> callback)
        {
            _platformSdk.AddToSideBar(callback);
        }

        private static void UnRegisterSdk()
        {
            GlobalEvents.Clear();
        }
    }
}