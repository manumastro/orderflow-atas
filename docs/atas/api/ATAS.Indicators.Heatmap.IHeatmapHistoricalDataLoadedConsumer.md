<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapHistoricalDataLoadedConsumer.html, scaricata il 2026-11-12 -->

# Interface IHeatmapHistoricalDataLoadedConsumer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: receive a notification when the host's working
data range expanded backward (e.g. user panned into history that
triggered a load). Implement only if the indicator needs to rebuild
or refill calculation state across newly-loaded historical samples.
Typical reaction: take a lease, `Clear()`, refill from new
historical range, dispose lease — the front stays visible across
the rebuild.

Added in ATAS 8.0.15.

```
public interface IHeatmapHistoricalDataLoadedConsumer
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

### OnHistoricalDataLoadedAsync(HeatmapWorkingRangeUpdate, CancellationToken)

 Notifies the indicator that the heatmap has loaded historical data and its working range now starts at
[NewDataStartTimeNanos](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md#ATAS_Indicators_Heatmap_HeatmapWorkingRangeUpdate_NewDataStartTimeNanos). Called on the instance's own task, serialised
with the other callbacks, for hidden instances as well as visible ones.

```
ValueTask OnHistoricalDataLoadedAsync(HeatmapWorkingRangeUpdate update, CancellationToken cancellationToken)
```

#### Parameters

**`update` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

 The previous and new bounds of the working data range.

**`cancellationToken` CancellationToken**

 Cancelled when the per-call timeout expires or the instance is shut down.

#### Returns

**ValueTask**

 A task that completes when the indicator has reacted to the update.
