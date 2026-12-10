<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorContext

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Live runtime context exposed to a heatmap indicator. Unlike the v1
`HeatmapIndicatorContext` record (snapshot at reset), this is a
read-only interface whose properties reflect the host's current state
at every read. Indicators query it on demand — there are no
"context changed" events because the most volatile field
([Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport)) updates every render frame and a cross-thread
notification per change would dominate the cost.

Stable across the indicator's lifetime: [InstrumentId](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_InstrumentId),
[TickSize](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TickSize), [LotSize](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_LotSize), [TimeZone](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TimeZone),
[TradingSessionId](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_TradingSessionId). A change in any of these triggers a
platform-initiated reset before the context reports the new value.

Updates as data flows: [DataStartTimeNanos](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_DataStartTimeNanos) moves backward
when historical data loads (a separate
`OnHistoricalDataLoadedAsync` notification fires for indicators
that need to react), [DataEndTimeNanos](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_DataEndTimeNanos) tracks the latest
loaded timestamp (null in live mode = wall-clock now).

Updates per frame in live mode: [Viewport](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_Viewport). Indicators
MUST treat the viewport as a hint (e.g. for decimation decisions);
it MUST NOT be used for correctness — there is no guarantee the
viewport read inside one callback matches the one the renderer
drew with.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorContext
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

### DataEndTimeNanos

 Latest timestamp for which heatmap data is currently loaded.
`null` in live mode (= "wall clock now"); set to a finite value
in playback / historical replay modes.

```
long? DataEndTimeNanos { get; }
```

#### Property Value

**long?**

### DataStartTimeNanos

 Earliest timestamp for which heatmap data is currently loaded. Moves
backward as the user pans into history and the host loads more.

```
long DataStartTimeNanos { get; }
```

#### Property Value

**long**

### InstrumentId

 The instrument the heatmap is bound to.

```
string InstrumentId { get; }
```

#### Property Value

**string**

### LotSize

 Multiplier converting lots into volume for the active instrument.

```
decimal LotSize { get; }
```

#### Property Value

**decimal**

### MboDataSource

 Shared Market-By-Order analytics source for the active instrument.
Null when the host or instrument does not expose the capability.
Indicators opt into callbacks through [IHeatmapMboConsumer](ATAS.Indicators.Heatmap.IHeatmapMboConsumer.md);
this property is available for diagnostics and the current snapshot.

```
IHeatmapMboDataSource? MboDataSource { get; }
```

#### Property Value

**[IHeatmapMboDataSource](ATAS.Indicators.Heatmap.IHeatmapMboDataSource.md)**

### TickSize

 Minimum price increment for the active instrument.

```
decimal TickSize { get; }
```

#### Property Value

**decimal**

### TimeZone

 Exchange / session time zone — use to format timestamps for the user.

```
TimeZoneInfo TimeZone { get; }
```

#### Property Value

**TimeZoneInfo**

### TradingSessionId

 Optional session identifier; null when the host has no session concept.

```
string? TradingSessionId { get; }
```

#### Property Value

**string**

### Viewport

 Last reported visible viewport. Updated by the host with sub-frame
latency in live mode but with no realtime guarantee. Use for
decimation hints; do not use for correctness.

```
HeatmapViewport Viewport { get; }
```

#### Property Value

**[HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)**
