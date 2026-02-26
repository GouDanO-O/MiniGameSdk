using System;
using System.Collections.Generic;
using Core.FeiShaMiniGameSdk.Interface;
using Core.FeiShaMiniGameSdk.Net;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk
{
    public abstract class BasePlatformData : IPlatformData
    {
        [Serializable]
        public class AdDataConfig
        {
            public string splash;
            public string banner;
            public string interstitial;
            public string reward;
            public string native;
            public string nativeInterstitial;
            public string boxBanner;
            public string boxPortal;
            public string boxDrawer;
        }

        public abstract bool WillShowPrivacyThenInit { get; }
        public Dictionary<EAdType, string> NetAdIds { get; set; }

        public abstract Dictionary<EAdType, string> DefaultAdIds { get; set; }

        public abstract void AnalysisAdData(string netJson);

        public abstract void AnalysisPlatformData(string netJson);

        public string GetAdId(EAdType adType)
        {
            if (NetAdIds.ContainsKey(adType))
            {
                return NetAdIds[adType];
            }
            else if (DefaultAdIds.ContainsKey(adType))
            {
                return DefaultAdIds[adType];
            }

            return "";
        }
    }
}