namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// SDK初始化状态
    /// </summary>

    public enum EInitState
    {
        /// <summary>
        /// 未初始化
        /// </summary>
        NotInitialized = 0,
        
        /// <summary>
        /// 初始化中
        /// </summary>
        Initializing = 1,
        
        /// <summary>
        /// 已初始化
        /// </summary>
        Initialized = 2,
        
        /// <summary>
        /// 初始化失败
        /// </summary>
        Failed = 3
    }
}