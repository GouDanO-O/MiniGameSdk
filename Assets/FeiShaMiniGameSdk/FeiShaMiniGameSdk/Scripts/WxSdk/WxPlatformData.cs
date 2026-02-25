#if WxSdk
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxPlatformData : BasePlatformData
    {
        public WxPlatformConfigData PlatformConfigData { get; set; }

        public override bool WillShowPrivacyThenInit
        {
            get { return false; }
        }

        public override Dictionary<EAdType, string> DefaultAdIds { get; set; } = new Dictionary<EAdType, string>()
        {
            { EAdType.Banner, "testw6vs28auh3" },
            { EAdType.NativeInterstitial, "testw6vs28auh3" },
            { EAdType.Interstitial, "testb4znbuh3n2" },
            { EAdType.RewardVideo, "testx9dtjwj8hp" }
        };

        public override void AnalysisAdData(string netJson)
        {
            this.NetAdIds = new Dictionary<EAdType, string>();

            WxLoginResponse loginResponse = JsonUtility.FromJson<WxLoginResponse>(netJson);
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
            PlatformConfigData = new WxPlatformConfigData();
            WxLoginResponse loginResponse = JsonUtility.FromJson<WxLoginResponse>(netJson);
            PlatformConfigData = loginResponse?.data?.config;
            
            
        }

        public int GetAdMaxAutoShowCount(EAdType adType)
        {
            if (adType == EAdType.Interstitial)
            {
                return PlatformConfigData.InterstitialMaxCount;
            }
            else if (adType == EAdType.NativeInterstitial)
            {
                return PlatformConfigData.NativeInterstitialMaxCount;
            }
            else if (adType == EAdType.RewardVideo)
            {
                return PlatformConfigData.RewardMaxCount;
            }

            return 0;
        }
    }

    [Serializable]
    public class WxLoginResponse
    {
        public int code;

        public WxLoginResponseData data;
    }

    [Serializable]
    public class WxLoginResponseData
    {
        public BasePlatformData.AdDataConfig addata;

        public WxPlatformConfigData config;

        public string oaid;

        public WxIapData iapData;
    }

    [Serializable]
    public class WxIapData
    {
        public string publicKey;

        public WxCommodityData[] productIds;
    }

    [Serializable]
    public class WxCommodityData
    {
        public int priceType;

        public string commodityId;
    }

    [Serializable]
    public class WxPlatformConfigData
    {
        public string interstitialMaxCount;
        public string nativeInterstitialMaxCount;
        public string rewardMaxCount;
        public string nativeInterstitialTopPosition;
        public string nativeInterstitialWidth;

        public int InterstitialMaxCount => ParseInt(interstitialMaxCount);
        public int NativeInterstitialMaxCount => ParseInt(nativeInterstitialMaxCount);
        public int RewardMaxCount => ParseInt(rewardMaxCount);
        public  int NativeInterstitialTopPosition => ParseInt(nativeInterstitialTopPosition);
        public int  NativeInterstitialWidth => ParseInt(nativeInterstitialWidth);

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


