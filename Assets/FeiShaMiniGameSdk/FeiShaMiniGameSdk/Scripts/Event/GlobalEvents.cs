using System;
using System.Collections.Generic;

namespace Core.FeiShaMiniGameSdk
{

    public static class GlobalEvents
    {
        private static readonly Dictionary<string, List<Delegate>> _eventDict = new Dictionary<string, List<Delegate>>();
        private static readonly object _lock = new object();

        /// <summary>
        /// 订阅事件
        /// </summary>
        public static void On(string eventName, Action callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
                return;
            
            lock (_lock)
            {
                if (!_eventDict.ContainsKey(eventName))
                {
                    _eventDict[eventName] = new List<Delegate>();
                }
                _eventDict[eventName].Add(callback);
            }
        }
        
        public static void On<T>(string eventName, Action<T> callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
                return;
            
            lock (_lock)
            {
                if (!_eventDict.ContainsKey(eventName))
                {
                    _eventDict[eventName] = new List<Delegate>();
                }
                _eventDict[eventName].Add(callback);
            }
        }
        
        public static void On<T1, T2>(string eventName, Action<T1, T2> callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
                return;
            
            lock (_lock)
            {
                if (!_eventDict.ContainsKey(eventName))
                {
                    _eventDict[eventName] = new List<Delegate>();
                }
                _eventDict[eventName].Add(callback);
            }
        }
        
        /// <summary>
        /// 触发事件
        /// </summary>
        public static void Emit(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            
            List<Delegate> callbacks;
            lock (_lock)
            {
                if (!_eventDict.TryGetValue(eventName, out callbacks))
                    return;
                callbacks = new List<Delegate>(callbacks); // 复制列表避免修改冲突
            }
            
            foreach (var callback in callbacks)
            {
                try
                {
                    (callback as Action)?.Invoke();
                }
                catch (Exception e)
                {
                    LogUtility.LogError($"事件 {eventName} 回调执行失败: {e.Message}");
                }
            }
        }
        
        public static void Emit<T>(string eventName, T arg)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            
            List<Delegate> callbacks;
            lock (_lock)
            {
                if (!_eventDict.TryGetValue(eventName, out callbacks))
                    return;
                callbacks = new List<Delegate>(callbacks);
            }
            
            foreach (var callback in callbacks)
            {
                try
                {
                    (callback as Action<T>)?.Invoke(arg);
                }
                catch (Exception e)
                {
                    LogUtility.LogError($"事件 {eventName} 回调执行失败: {e.Message}");
                }
            }
        }

        public static void Emit<T1, T2>(string eventName, T1 arg1, T2 arg2)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            
            List<Delegate> callbacks;
            lock (_lock)
            {
                if (!_eventDict.TryGetValue(eventName, out callbacks))
                    return;
                callbacks = new List<Delegate>(callbacks);
            }
            
            foreach (var callback in callbacks)
            {
                try
                {
                    (callback as Action<T1, T2>)?.Invoke(arg1, arg2);
                }
                catch (Exception e)
                {
                    LogUtility.LogError($"事件 {eventName} 回调执行失败: {e.Message}");
                }
            }
        }
        
        /// <summary>
        /// 取消订阅事件
        /// </summary>
        public static void Off(string eventName, Delegate callback = null)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            
            lock (_lock)
            {
                if (!_eventDict.ContainsKey(eventName))
                    return;
                
                if (callback == null)
                {
                    _eventDict.Remove(eventName);
                }
                else
                {
                    _eventDict[eventName].Remove(callback);
                }
            }
        }
        
        /// <summary>
        /// 清除所有事件
        /// </summary>
        public static void Clear()
        {
            lock (_lock)
            {
                _eventDict.Clear();
            }
        }
    }
    

    public static class SdkEventNames
    {
        /// <summary>
        /// sdk初始化完毕,进行登录
        /// </summary>
        public const string SdkInitOverTryLogin = "SdkInitOverTryLogin";
        /// <summary>
        /// Sdk初始化完毕,但是登录失败
        /// </summary>
        public const string SdkInitOverButLoginFailed = "SdkInitOverButLoginFailed";
        /// <summary>
        /// 初始化完毕,登录也成功,进行链接服务器
        /// </summary>
        public const string SdkLoginOverAndStartConnectToServer = "SdkLoginOverAndStartConnectToServer";
        /// <summary>
        /// sdk初始化完毕,同时也登录成功,并且也拿到了服务器返回的数据
        /// </summary>
        public const string SdkCompleteInitOver = "SdkCompleteInitOver";
        /// <summary>
        /// 展示隐私政策
        /// </summary>
        public const string ShowPrivacy = "ShowPrivacy";
        /// <summary>
        /// 同意隐私协议
        /// </summary>
        public const string AgreePrivacy = "AgreePrivacy";
        /// <summary>
        /// 不同意隐私协议
        /// </summary>
        public const string DisagreePrivacy = "DisagreePrivacy";

        /// <summary>
        /// 重新消耗已支付且未消耗的订单
        /// 发送事件时会携带商品的ID,请根据商品去进行筛选对应的商品去进行下发奖励
        /// </summary>
        public const string ReconsumeErrorOrders = "ReconsumeErrorOrders";
        /// <summary>
        /// 尝试退出游戏
        /// </summary>
        public const string TryExitGame = "TryExitGame";
    }
}