<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IOptionsDataProvider.html, scaricata il 2026-11-12 -->

# Interface IOptionsDataProvider

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides indicators with access to options data (series, chains and live quotes)
whose underlying is the chart's security.

The data source is the connector of the chart's selected portfolio when it supports
options; otherwise any connected options-capable connector that resolves the chart's
instrument (see [IsAvailable](ATAS.Indicators.IOptionsDataProvider.md#ATAS_Indicators_IOptionsDataProvider_IsAvailable)). Quote updates are delivered on
data-processing threads - use
[DoActionInGuiThread(Action)](ATAS.Indicators.IIndicatorDataProvider.md#ATAS_Indicators_IIndicatorDataProvider_DoActionInGuiThread_System_Action_) for any UI work.

Options data is real-time only: an indicator accumulates it from the moment of
subscription, there is no historical options data for past bars.

Added in ATAS 8.0.15.

```
public interface IOptionsDataProvider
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

 True when an options-capable connector is resolved for the chart's instrument
(the selected portfolio's connector, or any connected one that knows the instrument)
and the feature is available for the current account.
When false, requests return empty results.

```
bool IsAvailable { get; }
```

#### Property Value

**bool**

## Methods

### GetOptionSeriesAsync(CancellationToken)

 Gets the option series (expirations) whose underlying is the chart's security.

```
Task> GetOptionSeriesAsync(CancellationToken cancellationToken = default)
```

#### Parameters

**`cancellationToken` CancellationToken**

#### Returns

**Task>**

### GetOptionsAsync(OptionSeries, CancellationToken)

 Gets the option chain (one [Security](ATAS.DataFeedsCore.Security.md) per strike and right) of the specified series.

```
Task> GetOptionsAsync(OptionSeries series, CancellationToken cancellationToken = default)
```

#### Parameters

**`series` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

**`cancellationToken` CancellationToken**

#### Returns

**Task>**

### SubscribeToOption(Security)

 Subscribes to the option's quotes (best bid/ask, last, open interest, day volume).
Dispose the returned handle to unsubscribe. The number of simultaneously subscribed
options per indicator is limited - subscribe only to the strikes you analyze.

```
IOptionQuoteSubscription SubscribeToOption(Security option)
```

#### Parameters

**`option` [Security](ATAS.DataFeedsCore.Security.md)**

#### Returns

**[IOptionQuoteSubscription](ATAS.Indicators.IOptionQuoteSubscription.md)**

#### Exceptions

**InvalidOperationException**

 The subscription limit is exceeded.
