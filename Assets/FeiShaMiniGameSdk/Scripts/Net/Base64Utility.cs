using System;
using System.Text;

namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// Base64编码工具类
    /// </summary>
    public static class Base64Utility
    {
        /// <summary>
        /// 将字节数组编码为Base64字符串
        /// </summary>
        public static string EncodeBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;
            
            return Convert.ToBase64String(bytes);
        }
        
        /// <summary>
        /// 将字符串编码为Base64
        /// </summary>
        public static string EncodeString(string str)
        {
            if (string.IsNullOrEmpty(str))
                return string.Empty;
            
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            return Convert.ToBase64String(bytes);
        }
        
        /// <summary>
        /// 将Base64字符串解码为字节数组
        /// </summary>
        public static byte[] DecodeToBytes(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return Array.Empty<byte>();
            
            try
            {
                return Convert.FromBase64String(base64String);
            }
            catch (Exception e)
            {
                LogUtility.LogError($"Base64解码失败: {e.Message}");
                return Array.Empty<byte>();
            }
        }
        
        /// <summary>
        /// 将Base64字符串解码为普通字符串
        /// </summary>
        public static string DecodeToString(string base64String)
        {
            byte[] bytes = DecodeToBytes(base64String);
            if (bytes.Length == 0)
                return string.Empty;
            
            return Encoding.UTF8.GetString(bytes);
        }
    }
}