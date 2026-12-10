<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IMarketDepthInfoProvider.html, scaricata il 2026-11-12 -->

# Interface IMarketDepthInfoProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for providing market depth information.

```
public interface IMarketDepthInfoProvider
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

### CumulativeDomAsks

 Gets the cumulative sum of the ask volumes in the DOM (Depth of Market).

```
decimal CumulativeDomAsks { get; }
```

#### Property Value

**decimal**

### CumulativeDomBids

 Gets the cumulative sum of the bid volumes in the DOM (Depth of Market).

```
decimal CumulativeDomBids { get; }
```

#### Property Value

**decimal**

## Methods

### GetMarketDepthSnapshot()

 Gets a snapshot of the market depth data at the moment of request.

```
IEnumerable GetMarketDepthSnapshot()
```

#### Returns

**IEnumerable**

 An enumerable collection of [MarketDataArg](ATAS.Indicators.MarketDataArg.md) representing the market depth.
