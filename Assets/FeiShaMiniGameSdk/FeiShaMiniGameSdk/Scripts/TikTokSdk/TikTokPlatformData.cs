#if TikTokSdk
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.TikTokSdk
{
    public class TikTokPlatformData  : BasePlatformData
    {
        public TikTokPlatformConfigData PlatformConfigData { get; set; }
        
        public override bool WillShowPrivacyThenInit { get; }

        public override Dictionary<EAdType, string> DefaultAdIds { get; set; } = new Dictionary<EAdType, string>()
        {
            { EAdType.Interstitial, "" },
            { EAdType.RewardVideo, "" }
        };
        
        public override void AnalysisAdData(string netJson)
        {
            this.NetAdIds = new Dictionary<EAdType, string>();

            TikTokLoginResponse loginResponse = JsonUtility.FromJson<TikTokLoginResponse>(netJson);
            var adData = loginResponse?.data?.addata;
            if (adData == null)
            {
                LogUtility.Log("广告位数据为空，使用默认配置");
                return;
            }

            MiniGameSdkManager.GetSdkConfig().OAID = loginResponse.data?.oaid;

            LogUtility.Log($"广告位数据: {UnityEngine.JsonUtility.ToJson(adData)}");
            if (!string.IsNullOrEmpty(adData.splash))
                NetAdIds[EAdType.Splash] = adData.splash;

            if (!string.IsNullOrEmpty(adData.banner))
                NetAdIds[EAdType.Banner] = adData.banner;
            
            if (!string.IsNullOrEmpty(adData.nativeInterstitial))
                NetAdIds[EAdType.NativeInterstitial] = adData.nativeInterstitial;

            if (!string.IsNullOrEmpty(adData.interstitial))
                NetAdIds[EAdType.Interstitial] = adData.interstitial;

            if (!string.IsNullOrEmpty(adData.reward))
            {
                NetAdIds[EAdType.RewardVideo] = adData.reward;
            }

            this.AnalysisPlatformData(netJson);
        }

        public override void AnalysisPlatformData(string netJson)
        {
            PlatformConfigData = new TikTokPlatformConfigData();
            TikTokLoginResponse loginResponse = JsonUtility.FromJson<TikTokLoginResponse>(netJson);
            PlatformConfigData = loginResponse?.data?.config;
        }
        
        public int GetAdMaxAutoShowCount(EAdType adType)
        {
            if (adType == EAdType.Interstitial)
            {
                return PlatformConfigData.InterstitialMaxRefreshCount;
            }
            else if (adType == EAdType.RewardVideo)
            {
                return PlatformConfigData.RewardMaxRefreshCount;
            }
            return 0;
        }
    }
    
    [Serializable]
    public class TikTokLoginResponse
    {
        public int code;

        public TikTokLoginResponseData data;
    }

    [Serializable]
    public class TikTokLoginResponseData
    {
        public BasePlatformData.AdDataConfig addata;

        public TikTokPlatformConfigData config;

        public string oaid;

        public TikTokIapData iapData;
    }

    [Serializable]
    public class TikTokIapData
    {
        public string publicKey;

        public TikTokCommodityData[] productIds;
    }

    [Serializable]
    public class TikTokCommodityData
    {
        public int priceType;

        public string commodityId;
    }

    [Serializable]
    public class TikTokPlatformConfigData
    {
        public string interstitialRefreshTimeMin;
        public string interstitialRefreshTimeMax;
        public string interstitialMaxRefreshCount;
        
        public string rewardVideoRefreshTimeMin;
        public string rewardVideoRefreshTimeMax;
        public string rewardMaxRefreshCount;

        public string showAdType;
        public string startRefreshTime;
        
        public  int InterstitialRefreshTimeMin => ParseInt(interstitialRefreshTimeMin);
        public int  InterstitialRefreshTimeMax => ParseInt(interstitialRefreshTimeMax);
        public int  InterstitialMaxRefreshCount => ParseInt(interstitialMaxRefreshCount);

        public int RewardVideoRefreshTimeMin => ParseInt(rewardVideoRefreshTimeMin);
        public int RewardVideoRefreshTimeMax => ParseInt(rewardVideoRefreshTimeMax);
        public int RewardMaxRefreshCount => ParseInt(rewardMaxRefreshCount);

        public int  ShowAdType => ParseInt(showAdType);
        public int  StartRefreshTime => ParseInt(startRefreshTime);

        private static int ParseInt(string value, int defaultValue = 0)
        {
            return int.TryParse(value, out var result) ? result : defaultValue;
        }

        private static bool ParseBool(string value, bool defaultValue = false)
        {
            if (string.IsNullOrEmpty(value)) return defaultValue;

            // 支持 "true"/"false" 和 "1"/"0" 两种格式
            if (bool.TryParse(value, out var boolResult)) return boolResult;
            if (int.TryParse(value, out var intResult)) return intResult != 0;

            return defaultValue;
        }
    }
}
#endif
