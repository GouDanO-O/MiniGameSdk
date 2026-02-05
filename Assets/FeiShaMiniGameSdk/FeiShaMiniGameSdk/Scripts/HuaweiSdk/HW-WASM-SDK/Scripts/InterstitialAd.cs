#if HuaweiSdk
using System;

namespace HWWASM
{
    public class InterstitialAd
    {
        public string taskId;
        
        /// <summary>
        /// 监听插屏广告加载事件。
        /// </summary>
        public Action OnLoadCallback = null;
        
        /// <summary>
        /// 监听插屏广告错误事件。
        /// </summary>
        public Action<InterstitialAdFailCallbackResult> OnErrorCallback = null;
        
        /// <summary>
        /// 监听插屏广告关闭事件。
        /// </summary>
        public Action OnCloseCallback = null;
        
        /// <summary>
        /// 监听插屏广告点击事件。
        /// </summary>
        public Action OnClickCallback = null;

        public bool NoCallback()
        {
            return OnLoadCallback == null && OnErrorCallback == null && OnCloseCallback == null &&
                   OnClickCallback == null;
        }

        /// <summary>
        /// 加载插屏视频广告。
        /// </summary>
        public void Load()
        {
            QGSDKManagerHandler.Instance.InterstitialAdLoad(taskId);
        }

        /// <summary>
        /// 显示插屏视频广告。
        /// </summary>
        public void Show()
        {
            QGSDKManagerHandler.Instance.InterstitialAdShow(taskId);
        }

        /// <summary>
        /// 监听插屏广告加载事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnLoad(Action callback)
        {
            this.OnLoadCallback = callback;
            QGSDKManagerHandler.Instance.InterstitialAdOnLoadCallback(this);
        }

        /// <summary>
        /// 移除插屏广告加载事件。
        /// </summary>
        public void OffLoad()
        {
            this.OnLoadCallback = null;
            QGSDKManagerHandler.Instance.InterstitialAdOffLoadCallback(this);
        }

        /// <summary>
        /// 监听插屏广告错误事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnError(Action<InterstitialAdFailCallbackResult> callback)
        {
            this.OnErrorCallback = callback;
            QGSDKManagerHandler.Instance.InterstitialAdOnErrorCallback(this);
        }

        /// <summary>
        /// 移除插屏广告错误监听。
        /// </summary>
        public void OffError()
        {
            this.OnErrorCallback = null;
            QGSDKManagerHandler.Instance.InterstitialAdOffErrorCallback(this);
        }

        /// <summary>
        /// 监听插屏广告关闭事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnClose(Action callback)
        {
            this.OnCloseCallback = callback;
            QGSDKManagerHandler.Instance.InterstitialAdOnCloseCallback(this);
        }

        /// <summary>
        /// 移除插屏广告关闭事件。
        /// </summary>
        public void OffClose()
        {
            this.OnCloseCallback = null;
            QGSDKManagerHandler.Instance.InterstitialAdOffCloseCallback(this);
        }

        /// <summary>
        /// 监听插屏广告点击事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnClick(Action callback)
        {
            this.OnClickCallback = callback;
            QGSDKManagerHandler.Instance.InterstitialAdOnClickCallback(this);
        }

        /// <summary>
        /// 移除插屏广告点击监听。
        /// </summary>
        public void OffClick()
        {
            this.OnClickCallback = null;
            QGSDKManagerHandler.Instance.InterstitialAdOffClickCallback(this);
        }

        /// <summary>
        /// 销毁插屏广告。
        /// </summary>
        public void Destroy()
        {
            QGSDKManagerHandler.Instance.InterstitialAdDestroy(this);
        }
    }
}
#endif