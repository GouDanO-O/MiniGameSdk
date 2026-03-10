using System;
using System.Diagnostics;

#if HuaweiSdk
using HWWASM;
#elif WxSdk
using WeChatWASM;
#elif TikTokSdk
using TTSDK;
#endif
using UnityEngine;

namespace Core.FeiShaMiniGameSdk
{

    public static class StorageUtility
    {
        #region 字符串存储

        /// <summary>
        /// 存储字符串数据
        /// </summary>
        public static void SetString(string key, string value)
        {
            try
            {
#if WxSdk
                WX.StorageSetStringSync(key, value);
#elif TikTokSdk
                TT.PlayerPrefs.SetString(key, value);
#else
                PlayerPrefs.SetString(key, value);
                PlayerPrefs.Save();
                LogUtility.Log($"存储字符串: {key} = {value}");
#endif
            }
            catch (Exception e)
            {
                LogUtility.LogError($"存储字符串时出错: {e.Message}");
            }
        }

        /// <summary>
        /// 获取字符串数据
        /// </summary>
        public static string GetString(string key, string defaultValue = "")
        {
            try
            {
#if WxSdk
                return WX.StorageGetStringSync(key,defaultValue);
#elif TikTokSdk
                return TT.PlayerPrefs.GetString(key, defaultValue);
#else
                string value = PlayerPrefs.GetString(key, defaultValue);
                LogUtility.Log($"获取字符串: {key} = {value}");
                return value;
#endif

            }
            catch (Exception e)
            {
                LogUtility.LogError($"获取字符串时出错: {e.Message}");
                return defaultValue;
            }
        }

        #endregion

        #region 整数存储

        /// <summary>
        /// 存储整数数据
        /// </summary>
        public static void SetInt(string key, int value)
        {
            try
            {
#if WxSdk
                WX.StorageSetIntSync(key,value);
#elif TikTokSdk
                TT.PlayerPrefs.SetInt(key, value);
#else
                PlayerPrefs.SetInt(key, value);
                PlayerPrefs.Save();
#endif

            }
            catch (Exception e)
            {
                LogUtility.LogError($"存储整数时出错: {e.Message}");
            }
        }

        /// <summary>
        /// 获取整数数据
        /// </summary>
        public static int GetInt(string key, int defaultValue = 0)
        {
            try
            {
#if WxSdk
                return WX.StorageGetIntSync(key,defaultValue);
#elif TikTokSdk
                UnityEngine.Debug.Log($"获取整数: {TT.PlayerPrefs.GetInt(key)}");
                return TT.PlayerPrefs.GetInt(key);
#else
                return PlayerPrefs.GetInt(key, defaultValue);
#endif
            }
            catch (Exception e)
            {
                LogUtility.LogError($"获取整数时出错: {e.Message}");
                return defaultValue;
            }
        }

        #endregion

        #region 浮点数存储

        /// <summary>
        /// 存储浮点数数据
        /// </summary>
        public static void SetFloat(string key, float value)
        {
            try
            {
#if WxSdk
                WX.StorageSetFloatSync(key,value);
#elif TikTokSdk
                TT.PlayerPrefs.SetFloat(key, value);
#else
                PlayerPrefs.SetFloat(key, value);
                PlayerPrefs.Save();
#endif

            }
            catch (Exception e)
            {
                LogUtility.LogError($"存储浮点数时出错: {e.Message}");
            }
        }

        /// <summary>
        /// 获取浮点数数据
        /// </summary>
        public static float GetFloat(string key, float defaultValue = 0f)
        {
            try
            {
#if WxSdk
                return WX.StorageGetFloatSync(key,defaultValue);
#elif TikTokSdk
                return TT.PlayerPrefs.GetFloat(key, defaultValue);
#else
                return PlayerPrefs.GetFloat(key, defaultValue);
#endif
            }
            catch (Exception e)
            {
                LogUtility.LogError($"获取浮点数时出错: {e.Message}");
                return defaultValue;
            }
        }

        #endregion

        #region 布尔值存储

        /// <summary>
        /// 存储布尔值
        /// </summary>
        public static void SetBool(string key, bool value)
        {
            SetInt(key, value ? 1 : 0);
        }

        /// <summary>
        /// 获取布尔值
        /// </summary>
        public static bool GetBool(string key, bool defaultValue = false)
        {
            return GetInt(key, defaultValue ? 1 : 0) == 1;
        }

        #endregion

        #region 通用操作

        /// <summary>
        /// 检查键是否存在
        /// </summary>
        public static bool HasKey(string key)
        {
            try
            {
                return PlayerPrefs.HasKey(key);
            }
            catch (Exception e)
            {
                LogUtility.LogError($"检查键是否存在时出错: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 删除指定键的数据
        /// </summary>
        public static void Remove(string key)
        {
            try
            {
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                LogUtility.LogError($"删除数据时出错: {e.Message}");
            }
        }

        /// <summary>
        /// 清除所有本地存储数据
        /// </summary>
        public static void Clear()
        {
            try
            {
                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                LogUtility.LogError($"清除所有数据时出错: {e.Message}");
            }
        }

        #endregion

        /// <summary>
        /// 获取或生成本地唯一ID
        /// </summary>
        public static string GetLocalId()
        {
            UnityEngine.Debug.Log("GetLocalId");
            try
            {
                string localId = GetString("LocalId", "");
                if (string.IsNullOrEmpty(localId))
                {
                    localId = Guid.NewGuid().ToString();
                    SetString("LocalId", localId);
                }
                return localId;
            }
            catch (Exception e)
            {

                LogUtility.LogError($"GetLocalId error:{e}");
                return null;

            }

        }

        public static int GetOpenCount()
        {

            UnityEngine.Debug.Log("GetOpenCount");

            try
            {
                UnityEngine.Debug.Log("GetOpenCount1");
                int openCount = GetInt("OpenCount", 0);
                UnityEngine.Debug.Log("GetOpenCount2");

                openCount++;
                UnityEngine.Debug.Log("GetOpenCount3");

                SetInt("OpenCount", openCount);
                UnityEngine.Debug.Log("GetOpenCount4");

                return openCount - 1;
            }
            catch (Exception e)
            {

                LogUtility.LogError($"GetLocalId error:{e}");
                return 0;
            }
        }

    }
}