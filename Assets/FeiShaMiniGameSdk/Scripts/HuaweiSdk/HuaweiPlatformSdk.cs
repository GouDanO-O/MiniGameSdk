using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.FeiShaMiniGameSdk.Net;
using HWWASM; 
using JetBrains.Annotations;
using UnityEngine;

namespace Core.FeiShaMiniGameSdk.HuaweiSdk
{
    /// <summary>
    /// 华为快游戏SDK实现
    /// </summary>
    public class HuaweiPlatformSdk : BasePlatformSdk
    {
        private HuaweiPlatformData _huaweiPlatformData;

        private HuaweiBannerAd _huaweiBannerAd;

        private HuaweiInterstitialAd _huaweiInterstitialAd;

        private HuaweiRewardVideoAd _huaweiRewardVideoAd;

        private HuaweiMultipleRewardVideoAd _huaweiMultipleRewardVideoAd;

        private Dictionary<EAdType, int> _curAdShowCountDict = new Dictionary<EAdType, int>();

        private int _curLoginParameterCount = 0;

        public HuaweiPlatformSdk()
        {
            _huaweiPlatformData = new HuaweiPlatformData();
        }

        #region 初始化

        protected override void InitSdkInternal()
        {
            if (WillShowPrivacyThenInit())
            {
                GlobalEvents.Emit(SdkEventNames.ShowPrivacy);
            }
            else
            {
                GlobalEvents.Emit(SdkEventNames.SdkInitOverTryLogin);
            }
        }

        protected override void SdkLoginInternal()
        {
            _curLoginParameterCount = 0;
            var loginOption = new GameLoginOption
            {
                forceLogin = 1,
                appid = _config.AppId,

                success = res =>
                {
                    LogUtility.Log($"[HuaweiSDK] 登录成功: playerId={res.playerId}, displayName={res.displayName}, " +
                                   $"playerLevel={res.playerLevel}, isAuth={res.isAuth}");

                    _config.PlayerId = res.playerId;
                    GetLaunchOptions();
                },

                fail = res =>
                {
                    LogUtility.LogWarning($"[HuaweiSDK] 登录失败: code={res.code}, data={res.data}");
                    //根据状态码处理游戏的逻辑
                    //状态码为7004或者2012,表示玩家取消登录
                    //此时,建议返回游戏界面,可以让玩家重新进行登录操作
                    if (res.code == 7004 || res.code == 2012)
                    {
                        LogUtility.LogError("玩家取消登录,返回游戏界面让玩家重新登录");
                        GlobalEvents.Emit(SdkEventNames.SdkInitOverButLoginFailed);
                    }

                    //状态码为7021表示玩家取消实名认证
                    //在中国大陆的情况下,此时需要禁止玩家进入游戏
                    if (res.code == 7021)
                    {
                        GlobalEvents.Emit(SdkEventNames.TryExitGame);
                    }
                }
            };

            try
            {
                QG.GameLogin(loginOption);
            }
            catch (Exception e)
            {
                LogUtility.LogError($"[HuaweiSDK] 调用GameLogin异常: {e}");
            }
        }

        public override void ConnectToServer()
        {
            NetManager.Instance.ConnectWithBackLogin(
                DictToJson(SerializeConnectWithBackData()),
                (response) =>
                {
                    LogUtility.Log("登录成功: " + response);
                    GlobalEvents.Emit(SdkEventNames.SdkCompleteInitOver, response);
                },
                (error) => { LogUtility.LogError("登录失败: " + error); }
            );
        }

        protected void GetLaunchOptions()
        {
            _huaweiPlatformData.LaunchOptionsSyncResult = QG.GetLaunchOptionsSync();
            LogUtility.Log("Query:" + JsonUtility.ToJson(_huaweiPlatformData.LaunchOptionsSyncResult));
            GetOAIDOption option = new GetOAIDOption()
            {
                success = res =>
                {
                    _config.OAID = res.oaid;
                    AddLoginParameterCount();
                    LogUtility.Log("SetKeepScreenOn success");
                },
                fail = () => { LogUtility.Log("SetKeepScreenOn failed"); },
                complete = () => { LogUtility.Log("SetKeepScreenOn complete"); }
            };
            QG.GetOAID(option);

            GetSystemInfoOption getSystemInfoOption = new GetSystemInfoOption
            {
                success = (res) =>
                {
                    Debug.Log("GetSystemInfo 手机品牌brand: " + res.brand + ", 手机型号model: " + res.model +
                              ", 设备像素比pixelRatio: " +
                              res.pixelRatio + ", 屏幕宽度screenWidth: " +
                              res.screenWidth + ", 屏幕高度screenHeight: " + res.screenHeight + ", 可使用窗口宽度windowWidth: " +
                              res.windowWidth
                              + ", 可使用窗口高度windowHeight: " + res.windowHeight + ", 系统语言language: " + res.language +
                              ", 系统地区region: " + res.region +
                              ", 系统语言书写方式script: " + res.script + ", 渲染引擎版本号coreVersion: " + res.coreVersion +
                              ", 渲染引擎版本号COREVersion: " +
                              res.COREVersion + ", 操作系统版本system: " + res.system
                              + ", 客户端平台platform: " + res.platform + ", 快应用中心版本version: " + res.version +
                              ", 状态栏高度statusBarHeight: " +
                              res.statusBarHeight + ", 运行平台版本名称platformVersionName: " + res.platformVersionName +
                              ", 运行平台标准版本号platformVersionCode: " +
                              res.platformVersionCode + ", 安全区域SafeArea: " + JsonUtility.ToJson(res.safeArea));

                    _huaweiPlatformData.SystemInfoOption = res;
                    AddLoginParameterCount();
                },
                fail = () => { Debug.Log("GetSystemInfoOption fail."); },
                complete = () => { Debug.Log("GetSystemInfoOption Complete."); }
            };
            QG.GetSystemInfo(getSystemInfoOption);
        }

        protected void AddLoginParameterCount()
        {
            _curLoginParameterCount++;
            if (_curLoginParameterCount == 2)
            {
                GlobalEvents.Emit(SdkEventNames.SdkLoginOverAndStartConnectToServer);
            }
        }

        public override bool WillShowPrivacyThenInit()
        {
            return _huaweiPlatformData.WillShowPrivacyThenInit && StorageUtility.GetInt("isAgree") == 0;
        }

        public override void CompleteInitOver(string netJson)
        {
            base.CompleteInitOver(netJson);
            _huaweiPlatformData.AnalysisAdData(netJson);
            AnalysisIapData(netJson);
            InitIap();
            StartTimeCheck();
            _huaweiBannerAd = new HuaweiBannerAd(this);
            _huaweiInterstitialAd = new HuaweiInterstitialAd(this);
            _huaweiRewardVideoAd = new HuaweiRewardVideoAd(this);
            _huaweiMultipleRewardVideoAd = new HuaweiMultipleRewardVideoAd(this);
        }


        protected override void StartTimeCheck()
        {
            HuaweiPlatformConfigData curConfigData = _huaweiPlatformData.PlatformConfigData;
            if (curConfigData.InterstitialGap > 0)
            {
                StartTimer("interstitial", curConfigData.InterstitialGap, curConfigData.InterstitialGapRandomOffset,
                    () => { ShowInterstitial(false); });
            }

            if (curConfigData.RewardGap > 0)
            {
                StartTimer("reward", curConfigData.RewardGap, curConfigData.RewardGapRandomOffset, () =>
                {
                    if (curConfigData.AutoShowRewardVideoIsMultiple)
                    {
                        ShowMultipleRewardVideo(null, 1, false);
                    }
                    else
                    {
                        ShowRewardVideo(null, false);
                    }
                });
            }

            if (curConfigData.InterstitialStart > 0)
            {
                DelayExecute(curConfigData.InterstitialStart, () => { ShowInterstitial(false); });
            }

            if (curConfigData.RewardStart > 0)
            {
                DelayExecute(curConfigData.RewardStart, () => { ShowRewardVideo(null, false); });
            }

            if (curConfigData.ShowShortCutTime > 0)
            {
                DelayExecute(curConfigData.ShowShortCutTime, () => { AddToShortCut(null); });
            }
        }

        #endregion

        #region IAA

        public override void ShowBanner(bool isAutoShow)
        {
            double bannerHeight = _huaweiPlatformData.PlatformConfigData.BannerGravity == 0
                ? _huaweiPlatformData.SystemInfoOption.screenHeight - 57
                : 57;

            _huaweiBannerAd.ShowAd(_huaweiPlatformData.GetAdId(EAdType.Banner), bannerHeight,
                _huaweiPlatformData.PlatformConfigData.BannerAutoShowTime);
        }

        public override void ShowInterstitial(bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.Interstitial))
                {
                    return;
                }
            }

            _huaweiInterstitialAd.ShowAd(_huaweiPlatformData.GetAdId(EAdType.Interstitial));
        }

        public override void ShowRewardVideo(Action<bool> callBack, bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.RewardVideo))
                {
                    return;
                }
            }

            _huaweiRewardVideoAd.ShowAd(callBack, _huaweiPlatformData.GetAdId(EAdType.RewardVideo));
        }

        public override void ShowMultipleRewardVideo(Action<bool> callBack, int showCount, bool isAutoShow)
        {
            if (isAutoShow)
            {
                if (CantAutoShow(EAdType.RewardVideo))
                {
                    return;
                }
            }

            int willShowCount = _huaweiPlatformData.GetRandomMultipleRewardVideoCount();
            if (showCount > 1)
            {
                willShowCount = showCount;
            }


            _huaweiMultipleRewardVideoAd.ShowAd(callBack, _huaweiPlatformData.GetAdId(EAdType.RewardVideo),
                willShowCount);
        }

        public override void AddAdShowCount(EAdType adType)
        {
            if (_curAdShowCountDict.ContainsKey(adType))
            {
                _curAdShowCountDict[adType]++;
            }
        }

        public bool CantAutoShow(EAdType adType)
        {
            if (_curAdShowCountDict.ContainsKey(adType))
            {
                int curMaxCount = _huaweiPlatformData.GetAdMaxAutoShowCount(adType);

                if (curMaxCount > 0)
                {
                    if (_curAdShowCountDict[adType] > curMaxCount)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        #endregion

        #region IAP

        /// <summary>
        /// 当前华为账号所在的服务国家/地区是否支持IAP支付
        /// </summary>
        private bool _isEnvReady = false;

        private bool _iapInitOver = false;

        // 商品信息缓存
        private Dictionary<string, ProductInfo> _productInfoCache =
            new Dictionary<string, ProductInfo>();

        private const string PENDING_CONSUME_KEY = "iap_pending_consume";

        private List<string> _reconsumeErrorOrders = new List<string>();

        private void AnalysisIapData(string netJson)
        {
            HuaweiLoginResponse loginResponse = JsonUtility.FromJson<HuaweiLoginResponse>(netJson);
            var iapData = loginResponse?.data?.iapData;
            if (iapData == null)
            {
                LogUtility.Log("IAP数据为空");
                return;
            }

            _config.PublicKey = iapData.publicKey;
            _config.ProductIds = new Dictionary<int, List<string>>();
            _config.ProductIdToPriceType = new Dictionary<string, int>();
            List<string> commodityType0 = new List<string>();
            List<string> commodityType1 = new List<string>();
            List<string> commodityType2 = new List<string>();
            for (int i = 0; i < iapData.productIds.Length; i++)
            {
                HuaweiCommodityData curData = iapData.productIds[i];
                if (!_config.ProductIdToPriceType.ContainsKey(curData.commodityId))
                {
                    _config.ProductIdToPriceType.Add(curData.commodityId, curData.priceType);
                }

                if (curData.priceType == 0)
                {
                    commodityType0.Add(curData.commodityId);
                }
                else if (curData.priceType == 1)
                {
                    commodityType1.Add(curData.commodityId);
                }
                else
                {
                    commodityType2.Add(curData.commodityId);
                }
            }

            _config.ProductIds.Add(0, commodityType0);
            _config.ProductIds.Add(1, commodityType1);
            _config.ProductIds.Add(2, commodityType2);

            _iapInitOver = true;
        }

        /// <summary>
        /// 初始化IAP
        /// </summary>
        public void InitIap()
        {
            IsEnvReady((isReady) =>
            {
                this._isEnvReady = isReady;
                LogUtility.Log("当前环境是否支持IAP:" + isReady);
                if (isReady)
                {
                    CheckPendingPurchases(false);
                }
            });
            IsSandboxActivated();
        }

        #region 购买

        /// <summary>
        /// IAP
        /// </summary>
        public override void PurchasingIap(string productId, Action<bool> callback)
        {
            if (_isEnvReady == false || _iapInitOver==false)
            {
                LogUtility.LogError("未初始化完成或者不支持IAP支付");
                callback?.Invoke(false);
                return;
            }

            if (productId.Equals(String.Empty))
            {
                LogUtility.LogError("空的商品ID");
                callback?.Invoke(false);
                return;
            }

            if (!_productInfoCache.ContainsKey(productId))
            {
                LogUtility.LogError($"[IAP] 未找到商品配置: {productId}");
                if (_config.ProductIdToPriceType.TryGetValue(productId, out int priceType))
                {
                    ObtainProductInfo(priceType, (isSuccess) =>
                    {
                        if (isSuccess)
                        {
                            ProductInfo productInfo = _productInfoCache[productId];
                            if (productInfo.priceType == 1)
                            {
                                CheckIfAlreadyOwned(1, productId, (isOwned) =>
                                {
                                    if (isOwned)
                                    {
                                        LogUtility.Log($"[IAP] 商品已拥有: {productId}");
                                        callback?.Invoke(true);
                                        return;
                                    }

                                    PurchaseProduct(productInfo, callback);
                                });
                            }
                            else
                            {
                                PurchaseProduct(productInfo, callback);
                            }
                        }
                    });
                }

                return;
            }

            ProductInfo productInfo = _productInfoCache[productId];
            if (productInfo.priceType == 1)
            {
                CheckIfAlreadyOwned(1, productId, (isOwned) =>
                {
                    if (isOwned)
                    {
                        LogUtility.Log($"[IAP] 商品已拥有: {productId}");
                        // 已拥有也算成功，游戏逻辑可以直接解锁
                        callback?.Invoke(true);
                        return;
                    }

                    PurchaseProduct(productInfo, callback);
                });
            }
            else
            {
                PurchaseProduct(productInfo, callback);
            }
        }

        public override List<string> GetReconsumeErrorOrders()
        {
            if (_isEnvReady == false || _iapInitOver==false)
            {
                return null;
            }
            
            return _reconsumeErrorOrders;
        }

        /// <summary>
        /// 执行购买 - 流程图步骤 1-4
        /// </summary>
        private void PurchaseProduct(ProductInfo productInfo, Action<bool> callback)
        {
            LogUtility.Log($"[IAP] 步骤1: 发起购买 productId={productInfo.productId}, priceType={productInfo.priceType}");
            CreatePurchaseIntentOption option = new CreatePurchaseIntentOption
            {
                applicationID = _config.AppId,
                publicKey = _config.PublicKey,
                productId = productInfo.productId,
                priceType = productInfo.priceType,

                success = res =>
                {
                    LogUtility.Log($"[IAP] 步骤4: 购买结果 returnCode={res.returnCode}");

                    //使用私钥签名购买的签名字符串，签名算法为“SHA256WITHRSA”
                    //支付成功后，需使用支付公钥对购买信息进行验签
                    InAppPurchaseData purchaseData = null;
                    if (!string.IsNullOrEmpty(res.inAppPurchaseData))
                    {
                        purchaseData = JsonUtility.FromJson<InAppPurchaseData>(res.inAppPurchaseData);
                    }

                    if (purchaseData != null)
                    {
                        LogUtility.Log("购买商品:" + JsonUtility.ToJson(res));
                        // 步骤5: 上报服务器验证发货
                        RequestServerDelivery(
                            productInfo.productId,
                            productInfo.priceType,
                            purchaseData.purchaseToken,
                            res.inAppPurchaseData,
                            res.inAppDataSignature,
                            callback
                        );
                    }
                    else
                    {
                        LogUtility.LogError("[IAP] 解析购买数据失败");
                        callback?.Invoke(false);
                    }
                },

                fail = res =>
                {
                    LogUtility.LogError($"[IAP] 购买异常: code={res.code}, data={res.data}");
                    callback?.Invoke(false);
                },

                complete = () => { }
            };

            QG.CreatePurchaseIntent(option);
        }

        /// <summary>
        /// 步骤5-8: 请求服务器验证并发货
        /// </summary>
        private void RequestServerDelivery(string productId, int priceType, string purchaseToken,
            string inAppPurchaseData, string inAppDataSignature,
            Action<bool> callBack)
        {
            LogUtility.Log("[IAP] 步骤5: 上报服务器请求发货");


            Dictionary<string, string> requestData = SerializeConnectWithBackData();
            requestData.Add("productId", productId);
            requestData.Add("priceType", priceType.ToString());
            requestData.Add("purchaseToken", purchaseToken);
            requestData.Add("inAppDataSignature", inAppDataSignature);
            requestData.Add("hasPurchaseCommodity", "0");

            string encodedPurchaseData = Convert.ToBase64String(Encoding.UTF8.GetBytes(inAppPurchaseData));
            requestData.Add("inAppPurchaseData", encodedPurchaseData);

            NetManager.Instance.RequestIapDelivery(
                DictToJson(requestData),
                (response) =>
                {
                    LogUtility.Log($"[IAP] 步骤8: 服务器发货成功");

                    // 步骤9-12: 消耗商品（仅消耗型需要）
                    if (priceType == 0)
                    {
                        string developerChallenge = GenerateDeveloperChallenge();

                        ConsumeProduct(purchaseToken, developerChallenge, (consumeSuccess) =>
                        {
                            if (consumeSuccess)
                            {
                                LogUtility.Log("[IAP] 步骤12: 消耗完成");
                            }
                            else
                            {
                                // 消耗失败，保存待重试（但对用户来说购买已成功）
                                LogUtility.LogWarning("[IAP] 消耗失败，已保存待重试");
                            }

                            // 发货成功就算购买成功
                            callBack?.Invoke(true);
                        });
                    }
                    else
                    {
                        // 非消耗型不需要消耗
                        callBack?.Invoke(true);
                    }
                },
                // 发货失败
                (error) =>
                {
                    LogUtility.LogError($"[IAP] 服务器发货失败: {error}");
                    CheckPendingPurchases(true);
                    callBack?.Invoke(false);
                }
            );
        }

        /// <summary>
        /// 消耗完成后,向服务器发送消耗成功
        /// </summary>
        /// <param name="purchaseToken"></param>
        private void RequestServerDelivery(string purchaseToken)
        {
            LogUtility.Log("[IAP] 步骤13: 上报服务器请求消耗");

            Dictionary<string, string> requestData = SerializeConnectWithBackData();
            requestData.Add("purchaseToken", purchaseToken);
            requestData.Add("hasPurchaseCommodity", "1");

            NetManager.Instance.RequestIapDelivery(
                DictToJson(requestData),
                (response) => { LogUtility.Log($"[IAP] 步骤13: 消耗发送成功"); },
                // 发货失败
                (error) => { LogUtility.LogError($"[IAP] 服务器发货失败: {error}"); }
            );
        }

        /// <summary>
        /// 步骤10-12: 消耗商品
        /// </summary>
        private void ConsumeProduct(string purchaseToken, string developerChallenge, Action<bool> callback)
        {
            LogUtility.Log($"[IAP] 步骤10: 发送消耗请求 token={purchaseToken}");

            ConsumeOwnedPurchaseOption option = new ConsumeOwnedPurchaseOption
            {
                applicationID = _config.AppId,
                purchaseToken = purchaseToken,
                publicKey = _config.PublicKey,
                developerChallenge = developerChallenge, // 必须传入挑战字

                success = res =>
                {
                    LogUtility.Log($"[IAP] 步骤11: 消耗结果 returnCode={res.returnCode}, errMsg={res.errMsg}");
                    bool success = res.returnCode == 0;
                    if (success)
                    {
                        // 解析消耗数据
                        if (!string.IsNullOrEmpty(res.consumePurchaseData))
                        {
                            ConsumePurchaseData consumeData =
                                JsonUtility.FromJson<ConsumePurchaseData>(res.consumePurchaseData);
                            LogUtility.Log(
                                $"[IAP] 消耗成功: productId={consumeData.productId}, consumptionState={consumeData.consumptionState}");
                            
                            RequestServerDelivery(purchaseToken);
                        }
                    }

                    callback?.Invoke(success);
                },

                fail = res =>
                {
                    LogUtility.LogError($"[IAP] 消耗失败: code={res.code}");
                    callback?.Invoke(false);
                },

                complete = () => { }
            };

            QG.ConsumeOwnedPurchase(option);
        }

        /// <summary>
        /// 检查非消耗型商品是否已拥有
        /// </summary>
        private void CheckIfAlreadyOwned(int priceType, string productId, Action<bool> callback)
        {
            ObtainOwnedPurchases(priceType, (res) =>
            {
                LogUtility.Log($"当前{priceType}类型的商品列表:" + JsonUtility.ToJson(res));
                bool isOwned = false;
                if (res != null)
                {
                    if (res.inAppPurchaseDataList != null && res.inAppPurchaseDataList.Count > 0)
                    {
                        for (int i = 0; i < res.inAppPurchaseDataList.Count; i++)
                        {
                            string jsonStr = res.inAppPurchaseDataList[i];
                            InAppPurchaseData purchaseData = JsonUtility.FromJson<InAppPurchaseData>(jsonStr);

                            Debug.Log($"商品{i}: productId={purchaseData.productId}, " +
                                      $"orderId={purchaseData.orderId}, " +
                                      $"price={purchaseData.price}, " +
                                      $"consumptionState={purchaseData.consumptionState}, " +
                                      $"purchaseToken={purchaseData.purchaseToken}");

                            if (purchaseData.productId == productId)
                            {
                                isOwned = true;
                                break;
                            }
                        }
                    }
                }

                callback?.Invoke(isOwned);
            });
        }

        #endregion

        #region 补单逻辑

        /// <summary>
        /// 检查未完成的购买（补单）
        /// </summary>
        private void CheckPendingPurchases(bool isSingleOrder)
        {
            LogUtility.Log("[IAP] 检查未完成订单...");
            ObtainOwnedPurchases(0, (res) =>
            {
                if (res != null && res.inAppPurchaseDataList != null && res.inAppPurchaseDataList.Count > 0)
                {
                    LogUtility.Log($"[IAP] 发现 {res.inAppPurchaseDataList.Count} 个未消耗订单");
                    ProcessPendingOrder(res.inAppPurchaseDataList);
                }
                else
                {
                    LogUtility.Log("[IAP] 无未消耗订单");
                }
            });
        }

        [Serializable]
        private class PurchaseData
        {
            public string purchaseToken;
        }

        /// <summary>
        /// 处理单个待补单订单
        /// </summary>
        private void ProcessPendingOrder(List<string> purchaseDataList)
        {
            List<string> tokenList = purchaseDataList
                .Select(json => JsonUtility.FromJson<PurchaseData>(json).purchaseToken)
                .ToList();
            string dataList = "[" + string.Join(",", tokenList.Select(s => $"\"{s}\"")) + "]";
            string encodedPurchaseData = Convert.ToBase64String(Encoding.UTF8.GetBytes(dataList));

            Dictionary<string, string> requestData = SerializeConnectWithBackData();
            requestData.Add("purchaseTokenArray", encodedPurchaseData);

            LogUtility.Log($"[IAP] 处理补单:" + dataList + "-----:" + encodedPurchaseData);

            NetManager.Instance.CheckOrderStatus(
                DictToJson(requestData),
                (response) =>
                {
                    try
                    {
                        var batchResponse = JsonUtility.FromJson<NetManager.OrderStatusResponse>(response);
                        LogUtility.Log("[IAP] 补单: 订单已发货，执行消耗:" + response);
                        if (batchResponse != null && batchResponse.datas != null && batchResponse.datas.Count > 0)
                        {
                            // 使用顺序处理，从第0个开始
                            ProcessConsumeSequentially(batchResponse.datas, 0);
                        }
                    }
                    catch (Exception e)
                    {
                        LogUtility.LogError($"[IAP] 补单: 解析订单状态失败 {e.Message}");
                    }
                },
                (error) => { LogUtility.LogError($"[IAP] 补单: 查询订单状态失败 {error}"); }
            );
        }

        /// <summary>
        /// 顺序处理消耗订单
        /// </summary>
        /// <param name="orders">订单列表</param>
        /// <param name="index">当前处理的索引</param>
        private void ProcessConsumeSequentially(List<NetManager.ErrorOrderData> orders, int index)
        {
            if (index >= orders.Count)
            {
                LogUtility.Log("[IAP] 补单: 所有订单处理完成");
                return;
            }

            var result = orders[index];
            string challenge = GenerateDeveloperChallenge();

            LogUtility.Log($"[IAP] 补单: 开始处理第 {index + 1}/{orders.Count} 个订单, token: {result.token}");

            ConsumeProduct(result.token, challenge, (isSuccess) =>
            {
                if (isSuccess)
                {
                    _reconsumeErrorOrders.Add(result.productId);
                    LogUtility.Log($"[IAP] 补单: 第 {index + 1} 个订单消耗成功,添加进补单列表");
                }
                else
                {
                    LogUtility.LogError($"[IAP] 补单: 第 {index + 1} 个订单消耗失败");
                }
                ProcessConsumeSequentially(orders, index + 1);
            });
        }

        #endregion

        #region 其他

        /// <summary>
        /// 查询用户已购买的商品数据
        /// 0=>消耗型: 返回已购未消耗的商品
        /// 1=>非消耗型: 返回所有已购买的商品
        /// 2=>订阅型: 返回正生效的订阅
        /// </summary>
        public void ObtainOwnedPurchases(int priceType, Action<ObtainOwnedPurchasesSuccessResult> callBack)
        {
            ObtainOwnedPurchasesOption option = new ObtainOwnedPurchasesOption
            {
                applicationID = _config.AppId,
                priceType = priceType,
                publicKey = _config.PublicKey,
                success = res =>
                {
                    LogUtility.Log($"[IAP] ObtainOwnedPurchases({priceType}) success: returnCode={res.returnCode}, " +
                                   $"itemCount={res.itemList?.Count ?? 0}, dataCount={res.inAppPurchaseDataList?.Count ?? 0}");
                    callBack?.Invoke(res);
                },
                fail = res =>
                {
                    LogUtility.LogError(
                        $"[IAP] ObtainOwnedPurchases({priceType}) failed: code={res.code}, data={res.data}");
                    callBack?.Invoke(null);
                },
                complete = () => { }
            };
            QG.ObtainOwnedPurchases(option);
        }

        /// <summary>
        /// 通过该接口可以判断当前设备登录的华为账号及快游戏的RPK版本是否满足沙盒条件
        /// </summary>
        public void IsSandboxActivated()
        {
            IsSandboxActivatedOption option = new IsSandboxActivatedOption
            {
                applicationID = _config.AppId,
                success = res =>
                {
                    LogUtility.Log($"[IAP] IsSandboxActivated: returnCode={res.returnCode}, " +
                                   $"isSandboxUser={res.isSandboxUser}, isSandboxApk={res.isSandboxApk}");
                },
                fail = res => { LogUtility.Log($"[IAP] IsSandboxActivated failed: code={res.code}"); },
                complete = () => { }
            };
            QG.IsSandboxActivated(option);
        }

        /// <summary>
        /// 生成唯一挑战字
        /// </summary>
        private string GenerateDeveloperChallenge()
        {
            return $"{_config.OAID}_{DateTime.Now.Ticks}";
        }

        /// <summary>
        /// 通过该接口可以判断当前华为账号所在的服务国家/地区是否支持IAP支付。
        /// </summary>
        private void IsEnvReady(Action<bool> callback)
        {
            IsEnvReadyOption option = new IsEnvReadyOption
            {
                applicationID = MiniGameSdkManager.GetSdkConfig().AppId,
                success = res => { callback?.Invoke(true); },
                fail = res => { callback?.Invoke(false); },
                complete = () => { }
            };
            QG.IsEnvReady(option);
        }

        /// <summary>
        /// 查询在AGC控制台配置的商品详情
        /// </summary>
        public void ObtainProductInfo(int priceType, [CanBeNull] Action<bool> callBack)
        {
            if (!_config.ProductIds.ContainsKey(priceType))
            {
                return;
            }

            List<string> productIds = new List<string>(_config.ProductIds[priceType]);
            if (productIds.Count == 0)
            {
                return;
            }

            ObtainProductInfoOption option = new ObtainProductInfoOption
            {
                applicationID = _config.AppId,
                priceType = priceType,
                productIds = productIds,
                success = res =>
                {
                    LogUtility.Log(
                        $"[IAP] ObtainProductInfo({priceType}) success: returnCode={res.returnCode}, count={res.productInfoList?.Count ?? 0}");

                    if (res.productInfoList != null)
                    {
                        foreach (var info in res.productInfoList)
                        {
                            // 缓存商品信息
                            _productInfoCache[info.productId] = info;
                            LogUtility.Log($"[IAP] 商品: {info.productId}, 名称: {info.productName}, 价格: {info.price}");
                        }

                        if (callBack != null)
                        {
                            callBack.Invoke(true);
                        }
                    }
                },
                fail = res =>
                {
                    LogUtility.LogError(
                        $"[IAP] ObtainProductInfo({priceType}) failed: code={res.code}, data={res.data}");
                    if (callBack != null)
                    {
                        callBack.Invoke(false);
                    }
                },
                complete = () => { }
            };

            QG.ObtainProductInfo(option);
        }

        #endregion

        #endregion


        public override void ExitGame()
        {
            ExitApplicationOption exitApplicationOption = new ExitApplicationOption
            {
                success = () => { Debug.Log("ExitApplicationOption success."); },
                fail = () => { Debug.Log("ExitApplicationOption fail."); },
                complete = () => { Debug.Log("ExitApplicationOption Complete."); }
            };
            QG.ExitApplication(exitApplicationOption);
        }

        public override void AddToShortCut(Action<bool> callBack)
        {
            HasShortcutInstalledOption hasShortcutInstalledOption = new HasShortcutInstalledOption
            {
                success = (res) =>
                {
                    if (!res.hasShortcut)
                    {
                        InstallShortcutOption installShortcutOption = new InstallShortcutOption
                        {
                            message = "将快捷方式添加到桌面，方便下次使用",
                            success = (res) =>
                            {
                                if (callBack != null)
                                {
                                    callBack.Invoke(true);
                                }
                                LogUtility.Log("添加成功." + res.message);
                            },
                            fail = (res) =>
                            {
                                if (callBack != null)
                                {
                                    callBack.Invoke(false);
                                }
                                LogUtility.Log("添加失败errocode:" + res.errocode + ",erromsg: " + res.erromsg);
                            },
                            complete = () => { }
                        };
                        QG.InstallShortcut(installShortcutOption);
                    }
                    else
                    {
                        if (callBack != null)
                        {
                            callBack.Invoke(false);
                        }
                    }
                },
                fail = (res) =>
                {
                    if (callBack != null)
                    {
                        callBack.Invoke(false);
                    }
                    LogUtility.Log("查找快捷方式失败" + res.errorMsg);
                },
                complete = () => { }
            };
            QG.HasShortcutInstalled(hasShortcutInstalledOption);
        }

        public override void ShareThisGame()
        {
        }

        public HuaweiPlatformData GetPlatformData()
        {
            return _huaweiPlatformData;
        }
    }
}