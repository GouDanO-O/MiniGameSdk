using System;
using Core.FeiShaMiniGameSdk.Interface;
#if HuaweiSdk
using Core.FeiShaMiniGameSdk.HuaweiSdk;
#elif WxSdk

#endif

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
        public static void InitAsync(string appId,string packageName,string appVersion, EMiniGamePlatformType platformType = EMiniGamePlatformType.Huawei)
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
            _config = new SdkConfig();
            _config.AppId = appId;
            _config.PackageName = packageName;
            _config.AppVersion = appVersion; 
            LogUtility.ShowLog = _config.EnableLog;

            try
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
            _curPlatformType = platformType;
            if (platformType == EMiniGamePlatformType.WeChat)
            {
                
            }
            else if (platformType == EMiniGamePlatformType.Huawei)
            {
#if HuaweiSdk
                           return new HuaweiPlatformSdk();     
#endif
            }
            else
            {
                return null;
            }
            
            return null;
        }
        
        #endregion
        
        public static void Login()
        {
            _platformSdk.Login();
        }

        public static void ConnectToServer()
        {
            _platformSdk.ConnectToServer();
        }

        /// <summary>
        /// 注册事件
        /// </summary>
        private static void RegisterEvent()
        {
            GlobalEvents.On(SdkEventNames.SdkInitOverTryLogin, Login);
            GlobalEvents.On(SdkEventNames.SdkLoginOverAndStartConnectToServer, ConnectToServer);
            GlobalEvents.On<string>(SdkEventNames.SdkCompleteInitOver, (data) => { CompleteInitOver(data); });
            GlobalEvents.On(SdkEventNames.AgreePrivacy, Login);
            GlobalEvents.On(SdkEventNames.DisagreePrivacy, ExitGame);
            GlobalEvents.On(SdkEventNames.TryExitGame, ExitGame);
        }
        
        /// <summary>
        /// 初始化本地数据
        /// </summary>
        private static void InitLocalData()
        {
            _config.OpenCount = StorageUtility.GetOpenCount();
            _config.LocalId = StorageUtility.GetLocalId();
            LogUtility.Log($"[MiniGameSdk] 本地数据初始化完成: OpenCount={_config.OpenCount}, LocalId={_config.LocalId}");
        }
        
        /// <summary>
        /// SDK初始化和登录完毕
        /// </summary>
        /// <param name="netJson"></param>
        private static void CompleteInitOver(string netJson)
        {
            _initState = EInitState.Initialized;
            _platformSdk.CompleteInitOver(netJson);
            //SceneManager.LoadScene("GameTester");
        }
        
        #region 广告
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
        public static void ShowBannerAd(bool isAutoShow=false)
        {
            if (_initState != EInitState.Initialized)
            {
                return;
            }
            _platformSdk.ShowBanner(isAutoShow);
        }
        
        /// <summary>
        /// 加载并显示插屏广告
        /// </summary>
        public static void ShowInterstitialAd(bool isAutoShow=false)
        {
            if (_initState != EInitState.Initialized)
            {
                return;
            }
            _platformSdk.ShowInterstitial(isAutoShow);
        }
        
        /// <summary>
        /// 显示激励视频广告
        /// </summary>
        public static void ShowRewardedAd(Action<bool> callback, bool isAutoShow =false)
        {
            if (_initState != EInitState.Initialized)
            {
                return;
            }
            _platformSdk.ShowRewardVideo(callback,isAutoShow);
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
                return;
            }
            _platformSdk.ShowMultipleRewardVideo(callBack, showCount, isAutoShow);
        }
        
        #endregion

        private static void ExitGame()
        {
            _platformSdk.ExitGame();
            UnRegisterSdk();
        }

        public static void AddToShortCut()
        {
            _platformSdk.AddToShortCut();
        }

        
        public static void ShartThisGame()
        {
            //TODO 
            //_platformSdk.ShareThisGame();
        }
        
        private static void UnRegisterSdk()
        {
            GlobalEvents.Clear();
        }
    }
}