using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Core.FeiShaMiniGameSdk.Net
{
    /// <summary>
    /// 重试配置
    /// </summary>
    public class RetryOptions
    {
        /// <summary>
        /// 每次请求的超时时间（秒），默认3
        /// </summary>
        public int Timeout { get; set; } = 3;
        
        /// <summary>
        /// 最大尝试次数（含首发），默认3
        /// </summary>
        public int MaxRetry { get; set; } = 3;
    }
    
    /// <summary>
    /// 网络管理器（纯回调方式，兼容WebGL）
    /// </summary>
    public class NetManager
    {
        private static NetManager _instance;
        
        public static NetManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new NetManager();
                }
                return _instance;
            }
        }
        
        #region API URLs
        
        private readonly string _initAdUrl = "https://nk.olalay.cn:22001/optv2.php?act=login";
        private readonly string _reportAdUrl = "https://nk.olalay.cn:22001/rptv2.php?act=udata";
        private readonly string _reportGameStatusUrl = "https://nk.olalay.cn:22001/rptv2.php?act=action";
        
        private readonly string _iapDeliveryUrl = "https://nk.olalay.cn:22001/verify.php";
        private readonly string _iapCheckOrderUrl = "https://nk.olalay.cn:22001/check.php";
        private readonly string _iapQueryOwnedUrl = "https://nk.olalay.cn:22001/iap.php?act=query_owned";
        
        #endregion
        
        #region 登录请求
        
        /// <summary>
        /// 发送登录请求（带超时和重试）
        /// </summary>
        public void ConnectWithBackLogin(string platformData, Action<string> onSuccess, Action<string> onFail = null)
        {
            var options = new RetryOptions { Timeout = 3, MaxRetry = 3 };
            
            RequestWithRetry(
                _initAdUrl,
                platformData,
                MiniGameSdkManager.CurrentPlatform,
                options,
                1,  // 当前尝试次数
                (responseJson) =>
                {
                    LogUtility.Log($"----后台登录回传-------: {responseJson}");
                    onSuccess?.Invoke(responseJson);
                },
                onFail
            );
        }
        
        /// <summary>
        /// 带重试的请求（递归实现）
        /// </summary>
        private void RequestWithRetry(
            string url,
            string data,
            EMiniGamePlatformType platformType,
            RetryOptions options,
            int currentAttempt,
            Action<string> onSuccess,
            Action<string> onFail)
        {
            NewPostRawWithTimeout(url, data, platformType, options.Timeout,
                // 成功
                onSuccess,
                // 失败
                (error) =>
                {
                    bool canRetry = currentAttempt < options.MaxRetry;
                    LogUtility.LogError($"第 {currentAttempt} 次失败 ({error}){(canRetry ? "，准备重试" : "")}");
                    
                    if (canRetry)
                    {
                        // 递归重试
                        RequestWithRetry(url, data, platformType, options, currentAttempt + 1, onSuccess, onFail);
                    }
                    else
                    {
                        onFail?.Invoke(error);
                    }
                }
            );
        }
        
        private void RequestWithRetryWithoutEncrypt(
            string url,
            string data,
            EMiniGamePlatformType platformType,
            RetryOptions options,
            int currentAttempt,
            Action<string> onSuccess,
            Action<string> onFail)
        {
            NewPostRawWithTimeout(url, data, platformType, options.Timeout,
                // 成功
                onSuccess,
                // 失败
                (error) =>
                {
                    bool canRetry = currentAttempt < options.MaxRetry;
                    LogUtility.LogError($"第 {currentAttempt} 次失败 ({error}){(canRetry ? "，准备重试" : "")}");
                    
                    if (canRetry)
                    {
                        // 递归重试
                        RequestWithRetry(url, data, platformType, options, currentAttempt + 1, onSuccess, onFail);
                    }
                    else
                    {
                        onFail?.Invoke(error);
                    }
                }
            );
        }
        
        /// <summary>
        /// 带超时的加密POST请求
        /// </summary>
        private void NewPostRawWithTimeoutWithoutEncrypt(
            string url,
            string data,
            EMiniGamePlatformType platformType,
            int timeoutSeconds,
            Action<string> onSuccess,
            Action<string> onFail)
        {
            //string aimData = RC4Utility.Encrypt(data);
            
            string finalData;
            if (platformType == EMiniGamePlatformType.TikTok)
            {
                finalData = $"{{\"data\":\"{data}\"}}";
            }
            else
            {
                finalData = $"\"{data}\"";
            }
            
            // 创建请求
            UnityWebRequest request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = Encoding.UTF8.GetBytes(finalData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = timeoutSeconds;  // 设置超时
            
            var operation = request.SendWebRequest();
            
            operation.completed += (op) =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    string text = request.downloadHandler.text;
                    request.Dispose();
                    
                    try
                    {
                        string aimText;
                        if (platformType == EMiniGamePlatformType.TikTok)
                        {
                            var response = JsonUtility.FromJson<TiktokResponseWrapper>(text);
                            aimText = RC4Utility.Decrypt(response.data);
                        }
                        else
                        {
                            text = text.Trim().Trim('"');
                            aimText = RC4Utility.Decrypt(text);
                        }
                        onSuccess?.Invoke(aimText);
                    }
                    catch (Exception error)
                    {
                        LogUtility.LogError($"---->解密错误: {error.Message}");
                        try
                        {
                            string aimText = RC4Utility.Decrypt(text.Trim().Trim('"'));
                            onSuccess?.Invoke(aimText);
                        }
                        catch
                        {
                            onFail?.Invoke(error.Message);
                        }
                    }
                }
                else
                {
                    string error = request.error;
                    request.Dispose();
                    onFail?.Invoke(error);
                }
            };
        }
        
        private void NewPostRawWithTimeout(
            string url,
            string data,
            EMiniGamePlatformType platformType,
            int timeoutSeconds,
            Action<string> onSuccess,
            Action<string> onFail)
        {
            string aimData = RC4Utility.Encrypt(data);
            
            string finalData;
            if (platformType == EMiniGamePlatformType.TikTok)
            {
                finalData = $"{{\"data\":\"{aimData}\"}}";
            }
            else
            {
                finalData = $"\"{aimData}\"";
            }
            
            // 创建请求
            UnityWebRequest request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = Encoding.UTF8.GetBytes(finalData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = timeoutSeconds;  // 设置超时
            
            var operation = request.SendWebRequest();
            
            operation.completed += (op) =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    string text = request.downloadHandler.text;
                    request.Dispose();
                    
                    try
                    {
                        string aimText;
                        if (platformType == EMiniGamePlatformType.TikTok)
                        {
                            var response = JsonUtility.FromJson<TiktokResponseWrapper>(text);
                            aimText = RC4Utility.Decrypt(response.data);
                        }
                        else
                        {
                            text = text.Trim().Trim('"');
                            aimText = RC4Utility.Decrypt(text);
                        }
                        onSuccess?.Invoke(aimText);
                    }
                    catch (Exception error)
                    {
                        LogUtility.LogError($"---->解密错误: {error.Message}");
                        try
                        {
                            string aimText = RC4Utility.Decrypt(text.Trim().Trim('"'));
                            onSuccess?.Invoke(aimText);
                        }
                        catch
                        {
                            onFail?.Invoke(error.Message);
                        }
                    }
                }
                else
                {
                    string error = request.error;
                    request.Dispose();
                    onFail?.Invoke(error);
                }
            };
        }
        
        [Serializable]
        private class TiktokResponseWrapper
        {
            public string data;
        }
        
        #endregion
        
        #region 数据上报
        
        /// <summary>
        /// 上报广告数据
        /// </summary>
        public void ReportAdData(string adId, string adType, EAdCallBackType adCallBackType, string msg)
        {
            try
            {
                var sdkConfig = MiniGameSdkManager.GetSdkConfig();
                
                var reportData = new Dictionary<string, string>
                {
                    { "platform", MiniGameSdkManager.CurrentPlatform.ToString().ToLower() },
                    { "packageName", sdkConfig.PackageName },
                    { "event", adCallBackType.ToString() },
                    { "adType", adType },
                    { "oaid", sdkConfig.OAID },
                    { "playerId", sdkConfig.PlayerId },
                    { "localId", sdkConfig.LocalId },
                    { "appVersion", sdkConfig.AppVersion },
                    { "appid", sdkConfig.AppId },
                    { "msg", msg },
                    { "adID", adId },
                    { "sdkVersion", sdkConfig.SdkVersion }
                };
                
                string jsonData = DictToJson(reportData);
                LogUtility.Log($"上报广告数据: {jsonData}");
                AdHttp.NewPostRaw(_reportAdUrl, jsonData, MiniGameSdkManager.CurrentPlatform, null, null);
            }
            catch (Exception e)
            {
                LogUtility.LogError($"上报广告数据失败: {e.Message}");
            }
        }
        #endregion

        #region IAP

        /// <summary>
        /// 请求服务器验证并发货
        /// 对应流程图步骤 5-8
        /// </summary>
        /// <param name="requestData">包含: productId, priceType, purchaseToken, inAppPurchaseData, inAppDataSignature, playerId</param>
        public void RequestIapDelivery(string requestData, Action<string> onSuccess, Action<string> onFail)
        {
            var options = new RetryOptions { Timeout = 10, MaxRetry = 3 };
            
            RequestWithRetryWithoutEncrypt(
                _iapDeliveryUrl,
                requestData,
                MiniGameSdkManager.CurrentPlatform,
                options,
                1,
                (responseJson) =>
                {
                    LogUtility.Log($"[IAP] 发货响应: {responseJson}");
                    
                    try
                    {
                        var response = JsonUtility.FromJson<IapDeliveryResponse>(responseJson);
                        LogUtility.Log("解析出来的回传数据:"+JsonUtility.ToJson(response));
                        if (response.code == 0)
                        {
                            onSuccess?.Invoke(responseJson);
                        }
                        else
                        {
                            onFail?.Invoke($"code:{response.code}");
                        }
                    }
                    catch (Exception e)
                    {
                        onFail?.Invoke($"parse_error:{e.Message}");
                    }
                },
                onFail
            );
        }
        
        /// <summary>
        /// 查询订单状态
        /// </summary>
        /// <param name="requestData">包含: purchaseToken, playerId</param>
        public void CheckOrderStatus(string requestData, Action<string> onSuccess, Action<string> onFail)
        {
            var options = new RetryOptions { Timeout = 5, MaxRetry = 2 };
            
            RequestWithRetry(
                _iapCheckOrderUrl,
                requestData,
                MiniGameSdkManager.CurrentPlatform,
                options,
                1,
                (responseJson) =>
                {
                    LogUtility.Log($"[IAP] 订单状态查询响应: {responseJson}");
                    onSuccess?.Invoke(responseJson);
                },
                onFail
            );
        }
        
        /// <summary>
        /// 查询玩家已购买的非消耗型商品（用于恢复购买）
        /// </summary>
        public void QueryOwnedProducts(string playerId, Action<string> onSuccess, Action<string> onFail)
        {
            var requestData = new Dictionary<string, string>
            {
                { "playerId", playerId }
            };
            
            var options = new RetryOptions { Timeout = 5, MaxRetry = 2 };
            
            RequestWithRetry(
                _iapQueryOwnedUrl,
                DictToJson(requestData),
                MiniGameSdkManager.CurrentPlatform,
                options,
                1,
                onSuccess,
                onFail
            );
        }
        
        [Serializable]
        public class IapDeliveryResponse
        {
            public int code;        // 0=成功
            public string token; 
        }
        
        [Serializable]
        public class OrderStatusResponse
        {
            public int code;

            public List<ErrorOrderData> datas;
        }
        
        [Serializable]
        public class ErrorOrderData
        {
            public string token;

            public int priceType;

            public string productId;
        }
        
        #endregion
        
        #region 工具方法
        
        private string DictToJson(Dictionary<string, string> dict)
        {
            var pairs = new List<string>();
            foreach (var kvp in dict)
            {
                string value = kvp.Value?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
                pairs.Add($"\"{kvp.Key}\":\"{value}\"");
            }
            return "{" + string.Join(",", pairs) + "}";
        }
        
        #endregion
    }
}