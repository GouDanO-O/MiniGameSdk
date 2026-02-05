#if WxSdk
using System.Collections.Generic;

namespace Core.FeiShaMiniGameSdk.WxSdk
{
    public class WxPlatformData : BasePlatformData
    {
        public override bool WillShowPrivacyThenInit { get; }
        public override Dictionary<EAdType, string> DefaultAdIds { get; set; }
        
        public override void AnalysisAdData(string netJson)
        {
            throw new System.NotImplementedException();
        }

        public override void AnalysisPlatformData(string netJson)
        {
            throw new System.NotImplementedException();
        }
    }
}
#endif

