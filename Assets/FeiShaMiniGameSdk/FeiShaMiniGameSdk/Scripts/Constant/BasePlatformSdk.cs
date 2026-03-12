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
        public EMiniGamePlatformType PlatformType => MiniGameSdkManager.CurrentPlatform;

        protected abstract int LoginProgressCount { get; }

        protected Dictionary<EAdType, int> _curAdShowCountDict = new Dictionary<EAdType, int>();

        protected int _curLoginParameterCount = 0;

        /// <summary>
        /// SDK配置
        /// </summary>
        protected SdkConfig _config => MiniGameSdkManager.GetSdkConfig();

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

        public virtual void AddToSideBar(Action<bool> callback)
        {
            
        }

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

        public virtual void ShowMultipleRewardVideo(Action<bool> callBack, int showCount, bool isAutoShow)
        {
        }

        public virtual void GameOverShowAd()
        {
        }

        #endregion

        #region 定时器工具

        protected abstract void StartTimeCheck();

        /// <summary>
        /// 生成指定[最小值, 最大值]范围内的随机整数（确保值合法）
        /// </summary>
        /// <param name="minInterval">随机区间最小值</param>
        /// <param name="maxInterval">随机区间最大值</param>
        /// <returns>合法的随机整数</returns>
        protected int GetRandomInterval(int minInterval, int maxInterval)
        {
            // 1. 修正最值：确保最小值 ≤ 最大值
            int effectiveMin = Mathf.Min(minInterval, maxInterval);
            int effectiveMax = Mathf.Max(minInterval, maxInterval);

            // 2. 确保最小值不小于0（避免负的时间间隔）
            effectiveMin = Mathf.Max(0, effectiveMin);

            // 3. 生成[effectiveMin, effectiveMax]闭区间的随机整数
            // Unity的Random.Range(int, int)是左闭右开，所以最大值要+1
            int randomInterval = UnityEngine.Random.Range(effectiveMin, effectiveMax + 1);
            return randomInterval;
        }

        /// <summary>
        /// 启动定时器（基于最小值、最大值生成随机执行间隔）
        /// </summary>
        /// <param name="timerName">定时器唯一名称（用于停止/区分）</param>
        /// <param name="minSeconds">执行间隔最小值（秒）</param>
        /// <param name="maxSeconds">执行间隔最大值（秒）</param>
        /// <param name="action">定时器触发的回调方法</param>
        protected void StartTimer(string timerName, int minSeconds, int maxSeconds, Action action)
        {
            // 校验：最小间隔≤0时直接返回（无意义的定时器）
            if (minSeconds <= 0 && maxSeconds <= 0)
            {
                Debug.LogWarning($"定时器[{timerName}]间隔参数不合法（最小值/最大值均≤0），启动失败");
                return;
            }

            // 先停止同名定时器（避免重复启动）
            StopTimer(timerName);

            // 标记定时器运行状态，并启动协程
            _timerRunning[timerName] = true;
            Coroutine coroutine = CoroutineRunner.Instance.StartCoroutine(
                TimerCoroutine(timerName, minSeconds, maxSeconds, action)
            );
            _runningCoroutines[timerName] = coroutine;
        }

        /// <summary>
        /// 启动单次定时器（延迟指定随机时间后仅执行一次回调，执行后自动停止）
        /// </summary>
        /// <param name="timerName">定时器唯一名称（用于停止/区分）</param>
        /// <param name="minDelaySeconds">延迟时间最小值（秒）</param>
        /// <param name="maxDelaySeconds">延迟时间最大值（秒）</param>
        /// <param name="action">定时器触发的回调方法</param>
        protected void StartOneTimeTimer(string timerName, int delaySeconds, Action action)
        {
            if (delaySeconds <= 0)
            {
                Debug.LogWarning($"单次定时器[{timerName}]延迟时间≤0，立即执行回调");
                action?.Invoke();
                return;
            }

            // 先停止同名定时器（避免重复启动）
            StopTimer(timerName);

            // 标记定时器运行状态，并启动单次协程
            _timerRunning[timerName] = true;
            Coroutine coroutine = CoroutineRunner.Instance.StartCoroutine(
                OneTimeTimerCoroutine(timerName, delaySeconds, action)
            );
            _runningCoroutines[timerName] = coroutine;
        }
        
        /// <summary>
        /// 单次定时器协程（调整为固定延迟）
        /// </summary>
        private IEnumerator OneTimeTimerCoroutine(string timerName, int delaySeconds, Action action)
        {
            // 校验状态：已停止则直接结束
            if (!_timerRunning.TryGetValue(timerName, out bool running) || !running)
            {
                yield break;
            }

            // 等待固定延迟时间（无随机）
            yield return new WaitForSeconds(delaySeconds);

            // 再次校验状态，避免等待期间被手动停止
            if (_timerRunning.TryGetValue(timerName, out running) && running)
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogError($"单次定时器[{timerName}]回调异常：{e.Message}\n{e.StackTrace}");
                }
                finally
                {
                    // 执行完成后自动清理定时器状态
                    StopTimer(timerName);
                }
            }
        }

        
        /// <summary>
        /// 定时器协程逻辑（循环执行，每次间隔随机）
        /// </summary>
        /// <param name="timerName">定时器唯一名称</param>
        /// <param name="minSeconds">执行间隔最小值（秒）</param>
        /// <param name="maxSeconds">执行间隔最大值（秒）</param>
        /// <param name="action">回调方法</param>
        /// <returns>协程迭代器</returns>
        private IEnumerator TimerCoroutine(string timerName, int minSeconds, int maxSeconds, Action action)
        {
            // 循环执行：仅当定时器标记为运行时才继续
            while (_timerRunning.TryGetValue(timerName, out bool running) && running)
            {
                // 生成本次执行的随机间隔（秒）
                int intervalSeconds = GetRandomInterval(minSeconds, maxSeconds);
                // 等待指定间隔
                yield return new WaitForSeconds(intervalSeconds);

                // 再次校验状态（避免等待期间定时器被停止）
                if (_timerRunning.TryGetValue(timerName, out running) && running)
                {
                    try
                    {
                        // 执行回调（空值保护）
                        action?.Invoke();
                    }
                    catch (Exception e)
                    {
                        // 捕获回调执行异常，避免协程崩溃（可根据需求添加日志）
                        Debug.LogError($"定时器[{timerName}]回调执行异常：{e.Message}\n{e.StackTrace}");
                    }
                }
            }
        }

        /// <summary>
        /// 停止指定名称的定时器
        /// </summary>
        /// <param name="timerName">定时器唯一名称</param>
        protected void StopTimer(string timerName)
        {
            // 标记定时器为停止状态
            if (_timerRunning.ContainsKey(timerName))
            {
                _timerRunning[timerName] = false;
            }

            // 停止协程并移除记录
            if (_runningCoroutines.TryGetValue(timerName, out Coroutine coroutine) && coroutine != null)
            {
                CoroutineRunner.Instance.StopCoroutine(coroutine);
                _runningCoroutines.Remove(timerName);
            }
        }

        /// <summary>
        /// 延迟执行指定方法（原有逻辑，无需修改）
        /// </summary>
        /// <param name="delaySeconds">延迟时间（秒）</param>
        /// <param name="action">要执行的方法</param>
        protected void DelayExecute(float delaySeconds, Action action)
        {
            if (delaySeconds <= 0)
            {
                action?.Invoke();
                return;
            }

            CoroutineRunner.Instance.StartCoroutine(DelayCoroutine(delaySeconds, action));
        }

        /// <summary>
        /// 延迟执行协程（原有逻辑，无需修改）
        /// </summary>
        /// <param name="delaySeconds">延迟时间（秒）</param>
        /// <param name="action">要执行的方法</param>
        /// <returns>协程迭代器</returns>
        private IEnumerator DelayCoroutine(float delaySeconds, Action action)
        {
            yield return new WaitForSeconds(delaySeconds);
            action?.Invoke();
        }

        #endregion
    }
}