<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapMboDataSource.html, scaricata il 2026-11-12 -->

# Interface IHeatmapMboDataSource

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Shared, ref-counted MBO source exposed by the active heatmap context.
Subscribing does not imply one provider subscription per callback: the
platform multiplexes all subscriptions over one instrument MBO-core lease.

Added in ATAS 8.0.15.

```
public interface IHeatmapMboDataSource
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

### Current

 Gets the most recently published snapshot, or [Empty](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Empty) before the first one is published.

```
HeatmapMboDataSnapshot Current { get; }
```

#### Property Value

**[HeatmapMboDataSnapshot](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md)**

## Methods

### Subscribe(Action)

 Subscribes `callback` to MBO snapshots. The callback is invoked once synchronously with the
current snapshot, then with every newly published snapshot, on a platform thread rather than on the indicator's
own task. The first subscription starts the instrument's MBO data stream.

```
IHeatmapMboDataSubscription Subscribe(Action callback)
```

#### Parameters

**`callback` Action**

 The method that receives the snapshots; it must be fast and thread-safe.

#### Returns

**[IHeatmapMboDataSubscription](ATAS.Indicators.Heatmap.IHeatmapMboDataSubscription.md)**

 The subscription; dispose it to stop receiving snapshots.

#### Exceptions

**ArgumentNullException**

 `callback` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).
