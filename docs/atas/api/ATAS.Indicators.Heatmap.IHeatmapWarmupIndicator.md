<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.html, scaricata il 2026-11-12 -->

# Interface IHeatmapWarmupIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: build the indicator's history before the live data starts. Implement it when the
indicator must show values for the period already loaded in the heatmap, not only from the moment it was added.

Added in ATAS 8.0.15.

```
public interface IHeatmapWarmupIndicator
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

## Methods

### WarmUpAsync(HeatmapIndicatorWarmupRequest, IHeatmapIndicatorDataSources, CancellationToken)

 Calculates the indicator over the historical range described by `request`, reading the
history from `dataSources`. Called on the instance's own task, serialised with the other
callbacks: when the instance is added to the heatmap, after the instrument changes, and after
[RequestReWarmAsync(string, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorRuntime_RequestReWarmAsync_System_String_System_Threading_CancellationToken_).

The `cancellationToken` fires after a longer timeout than for the other callbacks
(30 seconds instead of 2), and also when live ticks or profiles arrive for the instance while the warm-up
is running: live data takes priority over the history pass. A warm-up still queued when live data arrives
is skipped.

```
ValueTask WarmUpAsync(HeatmapIndicatorWarmupRequest request, IHeatmapIndicatorDataSources dataSources, CancellationToken cancellationToken)
```

#### Parameters

**`request` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

 The historical time range to warm up from. When [IsFallbackRange](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_IsFallbackRange)
is [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool), the range is a provisional look-back window; see [HeatmapIndicatorFallbackReWarmGuard](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md).

**`dataSources` [IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md)**

 Sources of historical trades and market profiles for this call. Do not keep them, or the tick batches they
return, after the call completes.

**`cancellationToken` CancellationToken**

 Cancelled on timeout, on arrival of live data, or when the instance is shut down.

#### Returns

**ValueTask**

 A task that completes when the warm-up has finished.
