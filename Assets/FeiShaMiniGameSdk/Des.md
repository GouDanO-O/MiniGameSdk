# 华为小游戏接入流程

1.隐私政策,需要将 **PrivacyScene.unity** 场景作为首场景,如果有自己的隐私协议的话,那么就参照**PrivacyPanel**中的流程进行处理,**因为sdk中是按照事件来处理回调的,所以要保证PrivacyPanel的事件订阅要在初始化之前****

2.**初始化**

在PrivacyPanel.cs类中自动调用,只需要根据游戏去进行替换参数

`MiniGameSdkManager.Instance.InitAsync("114738035","com.game.tgsnn.rg.huawei","1.0.0");`

//第一个参数:AppId  第二个参数:包名 第三个参数:Appversion

**请注意,SDK初始化和登录完成后,会切换场景,请根据所需来订阅下面这个事件进行处理**

```
GlobalEvents.On<string>(SdkEventNames.SdkCompleteInitOver, (data) => {});
```

3.**IAP**

​	3.1 将游戏中带有的内购商品整理发出来,需要配合加到华为后台去创建对应的内购商品,并且按照如下类型进行分类

​		0=>消耗品类型(如可重复购买类道具,如钻石,复活币等道具)

​		1=>非消耗品类型(会员)

​		2=>订阅制类型(月卡)

​	3.2 创建完成后,会给回一份商品对应的商品ID,需要将这些商品写入游戏中或配置中进行对应道具的绑定

​	3.3 当点击购买道具时,调用如下方法,同时该方法也能进行查询商品是否购买,例如订阅制和会员,如果已经购买那么purchaseIsSuccess==true则代表已经购买了该商品,否则代表未购买 

```
MiniGameSdkManager.PurchasingIap("ProductId", (purchaseIsSuccess) =>
{
    if (purchaseIsSuccess)
    {
        LogUtility.Log("购买成功,下发奖励");
    }
    else
    {
        LogUtility.Log("购买失败");
    }
});
//第一个参数传入对应的商品ID,第二个参数是购买回调
```

​	3.4 SDK暂不提供本地购买的道具的剩余数量存储,需要自行处理

​	3.5 在游戏开始时需要订阅如下事件

```
	//用来进行补单,防止用户购买了,但是未下发奖励  
	GlobalEvents.On(SdkEventNames.GetAllReconsumeErrorOrders, (string productIds) =>
            {
                LogUtility.Log("补单成功,根据商品ID去下发对应的奖励");
            });
```

​	3.6 正式进入游戏时调用,用来获取所有补单成功的订单号列表,防止有订单用户购买了,但是没下发奖励

```
 // 会在sdk初始化的时候触发
 // 获取所有补单成功消耗的订单,回参为List<string>，string为商品ID,如果回参为null,则代表IAP未初始化完成或失败,需要延迟调用或重新初始化
 // 如果list的长度为0，表示没有补单成功的订单,否则需要遍历list，根据对应的商品ID去发放对应商品的奖励 
MiniGameSdkManager.GetReconsumeErrorOrders();
```

​	3.7 示例流程

```
//例如可以有这样一个商品A,商品ID为CommodityA,当玩家点击了商品A的购买按钮
MiniGameSdkManager.PurchasingIap("CommodityA", (purchaseIsSuccess) =>
{
    if (purchaseIsSuccess)
    {
        LogUtility.Log("购买成功,下发奖励");
    }
    else
    {
        LogUtility.Log("购买失败");
    }
});

//如果购买失败,那么就会进入补单流程,必须订阅如下事件才会触发购买失败的补单流程
	GlobalEvents.On(SdkEventNames.GetAllReconsumeErrorOrders, (string productIds) =>
            {
                LogUtility.Log("补单成功,根据商品ID去下发对应的奖励");
            });

//如果玩家支付了商品A,但是购买失败,并且玩家退出了游戏,那么下一次进入就会触发补单流程
//正式进入游戏后(sdk初始化和登录完成后),调用如下接口
//如果回参为null,则代表IAP未初始化完成或失败,需要延迟调用或重新初始化
        List<string> errorOrders = MiniGameSdkManager.GetReconsumeErrorOrders();
        if(errorOrders!=null){
        	for (int i = 0; i < errorOrders.Count; i++)
            {
                if (errorOrders[i] == "CommodityA")
                {
                    LogUtility.Log("进行补单的奖励下发");
                }
            }
        }  
```

4.**IAA**

​	4.1插屏:

​	`MiniGameSdkManager.Instance.ShowInterstitialAd();`

​	4.2 激励视频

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
5.**添加桌面**:

`MiniGameSdkManager.Instance.AddToShortCut();`

6.打包相关的步骤可以参照https://gitee.com/petal-gaming-services/UnityToQuickGame/blob/main/doc/%E7%AC%AC%E4%BA%8C%E6%AD%A5-%E5%8F%91%E5%B8%83WebGL%E9%A1%B9%E7%9B%AE.md如下链接

7.生成RPK的签名证书用压缩包中提供的签名证书
