<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapSeriesStateNode.html, scaricata il 2026-11-12 -->

# Interface IHeatmapSeriesStateNode

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Read-only handle to a series within an [IHeatmapVisualStateNode](ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.md).
The renderer iterates committed samples through this interface; mutation
goes through the lease ([Series(HeatmapIndicatorSeriesHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Series__1_ATAS_Indicators_Heatmap_HeatmapIndicatorSeriesHandle___0__)).

Added in ATAS 8.0.15.

```
public interface IHeatmapSeriesStateNode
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

### CommittedCount

 Number of samples committed to the front and visible to the renderer.

```
int CommittedCount { get; }
```

#### Property Value

**int**

### Descriptor

 Series-level descriptor — role, value kind, metric id, unit, default style.

```
HeatmapIndicatorSeriesDescriptor Descriptor { get; }
```

#### Property Value

**[HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

### LastCommittedTimestampNanos

 Most recent committed sample timestamp, or 0 if empty.

```
long LastCommittedTimestampNanos { get; }
```

#### Property Value

**long**

### SeriesId

 Stable series id, matches the descriptor entry.

```
string SeriesId { get; }
```

#### Property Value

**string**

### Style

 Active per-series style. Defaults to [DefaultStyle](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_DefaultStyle);
when null both the descriptor default and any visual-level style apply per renderer convention.

```
HeatmapIndicatorVisualStyle? Style { get; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

## Methods

### GetCommittedSamples()

 Wait-free, forward-only enumeration of the front-committed samples in
arrival order. The enumeration captures the committed snapshot at the
moment of the call; subsequent commits do not affect an in-flight
enumerator. Safe to call from any thread (typically the renderer at
frame rate). Returns an empty sequence when no samples have been
committed yet. The returned enumerable does NOT allocate beyond the
implementation's iterator state — implementers should avoid materialising
a list and may return a struct enumerator wrapped through
System.Collections.Generic.IEnumerable<T>.

```
IEnumerable GetCommittedSamples()
```

#### Returns

**IEnumerable**
