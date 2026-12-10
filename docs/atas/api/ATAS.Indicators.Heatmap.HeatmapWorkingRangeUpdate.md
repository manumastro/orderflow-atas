<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.html, scaricata il 2026-11-12 -->

# Class HeatmapWorkingRangeUpdate

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Payload for [OnHistoricalDataLoadedAsync(HeatmapWorkingRangeUpdate, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapHistoricalDataLoadedConsumer.md#ATAS_Indicators_Heatmap_IHeatmapHistoricalDataLoadedConsumer_OnHistoricalDataLoadedAsync_ATAS_Indicators_Heatmap_HeatmapWorkingRangeUpdate_System_Threading_CancellationToken_).
The host fired the load; the indicator decides whether to react.

Added in ATAS 8.0.15.

```
public sealed record HeatmapWorkingRangeUpdate
```

**Inheritance**

 object

 HeatmapWorkingRangeUpdate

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

### HeatmapWorkingRangeUpdate()

```
public HeatmapWorkingRangeUpdate()
```

## Properties

### DataEndTimeNanos

 Gets the end of the working data range, in nanoseconds on the heatmap timeline, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the
range is open-ended (live data up to now).

```
public long? DataEndTimeNanos { get; init; }
```

#### Property Value

**long?**

### NewDataStartTimeNanos

 Gets the start of the working data range after the load, in nanoseconds on the heatmap timeline: the earliest
timestamp of the loaded heatmap data. [DataStartTimeNanos](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md#ATAS_Indicators_Heatmap_IHeatmapIndicatorContext_DataStartTimeNanos) reports the same value.

```
public required long NewDataStartTimeNanos { get; init; }
```

#### Property Value

**long**

### PreviousDataStartTimeNanos

 Gets the start of the working data range before the load, in nanoseconds on the heatmap timeline.
long.MaxValue means the previous start is not known; the current heatmap hosts always pass this value.

```
public required long PreviousDataStartTimeNanos { get; init; }
```

#### Property Value

**long**

## Methods

### Equals(HeatmapWorkingRangeUpdate?)

```
public bool Equals(HeatmapWorkingRangeUpdate? other)
```

#### Parameters

**`other` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

#### Returns

**bool**

### Equals(object?)

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override int GetHashCode()
```

#### Returns

**int**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(HeatmapWorkingRangeUpdate?, HeatmapWorkingRangeUpdate?)

```
public static bool operator ==(HeatmapWorkingRangeUpdate? left, HeatmapWorkingRangeUpdate? right)
```

#### Parameters

**`left` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

**`right` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

#### Returns

**bool**

### operator !=(HeatmapWorkingRangeUpdate?, HeatmapWorkingRangeUpdate?)

```
public static bool operator !=(HeatmapWorkingRangeUpdate? left, HeatmapWorkingRangeUpdate? right)
```

#### Parameters

**`left` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

**`right` [HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)**

#### Returns

**bool**
