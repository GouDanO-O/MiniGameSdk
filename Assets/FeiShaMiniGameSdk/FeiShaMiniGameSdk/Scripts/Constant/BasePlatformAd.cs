using Core.FeiShaMiniGameSdk.Interface;
using Core.FeiShaMiniGameSdk.Net;
using Core.FeiShaMiniGameSdk.WxSdk;

namespace Core.FeiShaMiniGameSdk
{
    public abstract class BasePlatformAd : IPlatformAd
    {
        protected string adId;

        protected abstract string adType { get; }
        
        
        public virtual void ShowAd(string adId)
        {
            this.adId = adId;
            LoadAd();
            RegisterAdEvent();
        }
        
        public virtual void LoadAd()
        {
            
        }

        public virtual void RegisterAdEvent()
        {
            
        }

        public virtual void ReportAdStatus(EAdCallBackType callBackType)
        {
            if (callBackType == EAdCallBackType.ImpressionAd)
            {
                AddAdShowCount();
            }
            NetManager.Instance.ReportAdData(adId,adType, callBackType,"");
        }
        
        public virtual void ReportAdStatus(EAdCallBackType callBackType,string msg)
        {
            if (callBackType == EAdCallBackType.ImpressionAd)
            {
                AddAdShowCount();
            }
            NetManager.Instance.ReportAdData(adId,adType, callBackType,msg);
        }
        
        public virtual void DisposeAd()
        {
            
        }

        public void AddAdShowCount()
        {
            MiniGameSdkManager.AddAdShowCount(adType);
        }
    }
}