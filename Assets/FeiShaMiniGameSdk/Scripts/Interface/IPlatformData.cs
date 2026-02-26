using System.Collections.Generic;
using Core.FeiShaMiniGameSdk.Net;

namespace Core.FeiShaMiniGameSdk.Interface
{

    public interface IPlatformData
    {
        bool WillShowPrivacyThenInit { get; }
        
        Dictionary<EAdType,string> NetAdIds { get; set; }
        
        Dictionary<EAdType,string> DefaultAdIds { get; set; }

        void AnalysisAdData(string netJson);
        
        void AnalysisPlatformData(string netJson);

        string GetAdId(EAdType adType);
    }
    
}