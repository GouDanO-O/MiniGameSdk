#if HuaweiSdk
using System;
using HWWASM;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    /// <summary>
    /// 华为多播激励视频广告
    /// 连续播放多个激励视频，全部看完才给奖励
    /// </summary>
    public class HuaweiMultipleRewardVideoAd : BasePlatformAd
    {
        private RewardedVideoAd _rewardedVideoAd;

        private Action<bool> _onComplete;
        private Action<int, int> _onProgress;
        
        private int _completedCount = 0;

        private int _totalCount = 0;
        
        private bool _hasCallbacked = false;

        private bool _isLoaded = false;
        private bool _isPlaying = false;
        
        private HuaweiPlatformSdk _huaweiPlatformSdk;
        
        protected override string adType
        {
            get
            {
                return EAdType.RewardVideo.ToString();
            }
        }
        
        public HuaweiMultipleRewardVideoAd(HuaweiPlatformSdk huaweiPlatformSdk)
        {
            _huaweiPlatformSdk = huaweiPlatformSdk;         
        }

        /// <summary>
        /// 展示多播激励视频广告
        /// </summary>
        public void ShowAd(Action<bool> onComplete,string adId, int totalCount, Action<int, int> onProgress = null)
        {
            this.adId = adId;
            _totalCount = Mathf.Max(1, totalCount);
            _completedCount = 0;
            _hasCallbacked = false;
            _isLoaded = false;
            _isPlaying = false;
            _onComplete = onComplete;
            _onProgress = onProgress;
            
            LogUtility.Log($"[MultipleRewardVideo] 开始播放多播激励视频，共 {_totalCount} 个");
            CreateAd();
        }

        /// <summary>
        /// 创建激励视频广告
        /// </summary>
        private void CreateAd()
        {
            CreateRewardedVideoAdOption option = new CreateRewardedVideoAdOption
            {
                adUnitId = adId,
                success = res => { },
                fail = res =>
                {
                    ReportAdStatus(EAdCallBackType.AdShowError, $"CreateRewardedVideoAd fail: code={res.code}, data={res.data}");
                    InvokeComplete(false);
                },
                complete = () => { }
            };
            
            _rewardedVideoAd = QG.CreateRewardedVideoAd(option);
            RegisterAdEvent();
            LoadAd();
        }



        /// <summary>
        /// 加载广告
        /// </summary>
        public override void LoadAd()
        {
            if (_rewardedVideoAd == null)
            {
                LogUtility.LogError("[MultipleRewardVideo] 广告对象为空");
                InvokeComplete(false);
                return;
            }
            
            LogUtility.Log($"[MultipleRewardVideo] 加载广告 ({_completedCount + 1}/{_totalCount})");
            _isLoaded = false;
            _rewardedVideoAd.Load();
        }

        /// <summary>
        /// 展示广告
        /// </summary>
        private void ShowAdInternal()
        {
            if (_rewardedVideoAd == null || !_isLoaded)
            {
                LogUtility.LogError("[MultipleRewardVideo] 广告未加载完成");
                return;
            }
            
            LogUtility.Log($"[MultipleRewardVideo] 展示广告 ({_completedCount + 1}/{_totalCount})");
            _isPlaying = true;
            _rewardedVideoAd.Show();
        }

        /// <summary>
        /// 注册广告事件
        /// </summary>
        public override void RegisterAdEvent()
        {
            if (_rewardedVideoAd == null) 
                return;
            
            _rewardedVideoAd.OnLoad(() =>
            {
                LogUtility.Log("[MultipleRewardVideo] 广告加载成功");
                _isLoaded = true;
                ShowAdInternal();
            });
            
            _rewardedVideoAd.OnError((e) =>
            {
                LogUtility.LogError($"[MultipleRewardVideo] 广告加载失败: errCode={e.errCode}, errMsg={e.errMsg}");
                ReportAdStatus(EAdCallBackType.AdShowError, $"errCode={e.errCode}, errMsg={e.errMsg}");
                
                _isPlaying = false;
                InvokeComplete(false);
            });
            
            _rewardedVideoAd.OnClose((res) =>
            {
                _isPlaying = false;
                
                if (res.isEnded)
                {
                    _completedCount++;
                    LogUtility.Log($"[MultipleRewardVideo] 广告观看完成 ({_completedCount}/{_totalCount})");
                    
                    ReportAdStatus(EAdCallBackType.SendRewarded);
                    _onProgress?.Invoke(_completedCount, _totalCount);
                    if (_completedCount >= _totalCount)
                    {
                        LogUtility.Log("[MultipleRewardVideo] 全部广告观看完成，发放奖励");
                        InvokeComplete(true);
                    }
                    else
                    {
                        LoadAd();
                    }
                }
                else
                {
                    LogUtility.Log($"[MultipleRewardVideo] 用户中途关闭广告 ({_completedCount}/{_totalCount})");
                    ReportAdStatus(EAdCallBackType.CloseAd);
                    InvokeComplete(false);
                }
            });
        }
        
        private void InvokeComplete(bool success)
        {
            if (_hasCallbacked) return;
            _hasCallbacked = true;
            
            LogUtility.Log($"[MultipleRewardVideo] 多播激励结束，结果: {(success ? "成功" : "失败")}，完成: {_completedCount}/{_totalCount}");
            
            _onComplete?.Invoke(success);
            DisposeAd();
        }

        public override void DisposeAd()
        {
            _rewardedVideoAd.OffLoad();
            _rewardedVideoAd.OffError();
            _rewardedVideoAd.OffClose();
            _rewardedVideoAd = null;
            _onComplete = null;
            _onProgress = null;
        }
    }
}
#endif