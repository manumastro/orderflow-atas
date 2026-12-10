<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.html, scaricata il 2026-11-12 -->

# Interface IHeatmapProfileConsumer

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Optional capability: receive market-profile snapshots (POC, value area, OHLC) for the profile periods the
instance declares in [GetRequiredProfilePeriods()](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_GetRequiredProfilePeriods).

Added in ATAS 8.0.15.

```
public interface IHeatmapProfileConsumer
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

### GetRequiredProfilePeriods()

 The market-profile periods this instance actually consumes. The
platform's profile pump unions the declared periods across all active
consumers and only subscribes to / requests those, instead of every
available [HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md). Each extra period the host
pumps is a separate server-side profile subscription kept live
tick-by-tick, so declaring a narrow set avoids that cost for periods the
indicator never reads. Returning an empty set means the instance needs no
profile data right now (e.g. every profile-driven level is disabled), and
the host pumps nothing for it.

Declaring the needed periods is mandatory for every profile consumer:
there is no "all periods" fallback, precisely so a consumer can never
silently pull data it does not use.

Threading. Unlike [ProcessProfileAsync(HeatmapMarketProfileSnapshot, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_ProcessProfileAsync_OFT_Rendering_Heatmap_HeatmapMarketProfileSnapshot_System_Threading_CancellationToken_) and the other
serialised lifecycle callbacks, this method may be invoked from the host's
pump thread at any time, concurrently with the instance's own consumer
task. Implementations MUST be thread-safe, cheap, and non-blocking: return
an immutable snapshot derived from already-published state (e.g. a
`volatile` field refreshed inside
[ConfigureAsync(TSettings, CancellationToken)](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md#ATAS_Indicators_Heatmap_HeatmapIndicator_1_ConfigureAsync__0_System_Threading_CancellationToken_)),
and never mutate indicator state from here.

```
IReadOnlyCollection GetRequiredProfilePeriods()
```

#### Returns

**IReadOnlyCollection**

### ProcessProfileAsync(HeatmapMarketProfileSnapshot, CancellationToken)

 Processes one market-profile snapshot. The platform polls the profiles of the declared periods periodically
and calls this method on the instance's own task, serialised with the other callbacks, once per snapshot;
only snapshots of periods returned by [GetRequiredProfilePeriods()](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md#ATAS_Indicators_Heatmap_IHeatmapProfileConsumer_GetRequiredProfilePeriods) are delivered.

```
ValueTask ProcessProfileAsync(HeatmapMarketProfileSnapshot profile, CancellationToken cancellationToken)
```

#### Parameters

**`profile` [HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)**

 The profile snapshot; its period is one of the declared periods.

**`cancellationToken` CancellationToken**

 Cancelled when the per-call timeout expires or the instance is shut down.

#### Returns

**ValueTask**

 A task that completes when the snapshot has been processed.
