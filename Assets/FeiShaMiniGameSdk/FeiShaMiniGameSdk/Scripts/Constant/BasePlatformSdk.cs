using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.FeiShaMiniGameSdk.Interface;
using Core.FeiShaMiniGameSdk.Net;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// 平台SDK基类
    /// 所有平台SDK都应继承此类
    /// </summary>
    public abstract class BasePlatformSdk : IPlatformSdk
    {
        /// <summary>
        /// 平台类型
        /// </summary>
        public EMiniGamePlatformType PlatformType =>MiniGameSdkManager.CurrentPlatform;

        protected abstract int LoginProgressCount { get; }
        
        protected Dictionary<EAdType, int> _curAdShowCountDict = new Dictionary<EAdType, int>();

        protected int _curLoginParameterCount = 0;
        
        /// <summary>
        /// SDK配置
        /// </summary>
        protected SdkConfig _config =>MiniGameSdkManager.GetSdkConfig();
        
        protected Dictionary<string, bool> _timerRunning = new Dictionary<string, bool>();
        
        private Dictionary<string, Coroutine> _runningCoroutines = new Dictionary<string, Coroutine>();

        #region 初始化

        /// <summary>
        /// 初始化SDK
        /// </summary>
        public void InitSdk()
        {
            LogUtility.Log($"[{PlatformType}] 开始初始化SDK...");
            try
            {
                InitSdkInternal();
            }
            catch (OperationCanceledException)
            {
                LogUtility.LogError($"[{PlatformType}] SDK初始化超时");
            }
        }

        /// <summary>
        /// 子类实现具体初始化逻辑
        /// </summary>
        /// <returns>初始化结果</returns>
        protected abstract void InitSdkInternal();
        
        #endregion

        #region 登录
        
        /// <summary>
        /// 登录
        /// </summary>
        public void Login()
        {
            LogUtility.Log($"[{PlatformType}] 开始登录...");
            
            try
            {
                SdkLoginInternal();
            }
            catch (OperationCanceledException)
            {
                LogUtility.LogError($"[{PlatformType}] 登录异常");
            }
        }

        /// <summary>
        /// 链接服务器
        /// </summary>
        public abstract void ConnectToServer();
        
        /// <summary>
        /// 子类实现具体登录逻辑
        /// </summary>
        /// <returns>登录结果</returns>
        protected abstract void SdkLoginInternal();
        
        /// <summary>
        /// 序列化连接后台的数据
        /// </summary>
        protected virtual Dictionary<string, string> SerializeConnectWithBackData()
        {
            var sdkConfig = MiniGameSdkManager.GetSdkConfig();
            
            return new Dictionary<string, string>
            {
                { "code", "" },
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
        
        protected void AddLoginParameterCount()
        {
            _curLoginParameterCount++;
            if (_curLoginParameterCount == LoginProgressCount)
            {
                GlobalEvents.Emit(SdkEventNames.SdkLoginOverAndStartConnectToServer);
            }
        }

        protected abstract bool CantAutoShow(EAdType adType);
        
        /// <summary>
        /// 字典转JSON字符串
        /// </summary>
        protected string DictToJson(Dictionary<string, string> dict)
        {
            var pairs = new List<string>();
            foreach (var kvp in dict)
            {
                pairs.Add($"\"{kvp.Key}\":\"{kvp.Value}\"");
            }
            return "{" + string.Join(",", pairs) + "}";
        }
        
        /// <summary>
        /// 初始化和登录完成
        /// </summary>
        /// <param name="isSuccess"></param>
        public virtual void CompleteInitOver(string netJson)
        {
            
        }

        public virtual void AddAdShowCount(EAdType adType)
        {
            
        }

        /// <summary>
        /// 退出游戏
        /// </summary>
        public abstract void ExitGame();

        /// <summary>
        /// 添加桌面
        /// </summary>
        public abstract void AddToShortCut(Action<bool> callback);

        public abstract void CanGetShortCutReward(Action<bool> callback);

        /// <summary>
        /// 分享
        /// </summary>
        public abstract void ShareThisGame();

        public virtual void PurchasingIap(string productId, Action<bool> callback)
        {
            
        }

        public abstract List<string> GetReconsumeErrorOrders();

        public virtual void RestorePurchases(Action<List<string>> callback)
        {
            
        }

        public virtual void ConsumePurchases(string productId, Action<bool> callback)
        {
            
        }

        #endregion

        #region 广告

        public abstract bool WillShowPrivacyThenInit();

        public virtual void ShowBanner(bool isAutoShow)
        {
            
        }

        public virtual void ShowNativeInterstitial(bool isAutoShow)
        {
            
        }

        public virtual void ShowInterstitial(bool isAutoShow)
        {
            
        }

        public virtual void ShowRewardVideo(Action<bool> callBack, bool isAutoShow)
        {
            
        }

        public virtual void ShowMultipleRewardVideo(Action<bool> callBack,int showCount, bool isAutoShow)
        {
            
        }

        public virtual void GameOverShowAd()
        {
            
        }

        #endregion

        #region 定时器工具

        protected abstract void StartTimeCheck();
        
        protected int GetRandomInterval(int baseGap, int randomOffset)
        {
            if (randomOffset <= 0)
                return baseGap;
            
            int minInterval = Mathf.Max(0, baseGap - randomOffset);
            int maxInterval = baseGap + randomOffset;
            
            int randomInterval = UnityEngine.Random.Range(minInterval, maxInterval + 1);
            return randomInterval;
        }
        
        protected void StartTimer(string timerName, int baseGapSeconds, int randomOffsetSeconds, Action action)
        {
            if (baseGapSeconds <= 0)
            {
                return;
            }

            StopTimer(timerName);

            _timerRunning[timerName] = true;
            var coroutine = CoroutineRunner.Instance.StartCoroutine(
                TimerCoroutine(timerName, baseGapSeconds, randomOffsetSeconds, action)
            );
            _runningCoroutines[timerName] = coroutine;
        }

        private IEnumerator TimerCoroutine(string timerName, int baseGapSeconds, int randomOffsetSeconds, Action action)
        {
            while (_timerRunning.TryGetValue(timerName, out bool running) && running)
            {
                int intervalSeconds = GetRandomInterval(baseGapSeconds, randomOffsetSeconds);
                yield return new WaitForSeconds(intervalSeconds);

                if (_timerRunning.TryGetValue(timerName, out running) && running)
                {
                    try
                    {
                        action?.Invoke();
                    }
                    catch (Exception e)
                    {
                        
                    }
                }
            }
        }

        protected void StopTimer(string timerName)
        {
            _timerRunning[timerName] = false;

            if (_runningCoroutines.TryGetValue(timerName, out var coroutine) && coroutine != null)
            {
                CoroutineRunner.Instance.StopCoroutine(coroutine);
                _runningCoroutines.Remove(timerName);
            }
        }

        protected void DelayExecute(float delaySeconds, Action action)
        {
            if (delaySeconds <= 0)
            {
                action?.Invoke();
                return;
            }

            CoroutineRunner.Instance.StartCoroutine(DelayCoroutine(delaySeconds, action));
        }

        private IEnumerator DelayCoroutine(float delaySeconds, Action action)
        {
            yield return new WaitForSeconds(delaySeconds);
            action?.Invoke();
        }
        
        #endregion
        
        
    }
}