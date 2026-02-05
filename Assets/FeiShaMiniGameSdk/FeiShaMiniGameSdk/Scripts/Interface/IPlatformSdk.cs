using System;
using System.Threading;
using System.Threading.Tasks;

namespace Core.FeiShaMiniGameSdk.Interface
{
    /// <summary>
    /// 平台SDK基础接口
    /// </summary>
    public interface IPlatformSdk
    {
        /// <summary>
        /// 初始化平台SDK
        /// </summary>
        /// <returns>初始化结果</returns>
        void InitSdk();
        
        /// <summary>
        /// 登录
        /// </summary>
        /// <returns>登录结果</returns>
        void Login();

        /// <summary>
        /// 链接服务器
        /// </summary>
        void ConnectToServer();

        /// <summary>
        /// 初始化和登录完成
        /// </summary>
        void CompleteInitOver(string netJson);
        
        /// <summary>
        /// 是否展示隐私协议后再初始化
        /// </summary>
        /// <returns></returns>
        bool WillShowPrivacyThenInit();

        /// <summary>
        /// 退出游戏
        /// </summary>
        void ExitGame();

        /// <summary>
        /// 添加桌面
        /// </summary>
        void AddToShortCut();

        /// <summary>
        /// 分享
        /// </summary>
        void ShareThisGame();

        void ShowBanner(bool isAutoShow);
        
        void ShowInterstitial(bool isAutoShow);
        
        void ShowRewardVideo(Action<bool> callBack,bool isAutoShow);
        
        void ShowMultipleRewardVideo(Action<bool> callBack,int showCount, bool isAutoShow);
    }
}