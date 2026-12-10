<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ICandlesDataProvider.html, scaricata il 2026-11-12 -->

# Interface ICandlesDataProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides indicators with candle series of other timeframes and/or other instruments,
with history and live updates.

Candle series are a scarce resource: each live series costs a history download and a live
tick pipeline. Subscribe to what the indicator analyzes and dispose subscriptions that are
no longer needed; the host disposes everything left when the indicator detaches.

Added in ATAS 8.0.15.

```
public interface ICandlesDataProvider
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

 False when the host cannot serve candle series at all.

```
bool IsAvailable { get; }
```

#### Property Value

**bool**

## Methods

### GetCandlesAsync(CandleSeriesRequest, CancellationToken)

 One-shot history request without a live subscription — nothing to dispose.
Intended for one-off fetches such as scans or correlation snapshots. Concurrent
calls per indicator are limited and queue; for a live series use
[SubscribeCandles(CandleSeriesRequest)](ATAS.Indicators.ICandlesDataProvider.md#ATAS_Indicators_ICandlesDataProvider_SubscribeCandles_ATAS_Indicators_CandleSeriesRequest_).

```
Task> GetCandlesAsync(CandleSeriesRequest request, CancellationToken cancellationToken = default)
```

#### Parameters

**`request` [CandleSeriesRequest](ATAS.Indicators.CandleSeriesRequest.md)**

**`cancellationToken` CancellationToken**

#### Returns

**Task>**

#### Exceptions

**ArgumentException**

 The requested instrument cannot be resolved.

### SubscribeCandles(CandleSeriesRequest)

 Starts a live candle series: loads history, then keeps building candles from live data.
Dispose the returned subscription to release it. History-load failures fault the
subscription's [Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded) task.

```
ICandleSeriesSubscription SubscribeCandles(CandleSeriesRequest request)
```

#### Parameters

**`request` [CandleSeriesRequest](ATAS.Indicators.CandleSeriesRequest.md)**

#### Returns

**[ICandleSeriesSubscription](ATAS.Indicators.ICandleSeriesSubscription.md)**

#### Exceptions

**ArgumentException**

 The requested instrument cannot be resolved.

**NotSupportedException**

 The requested timeframe is not supported by the host.

**InvalidOperationException**

 The per-indicator series limit is exceeded, the timeframe is not available on the current tariff, or the indicator is detached.
