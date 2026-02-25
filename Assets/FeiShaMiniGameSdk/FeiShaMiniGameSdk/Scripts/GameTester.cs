using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.FeiShaMiniGameSdk
{

    public struct CommodityInfo
    {
        public string name;
        
        public string description;

        public string commodityId;

        public int lastCount;
    }

    public struct VIPInfo
    {
        public string name;
        
        public string description;

        public string vipId;

        public bool hasOwned;
    }
    
    public class GameTester : MonoBehaviour
    {
        protected Button BannerButton;

        protected Button InterstitialButton;
        
        protected Button RewardVideoButton;

        protected Button MultipleRewardVideoButton;

        protected Button ChangeCommodity;

        protected Button AddCommodity;
        
        protected Button ReduceCommodity;

        protected Button ChangeVIP;

        protected Button GetVIP;
        
        protected TextMeshProUGUI LastCommodityCount;

        protected TextMeshProUGUI LastCommodityType;

        protected TextMeshProUGUI VIPCheck;

        protected TextMeshProUGUI VIPType;
        
        protected TextMeshProUGUI Des;

        // 商品配置 - 消耗型商品 (priceType = 0)
        private Dictionary<string, CommodityInfo> CommodityInfoDict = new Dictionary<string, CommodityInfo>()
        {
            { "消耗类型商品_001", new CommodityInfo()
            {
                name = "消耗商品_001",
                description = "60钻石",
                commodityId = "CommodityConsume_001",
                lastCount = 0
            }},
            { "消耗类型商品_002", new CommodityInfo()
            {
                name = "消耗商品_001B",
                description = "300钻石",
                commodityId = "CommodityConsume_002", 
                lastCount = 0
            }},
            { "消耗类型商品_003", new CommodityInfo()
            {
                name = "消耗商品_003",
                description = "680钻石",
                commodityId = "CommodityConsume_003", 
                lastCount = 0
            }},
            { "消耗类型商品_004", new CommodityInfo()
            {
                name = "消耗类型商品_004",
                description = "680钻石",
                commodityId = "CommodityConsume_005", 
                lastCount = 0
            }},
            { "消耗类型商品_005", new CommodityInfo()
            {
                name = "消耗类型商品_005",
                description = "680钻石",
                commodityId = "CommodityConsume_005", 
                lastCount = 0
            }},
            { "消耗类型商品_006", new CommodityInfo()
            {
                name = "消耗类型商品_006",
                description = "680钻石",
                commodityId = "CommodityConsume_006", 
                lastCount = 0
            }},
            { "消耗类型商品_007", new CommodityInfo()
            {
                name = "消耗类型商品_007",
                description = "680钻石",
                commodityId = "CommodityConsume_007", 
                lastCount = 0
            }},
            { "消耗类型商品_008", new CommodityInfo()
            {
                name = "消耗类型商品_008",
                description = "680钻石",
                commodityId = "CommodityConsume_008", 
                lastCount = 0
            }},
            { "消耗类型商品_009", new CommodityInfo()
            {
                name = "消耗类型商品_009",
                description = "680钻石",
                commodityId = "CommodityConsume_009", 
                lastCount = 0
            }},
            { "消耗类型商品_010", new CommodityInfo()
            {
                name = "消耗类型商品_010",
                description = "680钻石",
                commodityId = "CommodityConsume_010", 
                lastCount = 0
            }},
            { "消耗类型商品_011", new CommodityInfo()
            {
                name = "消耗类型商品_011",
                description = "680钻石",
                commodityId = "CommodityConsume_011", 
                lastCount = 0
            }},
        };

        // VIP配置 - 非消耗型商品 (priceType = 1)
        private Dictionary<string, VIPInfo> VipInfoDict = new Dictionary<string, VIPInfo>()
        {
            { "VIP_A", new VIPInfo()
            {
                name = "VIP_A",
                description = "月卡会员",
                vipId = "VIP_001",  
                hasOwned = false
            } },
            { "VIP_B", new VIPInfo()
            {
                name = "VIP_B",
                description = "季卡会员",
                vipId = "VIP_002", 
                hasOwned = false
            } },
            { "VIP_C", new VIPInfo()
            {
                name = "VIP_C",
                description = "永久会员",
                vipId = "VIP_003", 
                hasOwned = false
            } }
        };

        // 当前选中的商品和VIP索引
        private int _currentCommodityIndex = 0;
        private int _currentVIPIndex = 0;
        private List<string> _commodityKeys;
        private List<string> _vipKeys;

        // 是否正在购买中（防止重复点击）
        private bool _isPurchasing = false;
        
        void Start()
        {
            // 初始化Key列表
            _commodityKeys = CommodityInfoDict.Keys.ToList();
            _vipKeys = VipInfoDict.Keys.ToList();
            
            GetRelyComponent();
            RegisterEvent();
            
            // 初始化UI显示
            UpdateCommodityUI();
            UpdateVIPUI();
            
            // 恢复购买（查询已拥有的非消耗型商品）
            RestoreVIPPurchases();
        }

        private void GetRelyComponent()
        {
            Transform curRoot = transform.Find("Root");
            BannerButton = curRoot.Find("BannerButton").GetComponent<Button>();
            InterstitialButton = curRoot.Find("InterstitialButton").GetComponent<Button>();
            RewardVideoButton = curRoot.Find("RewardVideoButton").GetComponent<Button>();
            MultipleRewardVideoButton = curRoot.Find("MultipleRewardVideoButton").GetComponent<Button>();
            ChangeCommodity =  curRoot.Find("ChangeCommodity").GetComponent<Button>();
            AddCommodity = curRoot.Find("AddCommodity").GetComponent<Button>();
            ReduceCommodity = curRoot.Find("ReduceCommodity").GetComponent<Button>();
            ChangeVIP =  curRoot.Find("ChangeVIP").GetComponent<Button>();
            GetVIP = curRoot.Find("GetVIP").GetComponent<Button>();
            
            Transform downerRoot = transform.Find("DownerRoot");

            LastCommodityCount = downerRoot.Find("LastCommodityCount/Count").GetComponent<TextMeshProUGUI>();
            LastCommodityType = downerRoot.Find("LastCommodityCount/Type").GetComponent<TextMeshProUGUI>();
            VIPCheck = downerRoot.Find("VIPCheck/Count").GetComponent<TextMeshProUGUI>();
            VIPType = downerRoot.Find("VIPCheck/Type").GetComponent<TextMeshProUGUI>();
            Des = downerRoot.Find("Des").GetComponent<TextMeshProUGUI>();
        }

        private void RegisterEvent()
        {
            BannerButton.onClick.AddListener(ClickBanner);
            InterstitialButton.onClick.AddListener(ClickInterstitial);
            RewardVideoButton.onClick.AddListener(ClickRewardVideo);
            MultipleRewardVideoButton.onClick.AddListener(ClickMultipleRewardVideo);
            
            ChangeCommodity.onClick.AddListener(TryChangeCommodity);
            AddCommodity.onClick.AddListener(TryAddCommodity);
            ReduceCommodity.onClick.AddListener(TryReduceCommodity);
            ChangeVIP.onClick.AddListener(TryChangeVIP);
            GetVIP.onClick.AddListener(TryGetVIP);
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
                    ShowMessage("获取到了激励视频奖励");
                }
                else
                {
                    LogUtility.Log("获取激励视频奖励失败");
                    ShowMessage("获取激励视频奖励失败");
                }
            });
        }

        /// <summary>
        /// 激励多播
        /// 只有多个全部播放完毕后,才会获取奖励
        /// </summary>
        private void ClickMultipleRewardVideo()
        {
            #if WxSdk
            MiniGameSdkManager.ShowNativeInterstitial();
            #else
            MiniGameSdkManager.ShowMultipleRewardVideoAd((canGetReward) =>
            {
                if (canGetReward)
                {
                    LogUtility.Log("获取到了激励视频奖励");
                    ShowMessage("获取到了多播激励视频奖励");
                }
                else
                {
                    LogUtility.Log("获取激励视频奖励失败");
                    ShowMessage("获取多播激励视频奖励失败");
                }
            },2);
            #endif
        }

        #region 消耗型商品测试

        /// <summary>
        /// 切换当前选中的商品类型
        /// </summary>
        private void TryChangeCommodity()
        {
            _currentCommodityIndex = (_currentCommodityIndex + 1) % _commodityKeys.Count;
            UpdateCommodityUI();
            
            string currentKey = _commodityKeys[_currentCommodityIndex];
            CommodityInfo info = CommodityInfoDict[currentKey];
            ShowMessage($"切换到: {info.name} ({info.description})");
        }

        /// <summary>
        /// 购买消耗型商品（添加商品）
        /// </summary>
        private void TryAddCommodity()
        {
            if (_isPurchasing)
            {
                ShowMessage("正在购买中，请稍候...");
                return;
            }

            string currentKey = _commodityKeys[_currentCommodityIndex];
            CommodityInfo info = CommodityInfoDict[currentKey];

            if (string.IsNullOrEmpty(info.commodityId))
            {
                ShowMessage("商品ID未配置!");
                return;
            }

            _isPurchasing = true;
            ShowMessage($"正在购买: {info.name}...");

            // 调用IAP购买接口
            MiniGameSdkManager.PurchasingIap(info.commodityId, (success) =>
            {
                _isPurchasing = false;

                if (success)
                {
                    // 购买成功，增加本地计数（实际应从服务器同步）
                    info.lastCount++;
                    CommodityInfoDict[currentKey] = info;
                    UpdateCommodityUI();
                    ShowMessage($"购买成功! {info.name} 数量: {info.lastCount}");
                    LogUtility.Log($"[IAP Test] 购买消耗型商品成功: {info.commodityId}");
                }
                else
                {
                    ShowMessage($"购买失败: {info.name}");
                    LogUtility.LogError($"[IAP Test] 购买消耗型商品失败: {info.commodityId}");
                }
            });
        }

        /// <summary>
        /// 使用/消耗商品（本地模拟减少）
        /// </summary>
        private void TryReduceCommodity()
        {
            string currentKey = _commodityKeys[_currentCommodityIndex];
      
            CommodityInfo info = CommodityInfoDict[currentKey];
            LogUtility.Log("当前的商品info:"+info.commodityId+"--"+info.name);
        }

        /// <summary>
        /// 更新消耗型商品UI
        /// </summary>
        private void UpdateCommodityUI()
        {
            if (_commodityKeys == null || _commodityKeys.Count == 0) return;

            string currentKey = _commodityKeys[_currentCommodityIndex];
            CommodityInfo info = CommodityInfoDict[currentKey];

            LastCommodityType.text = info.name;
            LastCommodityCount.text = info.lastCount.ToString();
        }

        #endregion

        #region 非消耗型商品测试 (VIP)

        /// <summary>
        /// 切换当前选中的VIP类型
        /// </summary>
        private void TryChangeVIP()
        {
            _currentVIPIndex = (_currentVIPIndex + 1) % _vipKeys.Count;
            UpdateVIPUI();

            string currentKey = _vipKeys[_currentVIPIndex];
            VIPInfo info = VipInfoDict[currentKey];
            string ownedStatus = info.hasOwned ? "已拥有" : "未拥有";
            ShowMessage($"切换到: {info.name} ({info.description}) - {ownedStatus}");
        }

        /// <summary>
        /// 购买VIP（非消耗型商品）
        /// </summary>
        private void TryGetVIP()
        {
            if (_isPurchasing)
            {
                ShowMessage("正在购买中，请稍候...");
                return;
            }

            string currentKey = _vipKeys[_currentVIPIndex];
            VIPInfo info = VipInfoDict[currentKey];

            if (string.IsNullOrEmpty(info.vipId))
            {
                ShowMessage("VIP ID未配置!");
                return;
            }

            // 检查是否已拥有
            if (info.hasOwned)
            {
                ShowMessage($"已拥有 {info.name}，无需重复购买!");
                return;
            }

            _isPurchasing = true;
            ShowMessage($"正在购买: {info.name}...");

            // 调用IAP购买接口
            MiniGameSdkManager.PurchasingIap(info.vipId, (success) =>
            {
                _isPurchasing = false;

                if (success)
                {
                    // 购买成功，标记为已拥有
                    info.hasOwned = true;
                    VipInfoDict[currentKey] = info;
                    UpdateVIPUI();
                    ShowMessage($"购买成功! 已获得 {info.name}");
                    LogUtility.Log($"[IAP Test] 购买非消耗型商品成功: {info.vipId}");
                }
                else
                {
                    ShowMessage($"购买失败: {info.name}");
                    LogUtility.LogError($"[IAP Test] 购买非消耗型商品失败: {info.vipId}");
                }
            });
        }

        /// <summary>
        /// 恢复VIP购买状态（查询已拥有的非消耗型商品）
        /// </summary>
        private void RestoreVIPPurchases()
        {

        }

        /// <summary>
        /// 更新VIP UI
        /// </summary>
        private void UpdateVIPUI()
        {
            if (_vipKeys == null || _vipKeys.Count == 0) return;

            string currentKey = _vipKeys[_currentVIPIndex];
            VIPInfo info = VipInfoDict[currentKey];

            VIPType.text = info.name;
            VIPCheck.text = info.hasOwned ? "✓ 已拥有" : "✗ 未拥有";
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 显示消息到Des文本
        /// </summary>
        private void ShowMessage(string message)
        {
            if (Des != null)
            {
                Des.text = message;
            }
            LogUtility.Log($"[GameTester] {message}");
        }

        #endregion
    }
}