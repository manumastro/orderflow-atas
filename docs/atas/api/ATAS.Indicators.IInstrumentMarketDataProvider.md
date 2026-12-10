<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IInstrumentMarketDataProvider.html, scaricata il 2026-11-12 -->

# Interface IInstrumentMarketDataProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides indicators with live market data (trades, best bid/ask, order book) of other
instruments, with the same lifecycle guarantees as the candle series API: subscriptions
are disposable, and everything an indicator leaves behind is released when it detaches
from the chart.

Added in ATAS 8.0.15.

```
public interface IInstrumentMarketDataProvider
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

### IsAvailable

 False when the host cannot serve market-data subscriptions at all.

```
bool IsAvailable { get; }
```

#### Property Value

**bool**

## Methods

### SubscribeMarketData(MarketDataSubscriptionRequest)

 Starts a live market-data subscription. Dispose the returned handle to release it.

```
IMarketDataSubscription SubscribeMarketData(MarketDataSubscriptionRequest request)
```

#### Parameters

**`request` [MarketDataSubscriptionRequest](ATAS.Indicators.MarketDataSubscriptionRequest.md)**

#### Returns

**[IMarketDataSubscription](ATAS.Indicators.IMarketDataSubscription.md)**

#### Exceptions

**ArgumentException**

 The requested instrument cannot be resolved.

**InvalidOperationException**

 The per-indicator limit is exceeded, the indicator is detached, or a tariff wall blocks the request.
