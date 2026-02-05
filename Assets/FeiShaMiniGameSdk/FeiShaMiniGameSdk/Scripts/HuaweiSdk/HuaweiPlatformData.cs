#if HuaweiSdk
using System;
using System.Collections.Generic;
using Core.FeiShaMiniGameSdk.Interface;
using Core.FeiShaMiniGameSdk.Net;
using HWWASM;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    public class HuaweiPlatformData : BasePlatformData
    {
        public HuaweiPlatformConfigData PlatformConfigData { get; set; }
        
        public GetLaunchOptionsSyncResult LaunchOptionsSyncResult { get; set; }
        
        public GetSystemInfoSuccessResult SystemInfoOption { get; set; }

        public override bool WillShowPrivacyThenInit {
            get
            {
                return true;
            }
        }

        public override Dictionary<EAdType, string> DefaultAdIds { get; set; } = new Dictionary<EAdType, string>()
        {
            { EAdType.Banner, "testw6vs28auh3" },
            { EAdType.Interstitial, "testb4znbuh3n2" },
            { EAdType.RewardVideo, "testx9dtjwj8hp" }
        };

        public override void AnalysisAdData(string netJson)
        {
            this.NetAdIds = new Dictionary<EAdType, string>();

            HuaweiLoginResponse loginResponse = JsonUtility.FromJson<HuaweiLoginResponse>(netJson);
            var adData = loginResponse?.data?.addata;
            if (adData == null)
            {
                LogUtility.Log("广告位数据为空，使用默认配置");
                return;
            }
            
            LogUtility.Log($"广告位数据: {UnityEngine.JsonUtility.ToJson(adData)}");
            if (!string.IsNullOrEmpty(adData.splash))
                NetAdIds[EAdType.Splash] = adData.splash;
            
            if (!string.IsNullOrEmpty(adData.banner))
                NetAdIds[EAdType.Banner] = adData.banner;
            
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
            PlatformConfigData = new HuaweiPlatformConfigData();
            HuaweiLoginResponse loginResponse = JsonUtility.FromJson<HuaweiLoginResponse>(netJson);
            PlatformConfigData = loginResponse?.data?.config;
        }

        public int GetRandomMultipleRewardVideoCount()
        {
            if (PlatformConfigData.MaxMultipleRewardVideoCount <= 0 || PlatformConfigData.MinMultipleRewardVideoCount <= 0)
                return 1;

            if (PlatformConfigData.MaxMultipleRewardVideoCount <= PlatformConfigData.MinMultipleRewardVideoCount)
                return PlatformConfigData.MinMultipleRewardVideoCount;
            
            return Random.Range(PlatformConfigData.MinMultipleRewardVideoCount, PlatformConfigData.MaxMultipleRewardVideoCount + 1);
        }

        public int GetAdMaxAutoShowCount(EAdType adType)
        {
            if (adType == EAdType.Interstitial)
            {
                return PlatformConfigData.InterstitialMaxCount;
            }
            else if (adType == EAdType.RewardVideo)
            {
                return PlatformConfigData.RewardMaxCount;
            }

            return 0;
        }
    }
    
    [Serializable]
    public class HuaweiLoginResponse
    {
        public int code;

        public HuaweiLoginResponseData data;
    }
    
    [Serializable]
    public class HuaweiLoginResponseData
    {
        public BasePlatformData.AdDataConfig addata;
        
        public HuaweiPlatformConfigData config;
        
        public HuaweiIapData iapData;
    }

    [Serializable]
    public class HuaweiIapData
    {
        public string publicKey;
        
        public HuaweiCommodityData[] productIds;
    }

    [Serializable]
    public class HuaweiCommodityData
    {
        public int priceType;

        public string commodityId;
    }
    
    [Serializable]
    public class HuaweiPlatformConfigData
    {
        public string bannerAutoShowTime;
        public string bannerGravity;
        public string interstitialStart;
        public string interstitialGap;
        public string interstitialMaxCount;
        public string interstitialGapRandomOffset;
        public string ChangeUIToShowInterstitialProbability;
        public string rewardMaxCount;
        public string rewardStart;
        public string rewardGap;
        public string rewardGapRandomOffset;
        public string minMultipleRewardVideoCount;
        public string maxMultipleRewardVideoCount;
        public string willShowInterstitialWhenRewardVideoShowEnd;
        public string autoShowRewardVideoIsMultiple;
        public string showShortCutTime;
        
        public int BannerAutoShowTime => ParseInt(bannerAutoShowTime);
        public int BannerGravity => ParseInt(bannerGravity);
        public int InterstitialStart => ParseInt(interstitialStart);
        public int InterstitialGap => ParseInt(interstitialGap);
        public int InterstitialMaxCount => ParseInt(interstitialMaxCount);
        public int InterstitialGapRandomOffset => ParseInt(interstitialGapRandomOffset);
        public int ChangeUIToShowInterstitialProbabilityValue => ParseInt(ChangeUIToShowInterstitialProbability);
        public int RewardMaxCount => ParseInt(rewardMaxCount);
        public int RewardStart => ParseInt(rewardStart);
        public int RewardGap => ParseInt(rewardGap);
        public int RewardGapRandomOffset => ParseInt(rewardGapRandomOffset);
        public int MinMultipleRewardVideoCount => ParseInt(minMultipleRewardVideoCount);
        public int MaxMultipleRewardVideoCount => ParseInt(maxMultipleRewardVideoCount);
        public bool WillShowInterstitialWhenRewardVideoShowEnd => ParseBool(willShowInterstitialWhenRewardVideoShowEnd);
        public bool AutoShowRewardVideoIsMultiple => ParseBool(autoShowRewardVideoIsMultiple);
        public int ShowShortCutTime => ParseInt(showShortCutTime);

        // ===== 辅助转换方法 =====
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
