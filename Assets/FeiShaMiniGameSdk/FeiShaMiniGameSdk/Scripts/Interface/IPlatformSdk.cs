using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;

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

        void AddAdShowCount(EAdType adType);
        
        /// <summary>
        /// 退出游戏
        /// </summary>
        void ExitGame();

        /// <summary>
        /// 添加桌面
        /// </summary>
        void AddToShortCut([CanBeNull] Action<bool> callback);

        /// <summary>
        /// 能否获取添加桌面奖励
        /// </summary>
        /// <param name="callback"></param>
        /// <returns></returns>
        void CanGetShortCutReward(Action<bool> callback);

        /// <summary>
        /// 分享
        /// </summary>
        void ShareThisGame();

        /// <summary>
        /// 添加到侧边栏
        /// </summary>
        /// <param name="callback"></param>
        void AddToSideBar(Action<bool> callback);

        /// <summary>
        /// IAP内购
        /// </summary>
        void PurchasingIap(string productId, Action<bool> callback);

        /// <summary>
        /// 获取所有补单成功的订单号列表
        /// </summary>
        /// <returns></returns>
        List<string> GetReconsumeErrorOrders();

        void RestorePurchases(Action<List<string>> callback);
        
        void ConsumePurchases(string productId, Action<bool> callback);
        
        void ShowBanner(bool isAutoShow);
        
        void ShowInterstitial(bool isAutoShow);
        
        void ShowRewardVideo(Action<bool> callBack,bool isAutoShow);
        
        void ShowNativeInterstitial(bool isAutoShow);
        
        void ShowMultipleRewardVideo(Action<bool> callBack,int showCount, bool isAutoShow);

        void GameOverShowAd();
    }
}