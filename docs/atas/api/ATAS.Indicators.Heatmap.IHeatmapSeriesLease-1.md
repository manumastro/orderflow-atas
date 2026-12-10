<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.html, scaricata il 2026-11-12 -->

# Interface IHeatmapSeriesLease

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Per-series mutation surface inside the lease. Append, replace, clear,
and trim operations are buffered to the back-stage and become visible
to the renderer on lease disposal.

Added in ATAS 8.0.15.

```
public interface IHeatmapSeriesLease
```

#### Type Parameters

**`TValue`**

 Indicator-internal sample type.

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

### Style

 Per-series style override; null falls back to the descriptor default.

```
HeatmapIndicatorVisualStyle? Style { get; set; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

## Methods

### Append(in HeatmapIndicatorSample)

 Append a pre-built sample by reference. Equivalent to
[Append(long, TValue)](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md#ATAS_Indicators_Heatmap_IHeatmapSeriesLease_1_Append_System_Int64__0_) with the sample fields, but avoids
destructuring + reconstructing the struct when the indicator already
holds a [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md) (e.g. from
warm-up payload or a calculation that returned the sample shape).

```
bool Append(in HeatmapIndicatorSample sample)
```

#### Parameters

**`sample` [HeatmapIndicatorSample](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)**

#### Returns

**bool**

### Append(long, TValue)

 Append one sample to the back-stage. Returns `true` when stored,
`false` when discarded because `timestampNanos`
is older than the latest committed-or-staged sample. Equal-timestamp
appends replace the latest staged sample (or the latest committed
one if no staged samples yet).

```
bool Append(long timestampNanos, TValue value)
```

#### Parameters

**`timestampNanos` long**

**`value` TValue**

#### Returns

**bool**

### AppendRange(ReadOnlySpan>)

 Append a span of samples; same ordering rules as [Append(long, TValue)](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md#ATAS_Indicators_Heatmap_IHeatmapSeriesLease_1_Append_System_Int64__0_). Returns the number of samples accepted.

```
int AppendRange(ReadOnlySpan> samples)
```

#### Parameters

**`samples` ReadOnlySpan>**

#### Returns

**int**

### Clear()

 Drop every sample in this series. After commit, [CommittedCount](ATAS.Indicators.Heatmap.IHeatmapSeriesStateNode.md#ATAS_Indicators_Heatmap_IHeatmapSeriesStateNode_CommittedCount)
reads as zero. Combined with subsequent appends in the same lease
this is the canonical "rebuild" pattern for indicator-initiated
recalculation (see design doc §5.2).

```
void Clear()
```

### TrimBefore(long)

 Evict every committed sample whose timestamp < `timestampNanos`.
Returns the number of samples evicted. Useful at session boundaries
to bound memory.

```
int TrimBefore(long timestampNanos)
```

#### Parameters

**`timestampNanos` long**

#### Returns

**int**
