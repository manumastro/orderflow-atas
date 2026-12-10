<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IMarketDepth.html, scaricata il 2026-11-12 -->

# Interface IMarketDepth

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a market depth entry.

```
public interface IMarketDepth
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

## Remarks

 This interface exists only to implement generic DomManager because it could be used with old and new MarketData classes.

## Properties

### IsAsk

 Gets a value indicating whether the market depth entry represents an ask (sell) order.

```
bool IsAsk { get; }
```

#### Property Value

**bool**

### IsBid

 Gets a value indicating whether the market depth entry represents a bid (buy) order.

```
bool IsBid { get; }
```

#### Property Value

**bool**

### Price

 Gets or sets the price of the market depth entry.

```
decimal Price { get; set; }
```

#### Property Value

**decimal**

### Time

 Gets or sets the date and time of the market depth entry.

```
DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Type

 Gets or sets the type of the market depth entry.
This property is used to distinguish different types of orders or market depth information.

```
int Type { get; set; }
```

#### Property Value

**int**

### Volume

 Gets or sets the volume of the market depth entry.

```
decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### Clone()

 Creates a new instance of the [IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md) interface that is a copy of the current instance.

```
IMarketDepth Clone()
```

#### Returns

**[IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md)**

 A new instance that is a copy of the current instance.
