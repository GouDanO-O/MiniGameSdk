using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Core.FeiShaMiniGameSdk.Net
{
    public static class AdHttp
    {
        #region 基础请求方法
        
        /// <summary>
        /// 发送HTTP请求
        /// </summary>
        public static void Request(string url, string method, string data, Action<string> onSuccess, Action<string> onFail)
        {
            UnityWebRequest request;
            
            if (method.ToUpper() == "GET")
            {
                request = UnityWebRequest.Get(url);
            }
            else
            {
                request = new UnityWebRequest(url, method.ToUpper());
                if (!string.IsNullOrEmpty(data))
                {
                    byte[] bodyRaw = Encoding.UTF8.GetBytes(data);
                    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                }
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
            }
            
            var operation = request.SendWebRequest();
            
            // 使用completed事件回调，不需要协程
            operation.completed += (op) =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    string responseText = request.downloadHandler.text;
                    request.Dispose();
                    onSuccess?.Invoke(responseText);
                }
                else
                {
                    string error = request.error;
                    LogUtility.LogError($"AdHttp请求失败: {error}");
                    request.Dispose();
                    onFail?.Invoke(error);
                }
            };
        }
        
        #endregion
        
        #region GET请求
        
        public static void Get(string url, Action<string> onSuccess, Action<string> onFail = null)
        {
            Request(url, "GET", null, onSuccess, onFail);
        }
        
        #endregion
        
        #region POST请求
        
        public static void Post(string url, string jsonData, Action<string> onSuccess, Action<string> onFail = null)
        {
            Request(url, "POST", jsonData, onSuccess, onFail);
        }
        
        #endregion
        
        #region 加密POST请求
        
        /// <summary>
        /// 加密POST请求
        /// </summary>
        public static void NewPostRaw(string url, string data, EMiniGamePlatformType platformType, Action<string> onSuccess, Action<string> onFail)
        {
            // 加密数据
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
            
            // 发送请求
            Request(url, "POST", finalData,
                (text) =>
                {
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
                        LogUtility.LogError($"---->NewPost error: {error.Message}");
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
                },
                onFail
            );
        }
        
        [Serializable]
        private class TiktokResponseWrapper
        {
            public string data;
        }
        
        #endregion
    }
}