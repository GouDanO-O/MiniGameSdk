#if HuaweiSdk
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HWWASM
{
    public class NetworkCallbackType
    {
        public const string NetworkStatusChange = "NetworkStatusChange";
    }
    
    public class NetworkCallback<T> where T : CallbackBase
    {
        public static readonly Dictionary<string, Action<T>> CallbackDict = new Dictionary<string, Action<T>>();

        public static void AddCallback(Action<T> callback, string type)
        {
            CallbackDict.Add(type, callback);
        }

        public static void OnCallback(string res, string type)
        {
            if (!CallbackDict.ContainsKey(type))
            {
                return;
            }
            Action<T> callback = CallbackDict[type];
            if (callback == null)
            {
                return;
            }
            T ret = JsonUtility.FromJson<T>(res);
            callback.Invoke(ret);
        }

        public static void OffCallback(string type)
        {
            CallbackDict.Remove(type);
        }
    }
}
#endif