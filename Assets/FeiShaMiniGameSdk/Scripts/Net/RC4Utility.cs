using System;
using System.Text;

namespace Core.FeiShaMiniGameSdk
{
    /// <summary>
    /// RC4加密解密工具类
    /// </summary>
    public static class RC4Utility
    {
        /// <summary>
        /// 默认加密密钥
        /// </summary>
        public const string KEY = "(Ljava/lang/String;)V";
        
        /// <summary>
        /// RC4加密/解密（对称算法）
        /// </summary>
        /// <param name="data">输入数据</param>
        /// <param name="pwd">密钥</param>
        /// <returns>输出数据</returns>
        public static byte[] RC4(byte[] data, string pwd)
        {
            if (data == null || data.Length == 0 || string.IsNullOrEmpty(pwd))
                return Array.Empty<byte>();
            
            byte[] box = new byte[256];
            byte[] key = new byte[256];
            int pwdLength = pwd.Length;
            int dataLength = data.Length;
            
            // 初始化
            for (int i = 0; i < 256; i++)
            {
                key[i] = (byte)pwd[i % pwdLength];
                box[i] = (byte)i;
            }
            
            // KSA (Key-Scheduling Algorithm)
            int j = 0;
            for (int i = 0; i < 256; i++)
            {
                j = (j + box[i] + key[i]) % 256;
                // Swap
                byte tmp = box[i];
                box[i] = box[j];
                box[j] = tmp;
            }
            
            // PRGA (Pseudo-Random Generation Algorithm)
            byte[] iOutputChar = new byte[dataLength];
            int a = 0;
            j = 0;
            
            for (int i = 0; i < dataLength; i++)
            {
                a = (a + 1) % 256;
                j = (j + box[a]) % 256;
                
                // Swap
                byte tmp = box[a];
                box[a] = box[j];
                box[j] = tmp;
                
                byte k = box[(box[a] + box[j]) % 256];
                iOutputChar[i] = (byte)(data[i] ^ k);
            }
            
            return iOutputChar;
        }
        
        /// <summary>
        /// 字符串转字节数组（按字符编码，非UTF8）
        /// </summary>
        public static byte[] StringToUint8Array(string str)
        {
            if (string.IsNullOrEmpty(str))
                return Array.Empty<byte>();
            
            byte[] uint8Array = new byte[str.Length];
            for (int i = 0; i < str.Length; i++)
            {
                uint8Array[i] = (byte)str[i];
            }
            return uint8Array;
        }
        
        /// <summary>
        /// 字节数组转字符串（按字符解码，非UTF8）
        /// </summary>
        public static string Uint8ArrayToString(byte[] uint8Array)
        {
            if (uint8Array == null || uint8Array.Length == 0)
                return string.Empty;
            
            StringBuilder sb = new StringBuilder(uint8Array.Length);
            for (int i = 0; i < uint8Array.Length; i++)
            {
                sb.Append((char)uint8Array[i]);
            }
            return sb.ToString();
        }
        
        /// <summary>
        /// 加密函数
        /// </summary>
        /// <param name="str">明文字符串</param>
        /// <returns>加密后的Base64字符串</returns>
        public static string Encrypt(string str)
        {
            try
            {
                if (!string.IsNullOrEmpty(str))
                {
                    byte[] bs = RC4(StringToUint8Array(str), KEY);
                    return Base64Utility.EncodeBytes(bs);
                }
            }
            catch (Exception e)
            {
                LogUtility.LogError($"---->encrypt error: {e.Message}");
            }
            return "";
        }
        
        /// <summary>
        /// 解密函数
        /// </summary>
        /// <param name="str">加密的Base64字符串</param>
        /// <returns>解密后的明文</returns>
        public static string Decrypt(string str)
        {
            try
            {
                if (!string.IsNullOrEmpty(str))
                {
                    byte[] bytes = Base64Utility.DecodeToBytes(str);
                    byte[] bs = RC4(bytes, KEY);
                    return Uint8ArrayToString(bs);
                }
            }
            catch (Exception e)
            {
                LogUtility.LogError($"---->decrypt error: {e.Message}");
            }
            return "";
        }
    }
}