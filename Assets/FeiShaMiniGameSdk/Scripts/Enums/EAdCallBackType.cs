namespace Core.FeiShaMiniGameSdk
{

    public enum EAdCallBackType
    {
        /// <summary>
        /// 广告加载成功
        /// </summary>
        AdLoaded = 0,
        
        /// <summary>
        /// 广告加载失败
        /// </summary>
        AdShowError = 1,
        
        /// <summary>
        /// 广告展示
        /// </summary>
        ImpressionAd = 2,
        
        /// <summary>
        /// 广告关闭
        /// </summary>
        CloseAd = 3,
        
        /// <summary>
        /// 广告点击
        /// </summary>
        ClickAd = 4,
        
        /// <summary>
        /// 激励视频播放完成（获得奖励）
        /// </summary>
        SendRewarded = 5,
    }
}