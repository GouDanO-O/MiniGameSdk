using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// Unity主线程调度器
    /// 用于将异步回调调度到主线程执行
    /// 解决在非主线程中无法调用Unity API的问题
    /// </summary>
    public class UnityMainThreadDispatcher : MonoBehaviour
    {
        private static UnityMainThreadDispatcher _instance;
        private static readonly object _lock = new object();
        private static bool _isApplicationQuitting = false;
        
        private readonly Queue<Action> _executionQueue = new Queue<Action>();
        
        /// <summary>
        /// 获取单例实例
        /// </summary>
        public static UnityMainThreadDispatcher Instance
        {
            get
            {
                if (_isApplicationQuitting)
                {
                    return null;
                }
                
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            // 先尝试查找已存在的实例
                            _instance = FindObjectOfType<UnityMainThreadDispatcher>();
                            
                            if (_instance == null)
                            {
                                GameObject go = new GameObject("UnityMainThreadDispatcher");
                                _instance = go.AddComponent<UnityMainThreadDispatcher>();
                                DontDestroyOnLoad(go);
                            }
                        }
                    }
                }
                return _instance;
            }
        }
        
        /// <summary>
        /// 是否存在实例
        /// </summary>
        public static bool Exists => _instance != null;
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void Update()
        {
            ExecutePendingActions();
        }
        
        private void OnApplicationQuit()
        {
            _isApplicationQuitting = true;
        }
        
        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
        
        /// <summary>
        /// 执行队列中的待处理操作
        /// </summary>
        private void ExecutePendingActions()
        {
            lock (_executionQueue)
            {
                while (_executionQueue.Count > 0)
                {
                    Action action = _executionQueue.Dequeue();
                    try
                    {
                        action?.Invoke();
                    }
                    catch (Exception e)
                    {
                        LogUtility.LogError($"[MainThreadDispatcher] 执行操作时异常: {e}");
                    }
                }
            }
        }
        
        /// <summary>
        /// 将操作加入主线程执行队列
        /// </summary>
        /// <param name="action">要执行的操作</param>
        public void Enqueue(Action action)
        {
            if (action == null)
            {
                return;
            }
            
            lock (_executionQueue)
            {
                _executionQueue.Enqueue(action);
            }
        }
        
        /// <summary>
        /// 在主线程执行操作
        /// </summary>
        /// <param name="action">要执行的操作</param>
        public static void RunOnMainThread(Action action)
        {
            if (Instance != null)
            {
                Instance.Enqueue(action);
            }
        }
        
        /// <summary>
        /// 清空执行队列
        /// </summary>
        public void Clear()
        {
            lock (_executionQueue)
            {
                _executionQueue.Clear();
            }
        }
    }
}