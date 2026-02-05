using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.FeiShaMiniGameSdk
{

    public class GameTester : MonoBehaviour
    {
        protected Button BannerButton;

        protected Button InterstitialButton;
        
        protected Button RewardVideoButton;

        protected Button MultipleRewardVideoButton;
        
        // Start is called before the first frame update
        void Start()
        {
            GetRelyComponent();
            RegisterEvent();
        }

        private void GetRelyComponent()
        {
            Transform curRoot = transform.Find("Root");
            BannerButton = curRoot.Find("BannerButton").GetComponent<Button>();
            InterstitialButton = curRoot.Find("InterstitialButton").GetComponent<Button>();
            RewardVideoButton = curRoot.Find("RewardVideoButton").GetComponent<Button>();
            MultipleRewardVideoButton = curRoot.Find("MultipleRewardVideoButton").GetComponent<Button>();
        }

        private void RegisterEvent()
        {
            BannerButton.onClick.AddListener(ClickBanner);
            InterstitialButton.onClick.AddListener(ClickInterstitial);
            RewardVideoButton.onClick.AddListener(ClickRewardVideo);
            MultipleRewardVideoButton.onClick.AddListener(ClickMultipleRewardVideo);
        }

        private void ClickBanner()
        {
            MiniGameSdkManager.ShowBannerAd();
        }

        private void ClickInterstitial()
        {
            MiniGameSdkManager.ShowInterstitialAd();
        }

        private void ClickRewardVideo()
        {
            MiniGameSdkManager.ShowRewardedAd((canGetReward) =>
            {
                if (canGetReward)
                {
                    LogUtility.Log("获取到了激励视频奖励");
                }
                else
                {
                    LogUtility.Log("获取激励视频奖励失败");
                }
            });
        }

        /// <summary>
        /// 激励多播
        /// 只有多个全部播放完毕后,才会获取奖励
        /// </summary>
        private void ClickMultipleRewardVideo()
        {
            MiniGameSdkManager.ShowMultipleRewardVideoAd((canGetReward) =>
            {
                if (canGetReward)
                {
                    LogUtility.Log("获取到了激励视频奖励");
                }
                else
                {
                    LogUtility.Log("获取激励视频奖励失败");
                }
            },2);
        }
    }
}

