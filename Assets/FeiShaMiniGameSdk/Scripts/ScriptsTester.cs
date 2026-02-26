// using System;
// using System.Collections.Generic;
// using Core.FeiShaMiniGameSdk.Net;
// using HWWASM;
// using UnityEngine;
//
// namespace Core.FeiShaMiniGameSdk
// {
//     public class ScriptsTester
//     {
//         #region IAP
//
//         /// <summary>
//         /// 当前华为账号所在的服务国家/地区是否支持IAP支付
//         /// </summary>
//         private bool _isEnvReady = false;
//
//         /// <summary>
//         /// 当前设备登录的华为账号及快游戏的RPK版本是否满足沙盒条件
//         /// </summary>
//         private bool _isSandboxActivated = false;
//
//         // 商品信息缓存 (productId -> ProductInfo)
//         private Dictionary<string, ProductInfo> _productInfoCache = new Dictionary<string, ProductInfo>();
//
//         // 当前购买状态
//         private Action<bool> _currentPurchaseCallback;
//         private string _currentPurchaseProductId;
//         private int _currentPurchasePriceType;
//         private string _currentPurchaseToken;
//         private string _currentInAppPurchaseData;
//         private string _currentInAppDataSignature;
//
//         // 本地存储Key
//         private const string PENDING_CONSUME_KEY = "iap_pending_consume";
//
//         /// <summary>
//         /// 初始化IAP - 在 CompleteInitOver 中调用
//         /// </summary>
//         public void InitIap()
//         {
//             IsEnvReady((isReady) =>
//             {
//                 _isEnvReady = isReady;
//                 LogUtility.Log($"[IAP] IsEnvReady: {isReady}");
//
//                 if (isReady)
//                 {
//                     // 获取商品信息
//                     GetObtainProductInfo();
//                     // 检查未完成订单（补单）
//                     CheckPendingPurchases();
//                 }
//             });
//
//             IsSandboxActivated();
//         }
//
//         /// <summary>
//         /// 统一购买入口
//         /// </summary>
//         /// <param name="productId">商品ID</param>
//         /// <param name="callback">购买结果回调</param>
//         public override void PurchasingIap(string productId, Action<bool> callback)
//         {
//             if (!_isEnvReady)
//             {
//                 LogUtility.LogError("[IAP] 未初始化或不支持IAP支付");
//                 callback?.Invoke(false);
//                 return;
//             }
//
//             if (string.IsNullOrEmpty(productId))
//             {
//                 LogUtility.LogError("[IAP] 商品ID为空");
//                 callback?.Invoke(false);
//                 return;
//             }
//
//             if (!_productInfoCache.ContainsKey(productId))
//             {
//                 LogUtility.LogError($"[IAP] 未找到商品配置: {productId}");
//                 callback?.Invoke(false);
//                 return;
//             }
//
//             ProductInfo productInfo = _productInfoCache[productId];
//
//             // 非消耗型商品先检查是否已拥有
//             if (productInfo.priceType == 1)
//             {
//                 CheckIfAlreadyOwned(productId, (isOwned) =>
//                 {
//                     if (isOwned)
//                     {
//                         LogUtility.Log($"[IAP] 商品已拥有: {productId}");
//                         callback?.Invoke(true);
//                         return;
//                     }
//
//                     PurchaseProduct(productInfo, callback);
//                 });
//             }
//             else
//             {
//                 PurchaseProduct(productInfo, callback);
//             }
//         }
//
//         /// <summary>
//         /// 执行购买 - 流程图步骤 1-4
//         /// </summary>
//         private void PurchaseProduct(ProductInfo productInfo, Action<bool> callback)
//         {
//             _currentPurchaseCallback = callback;
//             _currentPurchaseProductId = productInfo.productId;
//             _currentPurchasePriceType = productInfo.priceType;
//
//             LogUtility.Log($"[IAP] 步骤1: 发起购买 productId={productInfo.productId}, priceType={productInfo.priceType}");
//
//             CreatePurchaseIntentOption option = new CreatePurchaseIntentOption
//             {
//                 applicationID = _config.AppId,
//                 publicKey = _config.PublicKey,
//                 productId = productInfo.productId,
//                 priceType = productInfo.priceType,
//                 developerPayload = $"userId_{_config.PlayerId}_{DateTime.Now.Ticks}", // 商户侧保留信息
//
//                 success = res =>
//                 {
//                     LogUtility.Log($"[IAP] 步骤4: 购买结果 returnCode={res.returnCode}, errMsg={res.errMsg}");
//
//                     if (res.returnCode == 0)
//                     {
//                         // 保存购买数据
//                         _currentInAppPurchaseData = res.inAppPurchaseData;
//                         _currentInAppDataSignature = res.inAppDataSignature;
//
//                         // 解析购买数据
//                         InAppPurchaseData purchaseData = null;
//                         if (!string.IsNullOrEmpty(res.inAppPurchaseData))
//                         {
//                             purchaseData = JsonUtility.FromJson<InAppPurchaseData>(res.inAppPurchaseData);
//                         }
//
//                         if (purchaseData != null)
//                         {
//                             _currentPurchaseToken = purchaseData.purchaseToken;
//
//                             // 步骤5: 上报服务器验证发货
//                             RequestServerDelivery(
//                                 productInfo.productId,
//                                 productInfo.priceType,
//                                 purchaseData.purchaseToken,
//                                 res.inAppPurchaseData,
//                                 res.inAppDataSignature
//                             );
//                         }
//                         else
//                         {
//                             LogUtility.LogError("[IAP] 解析购买数据失败");
//                             _currentPurchaseCallback?.Invoke(false);
//                         }
//                     }
//                     else
//                     {
//                         LogUtility.LogError($"[IAP] 购买失败: returnCode={res.returnCode}, errMsg={res.errMsg}");
//                         _currentPurchaseCallback?.Invoke(false);
//                     }
//                 },
//
//                 fail = res =>
//                 {
//                     LogUtility.LogError($"[IAP] 购买异常: code={res.code}, data={res.data}");
//                     _currentPurchaseCallback?.Invoke(false);
//                 },
//
//                 complete = () => { }
//             };
//
//             QG.CreatePurchaseIntent(option);
//         }
//
//         /// <summary>
//         /// 步骤5-8: 请求服务器验证并发货
//         /// </summary>
//         private void RequestServerDelivery(string productId, int priceType, string purchaseToken,
//             string inAppPurchaseData, string inAppDataSignature)
//         {
//             LogUtility.Log("[IAP] 步骤5: 上报服务器请求发货");
//
//             var requestData = new Dictionary<string, string>
//             {
//                 { "productId", productId },
//                 { "priceType", priceType.ToString() },
//                 { "purchaseToken", purchaseToken },
//                 { "inAppPurchaseData", inAppPurchaseData },
//                 { "inAppDataSignature", inAppDataSignature },
//                 { "playerId", _config.PlayerId }
//             };
//
//             NetManager.Instance.RequestIapDelivery(
//                 DictToJson(requestData),
//                 // 发货成功
//                 (response) =>
//                 {
//                     LogUtility.Log($"[IAP] 步骤8: 服务器发货成功");
//
//                     // 步骤9-12: 消耗商品（仅消耗型需要）
//                     if (priceType == 0)
//                     {
//                         // 生成唯一挑战字
//                         string developerChallenge = GenerateDeveloperChallenge();
//
//                         ConsumeProduct(purchaseToken, developerChallenge, (consumeSuccess) =>
//                         {
//                             if (consumeSuccess)
//                             {
//                                 LogUtility.Log("[IAP] 步骤12: 消耗完成");
//                             }
//                             else
//                             {
//                                 // 消耗失败，保存待重试
//                                 LogUtility.LogWarning("[IAP] 消耗失败，已保存待重试");
//                                 SavePendingConsume(purchaseToken);
//                             }
//
//                             // 发货成功就算购买成功
//                             _currentPurchaseCallback?.Invoke(true);
//                         });
//                     }
//                     else
//                     {
//                         // 非消耗型不需要消耗
//                         _currentPurchaseCallback?.Invoke(true);
//                     }
//                 },
//                 // 发货失败
//                 (error) =>
//                 {
//                     LogUtility.LogError($"[IAP] 服务器发货失败: {error}");
//                     _currentPurchaseCallback?.Invoke(false);
//                 }
//             );
//         }
//
//         /// <summary>
//         /// 步骤10-12: 消耗商品
//         /// </summary>
//         /// <param name="purchaseToken">购买令牌</param>
//         /// <param name="developerChallenge">挑战字，唯一标识本次消耗请求</param>
//         /// <param name="callback">结果回调</param>
//         private void ConsumeProduct(string purchaseToken, string developerChallenge, Action<bool> callback)
//         {
//             LogUtility.Log($"[IAP] 步骤10: 发送消耗请求 token={purchaseToken}");
//
//             ConsumeOwnedPurchaseOption option = new ConsumeOwnedPurchaseOption
//             {
//                 applicationID = _config.AppId,
//                 purchaseToken = purchaseToken,
//                 publicKey = _config.PublicKey,
//                 developerChallenge = developerChallenge, // 必须传入挑战字
//
//                 success = res =>
//                 {
//                     LogUtility.Log($"[IAP] 步骤11: 消耗结果 returnCode={res.returnCode}, errMsg={res.errMsg}");
//
//                     bool success = res.returnCode == 0;
//                     if (success)
//                     {
//                         // 解析消耗数据
//                         if (!string.IsNullOrEmpty(res.consumePurchaseData))
//                         {
//                             ConsumePurchaseData consumeData =
//                                 JsonUtility.FromJson<ConsumePurchaseData>(res.consumePurchaseData);
//                             LogUtility.Log(
//                                 $"[IAP] 消耗成功: productId={consumeData.productId}, consumptionState={consumeData.consumptionState}");
//                         }
//
//                         RemovePendingConsume(purchaseToken);
//                     }
//
//                     callback?.Invoke(success);
//                 },
//
//                 fail = res =>
//                 {
//                     LogUtility.LogError($"[IAP] 消耗失败: code={res.code}, data={res.data}");
//                     callback?.Invoke(false);
//                 },
//
//                 complete = () => { }
//             };
//
//             QG.ConsumeOwnedPurchase(option);
//         }
//
//         /// <summary>
//         /// 生成唯一挑战字
//         /// </summary>
//         private string GenerateDeveloperChallenge()
//         {
//             // 不超过64个字符
//             return $"{_config.PlayerId}_{DateTime.Now.Ticks}";
//         }
//
//         #region 补单逻辑
//
//         /// <summary>
//         /// 检查未完成的购买（补单）
//         /// </summary>
//         private void CheckPendingPurchases()
//         {
//             LogUtility.Log("[IAP] 检查未完成订单...");
//
//             // 1. 重试本地保存的待消耗订单
//             RetryPendingConsumes();
//
//             // 2. 查询华为服务器未消耗的消耗型订单
//             ObtainOwnedPurchases(0, (res) =>
//             {
//                 if (res != null && res.inAppPurchaseDataList != null && res.inAppPurchaseDataList.Count > 0)
//                 {
//                     LogUtility.Log($"[IAP] 发现 {res.inAppPurchaseDataList.Count} 个未消耗订单");
//
//                     for (int i = 0; i < res.inAppPurchaseDataList.Count; i++)
//                     {
//                         string dataStr = res.inAppPurchaseDataList[i];
//                         string signature = (res.inAppSignature != null && res.inAppSignature.Count > i)
//                             ? res.inAppSignature[i]
//                             : "";
//
//                         var purchaseData = JsonUtility.FromJson<InAppPurchaseData>(dataStr);
//                         if (purchaseData != null)
//                         {
//                             ProcessPendingOrder(purchaseData, dataStr, signature);
//                         }
//                     }
//                 }
//                 else
//                 {
//                     LogUtility.Log("[IAP] 无未消耗订单");
//                 }
//             });
//         }
//
//         /// <summary>
//         /// 处理单个待补单订单
//         /// </summary>
//         private void ProcessPendingOrder(InAppPurchaseData purchaseData, string inAppPurchaseDataStr, string signature)
//         {
//             LogUtility.Log($"[IAP] 处理补单: productId={purchaseData.productId}, orderId={purchaseData.orderId}");
//
//             // 向服务器查询该订单是否已发货
//             var requestData = new Dictionary<string, string>
//             {
//                 { "purchaseToken", purchaseData.purchaseToken },
//                 { "orderId", purchaseData.orderId },
//                 { "playerId", _config.PlayerId }
//             };
//
//             NetManager.Instance.CheckOrderStatus(
//                 DictToJson(requestData),
//                 (response) =>
//                 {
//                     try
//                     {
//                         var statusData = JsonUtility.FromJson<NetManager.OrderStatusResponse>(response);
//
//                         if (statusData.isDelivered)
//                         {
//                             // 已发货，直接消耗
//                             LogUtility.Log("[IAP] 补单: 订单已发货，执行消耗");
//                             string challenge = GenerateDeveloperChallenge();
//                             ConsumeProduct(purchaseData.purchaseToken, challenge, null);
//                         }
//                         else
//                         {
//                             // 未发货，重新请求发货
//                             LogUtility.Log("[IAP] 补单: 订单未发货，重新请求发货");
//                             RequestServerDeliveryForPending(purchaseData, inAppPurchaseDataStr, signature);
//                         }
//                     }
//                     catch (Exception e)
//                     {
//                         LogUtility.LogError($"[IAP] 补单: 解析订单状态失败 {e.Message}");
//                     }
//                 },
//                 (error) => { LogUtility.LogError($"[IAP] 补单: 查询订单状态失败 {error}"); }
//             );
//         }
//
//         /// <summary>
//         /// 补单时请求服务器发货
//         /// </summary>
//         private void RequestServerDeliveryForPending(InAppPurchaseData purchaseData, string inAppPurchaseDataStr,
//             string signature)
//         {
//             var requestData = new Dictionary<string, string>
//             {
//                 { "productId", purchaseData.productId },
//                 { "priceType", purchaseData.kind.ToString() },
//                 { "purchaseToken", purchaseData.purchaseToken },
//                 { "orderId", purchaseData.orderId },
//                 { "inAppPurchaseData", inAppPurchaseDataStr },
//                 { "inAppDataSignature", signature },
//                 { "playerId", _config.PlayerId },
//                 { "isRetry", "true" }
//             };
//
//             NetManager.Instance.RequestIapDelivery(
//                 DictToJson(requestData),
//                 (response) =>
//                 {
//                     LogUtility.Log("[IAP] 补单发货成功，执行消耗");
//                     string challenge = GenerateDeveloperChallenge();
//                     ConsumeProduct(purchaseData.purchaseToken, challenge, null);
//                 },
//                 (error) => { LogUtility.LogError($"[IAP] 补单发货失败: {error}"); }
//             );
//         }
//
//         #endregion
//
//         #region 本地持久化
//
//         private void SavePendingConsume(string purchaseToken)
//         {
//             var pendingList = GetPendingConsumeList();
//             if (!pendingList.Contains(purchaseToken))
//             {
//                 pendingList.Add(purchaseToken);
//                 StorageUtility.SetString(PENDING_CONSUME_KEY, string.Join("|", pendingList));
//                 LogUtility.Log($"[IAP] 保存待消耗Token: {purchaseToken}");
//             }
//         }
//
//         private void RemovePendingConsume(string purchaseToken)
//         {
//             var pendingList = GetPendingConsumeList();
//             if (pendingList.Remove(purchaseToken))
//             {
//                 StorageUtility.SetString(PENDING_CONSUME_KEY, string.Join("|", pendingList));
//                 LogUtility.Log($"[IAP] 移除待消耗Token: {purchaseToken}");
//             }
//         }
//
//         private List<string> GetPendingConsumeList()
//         {
//             string data = StorageUtility.GetString(PENDING_CONSUME_KEY, "");
//             if (string.IsNullOrEmpty(data))
//             {
//                 return new List<string>();
//             }
//
//             return new List<string>(data.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries));
//         }
//
//         private void RetryPendingConsumes()
//         {
//             var pendingList = GetPendingConsumeList();
//             LogUtility.Log($"[IAP] 本地待消耗订单数: {pendingList.Count}");
//
//             foreach (var token in pendingList)
//             {
//                 if (!string.IsNullOrEmpty(token))
//                 {
//                     string challenge = GenerateDeveloperChallenge();
//                     ConsumeProduct(token, challenge, null);
//                 }
//             }
//         }
//
//         #endregion
//
//         #region 辅助查询方法
//
//         /// <summary>
//         /// 通过该接口可以判断当前华为账号所在的服务国家/地区是否支持IAP支付
//         /// </summary>
//         private void IsEnvReady(Action<bool> callback)
//         {
//             IsEnvReadyOption option = new IsEnvReadyOption
//             {
//                 applicationID = _config.AppId,
//                 success = res =>
//                 {
//                     LogUtility.Log($"[IAP] IsEnvReady success: returnCode={res.returnCode}");
//                     callback?.Invoke(res.returnCode == 0);
//                 },
//                 fail = res =>
//                 {
//                     LogUtility.LogError($"[IAP] IsEnvReady failed: code={res.code}, data={res.data}");
//                     callback?.Invoke(false);
//                 },
//                 complete = () => { }
//             };
//             QG.IsEnvReady(option);
//         }
//
//         /// <summary>
//         /// 通过该接口可以判断当前设备登录的华为账号及快游戏的RPK版本是否满足沙盒条件
//         /// </summary>
//         public void IsSandboxActivated()
//         {
//             IsSandboxActivatedOption option = new IsSandboxActivatedOption
//             {
//                 applicationID = _config.AppId,
//                 success = res =>
//                 {
//                     LogUtility.Log($"[IAP] IsSandboxActivated: returnCode={res.returnCode}, " +
//                                    $"isSandboxUser={res.isSandboxUser}, isSandboxApk={res.isSandboxApk}");
//                     _isSandboxActivated = res.isSandboxUser;
//                 },
//                 fail = res =>
//                 {
//                     LogUtility.Log($"[IAP] IsSandboxActivated failed: code={res.code}");
//                     _isSandboxActivated = false;
//                 },
//                 complete = () => { }
//             };
//             QG.IsSandboxActivated(option);
//         }
//
//         /// <summary>
//         /// 获取控制台对应的商品信息
//         /// </summary>
//         private void GetObtainProductInfo()
//         {
//             // 按类型分别查询
//             if (_config.ProductIds.ContainsKey(0))
//                 ObtainProductInfo(0); // 消耗型
//             if (_config.ProductIds.ContainsKey(1))
//                 ObtainProductInfo(1); // 非消耗型
//             if (_config.ProductIds.ContainsKey(2))
//                 ObtainProductInfo(2); // 订阅型
//         }
//
//         /// <summary>
//         /// 查询在AGC控制台配置的商品详情
//         /// </summary>
//         public void ObtainProductInfo(int priceType)
//         {
//             if (!_config.ProductIds.ContainsKey(priceType))
//             {
//                 return;
//             }
//
//             List<string> productIds = new List<string>(_config.ProductIds[priceType]);
//             if (productIds.Count == 0)
//             {
//                 return;
//             }
//
//             ObtainProductInfoOption option = new ObtainProductInfoOption
//             {
//                 applicationID = _config.AppId,
//                 priceType = priceType,
//                 productIds = productIds,
//                 success = res =>
//                 {
//                     LogUtility.Log(
//                         $"[IAP] ObtainProductInfo({priceType}) success: returnCode={res.returnCode}, count={res.productInfoList?.Count ?? 0}");
//
//                     if (res.productInfoList != null)
//                     {
//                         foreach (var info in res.productInfoList)
//                         {
//                             // 缓存商品信息
//                             _productInfoCache[info.productId] = info;
//                             LogUtility.Log($"[IAP] 商品: {info.productId}, 名称: {info.productName}, 价格: {info.price}");
//                         }
//                     }
//                 },
//                 fail = res =>
//                 {
//                     LogUtility.LogError(
//                         $"[IAP] ObtainProductInfo({priceType}) failed: code={res.code}, data={res.data}");
//                 },
//                 complete = () => { }
//             };
//
//             QG.ObtainProductInfo(option);
//         }
//
//         /// <summary>
//         /// 查询用户已购买的商品数据
//         /// 消耗型: 返回已购未消耗的商品
//         /// 非消耗型: 返回所有已购买的商品
//         /// 订阅型: 返回正生效的订阅
//         /// </summary>
//         public void ObtainOwnedPurchases(int priceType, Action<ObtainOwnedPurchasesSuccessResult> callback)
//         {
//             ObtainOwnedPurchasesOption option = new ObtainOwnedPurchasesOption
//             {
//                 applicationID = _config.AppId,
//                 priceType = priceType,
//                 publicKey = _config.PublicKey,
//                 success = res =>
//                 {
//                     LogUtility.Log($"[IAP] ObtainOwnedPurchases({priceType}) success: returnCode={res.returnCode}, " +
//                                    $"itemCount={res.itemList?.Count ?? 0}, dataCount={res.inAppPurchaseDataList?.Count ?? 0}");
//                     callback?.Invoke(res);
//                 },
//                 fail = res =>
//                 {
//                     LogUtility.LogError(
//                         $"[IAP] ObtainOwnedPurchases({priceType}) failed: code={res.code}, data={res.data}");
//                     callback?.Invoke(null);
//                 },
//                 complete = () => { }
//             };
//             QG.ObtainOwnedPurchases(option);
//         }
//
//         /// <summary>
//         /// 检查非消耗型商品是否已拥有
//         /// </summary>
//         private void CheckIfAlreadyOwned(string productId, Action<bool> callback)
//         {
//             ObtainOwnedPurchases(1, (res) =>
//             {
//                 bool isOwned = false;
//                 if (res != null && res.inAppPurchaseDataList != null)
//                 {
//                     foreach (var dataStr in res.inAppPurchaseDataList)
//                     {
//                         var data = JsonUtility.FromJson<InAppPurchaseData>(dataStr);
//                         if (data != null && data.productId == productId)
//                         {
//                             isOwned = true;
//                             break;
//                         }
//                     }
//                 }
//
//                 callback?.Invoke(isOwned);
//             });
//         }
//
//         /// <summary>
//         /// 恢复购买（永久会员等非消耗型商品）
//         /// </summary>
//         public void RestorePurchases(Action<List<string>> callback)
//         {
//             ObtainOwnedPurchases(1, (res) =>
//             {
//                 List<string> ownedProducts = new List<string>();
//                 if (res != null && res.inAppPurchaseDataList != null)
//                 {
//                     foreach (var dataStr in res.inAppPurchaseDataList)
//                     {
//                         var data = JsonUtility.FromJson<InAppPurchaseData>(dataStr);
//                         if (data != null)
//                         {
//                             ownedProducts.Add(data.productId);
//                         }
//                     }
//                 }
//
//                 LogUtility.Log($"[IAP] 恢复购买完成，拥有 {ownedProducts.Count} 个非消耗型商品");
//                 callback?.Invoke(ownedProducts);
//             });
//         }
//
//         /// <summary>
//         /// 查询消耗型商品的历史消耗记录
//         /// </summary>
//         public void ObtainOwnedPurchaseRecord(int priceType, Action<ObtainOwnedPurchaseRecordSuccessResult> callback)
//         {
//             ObtainOwnedPurchaseRecordOption option = new ObtainOwnedPurchaseRecordOption
//             {
//                 applicationID = _config.AppId,
//                 priceType = priceType,
//                 publicKey = _config.PublicKey,
//                 success = res =>
//                 {
//                     LogUtility.Log(
//                         $"[IAP] ObtainOwnedPurchaseRecord({priceType}) success: returnCode={res.returnCode}");
//                     callback?.Invoke(res);
//                 },
//                 fail = res =>
//                 {
//                     LogUtility.LogError($"[IAP] ObtainOwnedPurchaseRecord({priceType}) failed: code={res.code}");
//                     callback?.Invoke(null);
//                 },
//                 complete = () => { }
//             };
//             QG.ObtainOwnedPurchaseRecord(option);
//         }
//
//         /// <summary>
//         /// 跳转至华为应用内支付的订阅管理页
//         /// </summary>
//         /// <param name="type">2:管理订阅页 3:编辑订阅页</param>
//         /// <param name="subscribeProductId">已订阅的商品ID(仅type=3时需要)</param>
//         public void StartIapActivity(int type, string subscribeProductId = "")
//         {
//             StartIapActivityOption option = new StartIapActivityOption
//             {
//                 applicationID = _config.AppId,
//                 type = type,
//                 subscribeProductId = subscribeProductId,
//                 success = () => { LogUtility.Log("[IAP] StartIapActivity success"); },
//                 fail = res => { LogUtility.LogError($"[IAP] StartIapActivity failed: code={res.code}"); },
//                 complete = () => { }
//             };
//             QG.StartIapActivity(option);
//         }
//
//         #endregion
//
//         #region 工具方法
//
//         private string ConvertListToString<T>(List<T> list)
//         {
//             if (list == null || list.Count == 0)
//             {
//                 return "[]";
//             }
//
//             string result = "[";
//             foreach (var item in list)
//             {
//                 if (item is string)
//                 {
//                     result += "\"" + item + "\",";
//                 }
//                 else
//                 {
//                     result += JsonUtility.ToJson(item) + ",";
//                 }
//             }
//
//             result = result.TrimEnd(',') + "]";
//             return result;
//         }
//
//         #endregion
//
//         #endregion
//     }
// }