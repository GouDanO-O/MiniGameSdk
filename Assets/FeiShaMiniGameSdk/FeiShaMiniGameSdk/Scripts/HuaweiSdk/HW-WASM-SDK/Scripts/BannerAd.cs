#if HuaweiSdk
using System;
using UnityEngine.Scripting;

namespace HWWASM
{
    [Preserve]
    [Serializable]
    public class BannerAd
    {
        public string taskId;
        
        /// <summary>
        /// style 参数
        /// </summary>
        public BannerStyle style => QGSDKManagerHandler.Instance.GetBannerAdStyle(taskId);

        /// <summary>
        /// 监听 banner 广告加载事件。
        /// </summary>
        public Action OnLoadCallback = null;
        
        /// <summary>
        /// 监听 banner 广告错误事件。
        /// </summary>
        public Action<BannerAdFailCallbackResult> OnErrorCallbak = null;
        
        /// <summary>
        /// 监听 banner 广告关闭事件。
        /// </summary>
        public Action OnCloseCallback = null;
        
        /// <summary>
        /// 监听 banner 广告尺寸变化事件（华为暂未实现功能）。
        /// </summary>
        public Action OnResizeCallback = null;

        public bool NoCallback()
        {
            return OnLoadCallback == null && OnErrorCallbak == null && OnCloseCallback == null &&
                   OnResizeCallback == null;
        }

        /// <summary>
        /// 加载展示banner广告，出错的时候回调 onError，分为加载和展示两个阶段，加载成功回调onLoad。
        /// </summary>
        public void Show()
        {
            QGSDKManagerHandler.Instance.BannerAdShow(taskId);
        }

        /// <summary>
        /// 隐藏 banner 广告。
        /// </summary>
        public void Hide()
        {
            QGSDKManagerHandler.Instance.BannerAdHide(taskId);
        }
        
        /// <summary>
        /// 销毁 banner 广告。
        /// </summary>
        public void Destroy()
        {
            QGSDKManagerHandler.Instance.BannerAdDestroy(this);
        }

        /// <summary>
        /// 监听 banner 广告错误事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnError(Action<BannerAdFailCallbackResult> callback)
        {
            this.OnErrorCallbak = callback;
            QGSDKManagerHandler.Instance.BannerAdOnErrorCallback(this);
        }

        /// <summary>
        /// 移除 banner 广告错误监听。
        /// </summary>
        public void OffError()
        {
            this.OnErrorCallbak = null;
            QGSDKManagerHandler.Instance.BannerAdOffErrorCallback(this);
        }

        /// <summary>
        /// 监听 banner 广告加载事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnLoad(Action callback)
        {
            if (callback == null)
            {
                return;
            }
            this.OnLoadCallback = callback;
            QGSDKManagerHandler.Instance.BannerAdOnLoadCallback(this);
        }

        /// <summary>
        /// 移除 banner 广告加载事件
        /// </summary>
        public void OffLoad()
        {
            this.OnLoadCallback = null;
            QGSDKManagerHandler.Instance.BannerAdOffLoadCallback(this);
        }

        /// <summary>
        /// 监听 banner 广告关闭事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnClose(Action callback)
        {
            this.OnCloseCallback = callback;
            QGSDKManagerHandler.Instance.BannerAdOnCloseCallback(this);
        }

        /// <summary>
        /// 移除 banner 广告关闭事件。
        /// </summary>
        public void OffClose()
        {
            this.OnCloseCallback = null;
            QGSDKManagerHandler.Instance.BannerAdOffCloseCallback(this);
        }

        /// <summary>
        /// 监听 banner 广告尺寸变化事件（华为暂未实现功能）。
        /// </summary>
        /// <param name="callback"></param>
        public void OnResize(Action callback)
        {
        }

        /// <summary>
        /// 移除 banner 广告尺寸变化事件 （华为暂未实现功能）。
        /// </summary>
        public void OffResize()
        {
        }
    }
}
#endif
