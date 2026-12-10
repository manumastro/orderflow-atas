<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.html, scaricata il 2026-11-12 -->

# Class HeatmapMboDataSnapshot

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Immutable raw MBO store snapshot shared by all indicator instances.
Records are detached from the provider before publication.

Added in ATAS 8.0.15.

```
public sealed class HeatmapMboDataSnapshot
```

**Inheritance**

 object

 HeatmapMboDataSnapshot

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### HeatmapMboDataSnapshot(long, IReadOnlyList, IReadOnlyList, HeatmapMboStatus, long, TimeSpan, Func)

 Creates a snapshot whose [AnnotatedTradesVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesVersion) and [IcebergsVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_IcebergsVersion) are equal to
`epoch`, with [AnnotatedTradesChangeStartIndex](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesChangeStartIndex) and
[AnnotatedTradesGeneration](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesGeneration) set to `0`. Snapshots are created by the platform; the
constructors are public so that indicator code can be tested with synthetic data.

```
public HeatmapMboDataSnapshot(long epoch, IReadOnlyList annotatedTrades, IReadOnlyList icebergs, HeatmapMboStatus status, long liveEdgeNanos, TimeSpan displayTimeOffset, Func timestampToTimelineNanos)
```

#### Parameters

**`epoch` long**

 The value of [Epoch](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Epoch).

**`annotatedTrades` IReadOnlyList**

 The value of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades).

**`icebergs` IReadOnlyList**

 The value of [Icebergs](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Icebergs).

**`status` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

 The value of [Status](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Status).

**`liveEdgeNanos` long**

 The value of [LiveEdgeNanos](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_LiveEdgeNanos).

**`displayTimeOffset` TimeSpan**

 The value of [DisplayTimeOffset](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_DisplayTimeOffset).

**`timestampToTimelineNanos` Func**

 The conversion used by [ToTimelineNanos(long)](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_ToTimelineNanos_System_Int64_), from UTC Unix milliseconds to heatmap timeline nanoseconds.

#### Exceptions

**ArgumentNullException**

 `annotatedTrades`, `icebergs` or `timestampToTimelineNanos` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### HeatmapMboDataSnapshot(long, long, int, IReadOnlyList, long, IReadOnlyList, HeatmapMboStatus, long, TimeSpan, Func)

 Creates a snapshot with [AnnotatedTradesGeneration](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesGeneration) set to `0` (lineage unknown).

```
public HeatmapMboDataSnapshot(long epoch, long annotatedTradesVersion, int annotatedTradesChangeStartIndex, IReadOnlyList annotatedTrades, long icebergsVersion, IReadOnlyList icebergs, HeatmapMboStatus status, long liveEdgeNanos, TimeSpan displayTimeOffset, Func timestampToTimelineNanos)
```

#### Parameters

**`epoch` long**

 The value of [Epoch](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Epoch).

**`annotatedTradesVersion` long**

 The value of [AnnotatedTradesVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesVersion).

**`annotatedTradesChangeStartIndex` int**

 The value of [AnnotatedTradesChangeStartIndex](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesChangeStartIndex); clamped to `0`..`annotatedTrades.Count`.

**`annotatedTrades` IReadOnlyList**

 The value of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades).

**`icebergsVersion` long**

 The value of [IcebergsVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_IcebergsVersion).

**`icebergs` IReadOnlyList**

 The value of [Icebergs](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Icebergs).

**`status` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

 The value of [Status](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Status).

**`liveEdgeNanos` long**

 The value of [LiveEdgeNanos](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_LiveEdgeNanos).

**`displayTimeOffset` TimeSpan**

 The value of [DisplayTimeOffset](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_DisplayTimeOffset).

**`timestampToTimelineNanos` Func**

 The conversion used by [ToTimelineNanos(long)](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_ToTimelineNanos_System_Int64_), from UTC Unix milliseconds to heatmap timeline nanoseconds.

#### Exceptions

**ArgumentNullException**

 `annotatedTrades`, `icebergs` or `timestampToTimelineNanos` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### HeatmapMboDataSnapshot(long, long, int, long, IReadOnlyList, long, IReadOnlyList, HeatmapMboStatus, long, TimeSpan, Func)

 Creates a snapshot with all values specified.

```
public HeatmapMboDataSnapshot(long epoch, long annotatedTradesVersion, int annotatedTradesChangeStartIndex, long annotatedTradesGeneration, IReadOnlyList annotatedTrades, long icebergsVersion, IReadOnlyList icebergs, HeatmapMboStatus status, long liveEdgeNanos, TimeSpan displayTimeOffset, Func timestampToTimelineNanos)
```

#### Parameters

**`epoch` long**

 The value of [Epoch](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Epoch).

**`annotatedTradesVersion` long**

 The value of [AnnotatedTradesVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesVersion).

**`annotatedTradesChangeStartIndex` int**

 The value of [AnnotatedTradesChangeStartIndex](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesChangeStartIndex); clamped to `0`..`annotatedTrades.Count`.

**`annotatedTradesGeneration` long**

 The value of [AnnotatedTradesGeneration](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTradesGeneration); `0` means the lineage is unknown.

**`annotatedTrades` IReadOnlyList**

 The value of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades).

**`icebergsVersion` long**

 The value of [IcebergsVersion](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_IcebergsVersion).

**`icebergs` IReadOnlyList**

 The value of [Icebergs](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Icebergs).

**`status` [HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

 The value of [Status](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Status).

**`liveEdgeNanos` long**

 The value of [LiveEdgeNanos](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_LiveEdgeNanos).

**`displayTimeOffset` TimeSpan**

 The value of [DisplayTimeOffset](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_DisplayTimeOffset).

**`timestampToTimelineNanos` Func**

 The conversion used by [ToTimelineNanos(long)](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_ToTimelineNanos_System_Int64_), from UTC Unix milliseconds to heatmap timeline nanoseconds.

#### Exceptions

**ArgumentNullException**

 `annotatedTrades`, `icebergs` or `timestampToTimelineNanos` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

## Properties

### AnnotatedTrades

 Gets the annotated trades currently retained by the platform, ordered by event time. Never [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public IReadOnlyList AnnotatedTrades { get; }
```

#### Property Value

**IReadOnlyList**

### AnnotatedTradesChangeStartIndex

 Gets the index of the first item of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades) that changed compared with the previous
published snapshot: the previous count when trades were only appended, `0` when the list was rebuilt,
and `AnnotatedTrades.Count` when nothing changed. Always within `0`..`AnnotatedTrades.Count`.

```
public int AnnotatedTradesChangeStartIndex { get; }
```

#### Property Value

**int**

### AnnotatedTradesGeneration

 Identifies the lineage of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades). Snapshots that share a non-zero
generation only ever append: the list of the one with fewer items is an unchanged prefix of
the other. A consumer that missed intermediate snapshots can therefore continue from its own
processed count instead of rebuilding. Zero means the lineage is unknown.

```
public long AnnotatedTradesGeneration { get; }
```

#### Property Value

**long**

### AnnotatedTradesVersion

 Gets the version of [AnnotatedTrades](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_AnnotatedTrades). The platform increments it each time the list changes;
an unchanged value means the list is the same as in the previous snapshot.

```
public long AnnotatedTradesVersion { get; }
```

#### Property Value

**long**

### DisplayTimeOffset

 Gets the time-zone offset of the instrument. Add it to a UTC time of an MBO record to show that time to the user.

```
public TimeSpan DisplayTimeOffset { get; }
```

#### Property Value

**TimeSpan**

### Empty

 Gets a snapshot with no data: no annotated trades or icebergs, status [Unavailable](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_Unavailable),
and zero epoch, versions and live edge.

```
public static HeatmapMboDataSnapshot Empty { get; }
```

#### Property Value

**[HeatmapMboDataSnapshot](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md)**

### Epoch

 Gets the content version of the snapshot. The platform increments it when the annotated trades or the icebergs
change; snapshots that only update [Status](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Status) or [LiveEdgeNanos](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_LiveEdgeNanos) keep the previous epoch.

```
public long Epoch { get; }
```

#### Property Value

**long**

### Icebergs

 Gets the tracked icebergs currently retained by the platform, ordered by their first-seen time and order id.
Never [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

```
public IReadOnlyList Icebergs { get; }
```

#### Property Value

**IReadOnlyList**

### IcebergsVersion

 Gets the version of [Icebergs](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_Icebergs). The platform increments it each time the list changes;
an unchanged value means the list is the same as in the previous snapshot.

```
public long IcebergsVersion { get; }
```

#### Property Value

**long**

### LiveEdgeNanos

 Gets the current time on the heatmap timeline when the snapshot was created, in nanoseconds; the same time base
as the timestamps of the indicator's series.

```
public long LiveEdgeNanos { get; }
```

#### Property Value

**long**

### Status

 Gets the state of the MBO data for the instrument, for example [Ok](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_Ok),
[LoadingHistory](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_LoadingHistory) or [Unavailable](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md#OFT_Rendering_Heatmap_Mbo_HeatmapMboStatusKind_Unavailable)
(for example, when MBO is not provided for this instrument or connection). Check its kind before using the data.

```
public HeatmapMboStatus Status { get; }
```

#### Property Value

**[HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)**

## Methods

### ToTimelineNanos(long)

 Converts a UTC Unix timestamp in milliseconds, as used by the MBO records of this snapshot (for example, the
first and last times of an iceberg), to the heatmap timeline in nanoseconds, the time base of
[LiveEdgeNanos](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md#ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot_LiveEdgeNanos) and of the indicator's series.

```
public long ToTimelineNanos(long unixMilliseconds)
```

#### Parameters

**`unixMilliseconds` long**

 UTC time in milliseconds since the Unix epoch.

#### Returns

**long**

 The same moment on the heatmap timeline, in nanoseconds.
