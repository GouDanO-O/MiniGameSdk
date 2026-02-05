using System;

namespace Core.FeiShaMiniGameSdk
{
    public class SdkConfig
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppId { get; set; }
        
        /// <summary>
        /// 包名
        /// </summary>
        public string PackageName { get; set; }
        
        /// <summary>
        /// 应用版本
        /// </summary>
        public string AppVersion { get; set; }
        
        /// <summary>
        /// SDK版本
        /// </summary>
        public string SdkVersion { get; set; } = "1.0.0";
        
        /// <summary>
        /// 是否启用日志
        /// </summary>
        public bool EnableLog { get; set; } = true;
        
        /// <summary>
        /// 请求超时时间（秒）
        /// </summary>
        public int RequestTimeout { get; set; } = 10;
        
        /// <summary>
        /// 广告配置
        /// </summary>
        public AdConfig AdSettings { get; set; }
        
        /// <summary>
        /// 打开次数
        /// </summary>
        public int OpenCount { get; set; }
        
        /// <summary>
        /// 本地ID
        /// </summary>
        public string LocalId { get; set; }
        
        /// <summary>
        /// OAID
        /// </summary>
        public string OAID { get; set; }
        
        /// <summary>
        /// 玩家ID
        /// </summary>
        public string PlayerId { get; set; }
        
        public SdkConfig()
        {
            AdSettings = new AdConfig();
        }
    }
    
    [Serializable]
    public class AdConfig
    {
        /// <summary>
        /// Banner广告位ID
        /// </summary>
        public string BannerId { get; set; }
        
        /// <summary>
        /// 插屏广告位ID
        /// </summary>
        public string InterstitialId { get; set; }
        
        /// <summary>
        /// 激励视频广告位ID
        /// </summary>
        public string RewardVideoId { get; set; }
    }
}