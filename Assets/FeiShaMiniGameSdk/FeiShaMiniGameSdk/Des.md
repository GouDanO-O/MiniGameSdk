# 华为小游戏接入流程

1.隐私政策,需要将 **PrivacyScene.unity** 场景作为首场景,如果有自己的隐私协议的话,那么就参照**PrivacyPanel**中的流程进行处理,**因为sdk中是按照事件来处理回调的,所以要保证PrivacyPanel的事件订阅要在初始化之前****



2.初始化

`MiniGameSdkManager.Instance.InitAsync("114738035","com.game.tgsnn.rg.huawei","1.0.0");`

//第一个参数:AppId  第二个参数:包名 第三个参数:Appversion

**请注意,SDK初始化和登录完成后,会切换场景,请根据所需来订阅下面这个事件进行处理**

```
GlobalEvents.On<string>(SdkEventNames.SdkCompleteInitOver, (data) => {});
```

3.插屏:

`MiniGameSdkManager.Instance.ShowInterstitialAd();`

4.激励视频:

```
MiniGameSdkManager.Instance.ShowRewardedAd((canGetReward) =>
{
    if (canGetReward)
    {
        LogUtility.Log("获取到了激励视频奖励");
    }
    else
    {
        LogUtility.Log("获取激励视频奖励失败");
    }
});
```

5.添加桌面:

`MiniGameSdkManager.Instance.AddToShortCut();`