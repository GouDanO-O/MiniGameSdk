using JetBrains.Annotations;

namespace Core.FeiShaMiniGameSdk.Interface
{

    public interface IPlatformAd
    {
        void ShowAd(string adId);

        void LoadAd();

        void RegisterAdEvent();

        void ReportAdStatus(EAdCallBackType callBackType);
        
        void ReportAdStatus(EAdCallBackType callBackType,string callBackMsg);
    }
}