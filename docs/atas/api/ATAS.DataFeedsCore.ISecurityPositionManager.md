<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ISecurityPositionManager.html, scaricata il 2026-11-12 -->

# Interface ISecurityPositionManager

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Maintains one [Position](ATAS.DataFeedsCore.Position.md) of a connector: applies position values received from the server,
own trades and market prices, and reports whether the position changed.

```
public interface ISecurityPositionManager
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### IsPositionInitialized

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) after the first [Update(decimal?, decimal?, decimal?, decimal?, decimal?, decimal?, RiskInfo?)](ATAS.DataFeedsCore.ISecurityPositionManager.md#ATAS_DataFeedsCore_ISecurityPositionManager_Update_System_Nullable_System_Decimal__System_Nullable_System_Decimal__System_Nullable_System_Decimal__System_Nullable_System_Decimal__System_Nullable_System_Decimal__System_Nullable_System_Decimal__ATAS_DataFeedsCore_RiskInfo_) call; trades can be processed only after that.

```
bool IsPositionInitialized { get; }
```

#### Property Value

**bool**

### Position

 The position maintained by the manager.

```
Position Position { get; }
```

#### Property Value

**[Position](ATAS.DataFeedsCore.Position.md)**

## Methods

### Clear()

 Resets the locally calculated position values and the accumulated trades.

```
void Clear()
```

### GetIsChanged()

 Checks whether the average price or volume changed since the previous call and remembers the current values.

```
bool GetIsChanged()
```

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the average price or volume differs from the previous call.

### GetIsNeedSubscribeLevel1()

 Checks whether the connector should subscribe to best prices of the position security to calculate open PnL.

```
bool GetIsNeedSubscribeLevel1()
```

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) once, the first time a subscription is needed; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) afterwards.

### Process(MyTrade)

 Applies an own trade of the position.

```
bool Process(MyTrade trade)
```

#### Parameters

**`trade` [MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 Trade of the position security and portfolio.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the position changed.

### Process(Order)

 Applies an order of the position.

```
bool Process(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 Order of the position security and portfolio.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the position changed.

### SetAveragePrice(decimal)

 Sets the average price of the position manually.

```
void SetAveragePrice(decimal avgPrice)
```

#### Parameters

**`avgPrice` decimal**

 New average price.

### Update(decimal?, decimal?, decimal?, decimal?, decimal?, decimal?, RiskInfo?)

 Applies position values received from the server; a [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) argument means the value was not received.

```
bool Update(decimal? volume = null, decimal? averagePrice = null, decimal? openedPnL = null, decimal? closedPnL = null, decimal? commission = null, decimal? openVolume = null, RiskInfo? risk = null)
```

#### Parameters

**`volume` decimal?**

 Position volume in lots: positive for long, negative for short.

**`averagePrice` decimal?**

 Average entry price.

**`openedPnL` decimal?**

 Open (unrealized) PnL in money.

**`closedPnL` decimal?**

 Closed (realized) PnL in money.

**`commission` decimal?**

 Commission in money.

**`openVolume` decimal?**

 Volume of the position at the start of the trading day, in lots.

**`risk` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

 Risk parameters of the position.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the position changed; always [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for the first call.

### UpdateAveragePriceByTrades()

 Recalculates the average price from the accumulated trades.

```
bool UpdateAveragePriceByTrades()
```

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the average price or its [AveragePriceValueType](ATAS.DataFeedsCore.Position.md#ATAS_DataFeedsCore_Position_AveragePriceValueType) changed.

### UpdateOpenPnL(Security, MarketDataType, decimal)

 Recalculates the open PnL from a new best price of the position security.

```
bool UpdateOpenPnL(Security security, MarketDataType type, decimal price)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 Security the price belongs to.

**`type` [MarketDataType](ATAS.DataFeedsCore.MarketDataType.md)**

 Price side: [Bid](ATAS.DataFeedsCore.MarketDataType.md#ATAS_DataFeedsCore_MarketDataType_Bid) is used for a long position, [Ask](ATAS.DataFeedsCore.MarketDataType.md#ATAS_DataFeedsCore_MarketDataType_Ask) for a short one.

**`price` decimal**

 Best price.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the open PnL changed.
