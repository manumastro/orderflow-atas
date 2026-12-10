<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorWarmupRequest

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 The historical time range an indicator warms up from, passed to `IHeatmapWarmupIndicator.WarmUpAsync`
(ATAS.Indicators) and to [GetTradeTicksAsync(HeatmapIndicatorWarmupRequest, CancellationToken)](OFT.Rendering.Heatmap.IHeatmapIndicatorTradeRangeSource.md#OFT_Rendering_Heatmap_IHeatmapIndicatorTradeRangeSource_GetTradeTicksAsync_OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_System_Threading_CancellationToken_). The range is given
both as System.DateTime values and as nanoseconds since the Unix epoch; the two forms describe the same
range, and the trade source of the platform heatmap includes both ends.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorWarmupRequest
```

**Inheritance**

 object

 HeatmapIndicatorWarmupRequest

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

### HeatmapIndicatorWarmupRequest()

```
public HeatmapIndicatorWarmupRequest()
```

## Properties

### BeginTime

 The start of the range; the same instant as [BeginTimeNanos](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_BeginTimeNanos).

```
public required DateTime BeginTime { get; init; }
```

#### Property Value

**DateTime**

### BeginTimeNanos

 The start of the range, in nanoseconds since the Unix epoch.

```
public required long BeginTimeNanos { get; init; }
```

#### Property Value

**long**

### EndTime

 The end of the range; the same instant as [EndTimeNanos](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorWarmupRequest_EndTimeNanos).

```
public required DateTime EndTime { get; init; }
```

#### Property Value

**DateTime**

### EndTimeNanos

 The end of the range, in nanoseconds since the Unix epoch.

```
public required long EndTimeNanos { get; init; }
```

#### Property Value

**long**

### IsFallbackRange

 True when the host could not determine the actual data start (e.g. the
heatmap data layer has not yet reported its earliest trade timestamp)
and produced a generic look-back window instead. Indicators that need
an exact data-start anchor (e.g. CVD `FromDataStart` /
`FromVisibleRangeStart`) should treat the warm-up as provisional
and call `IHeatmapIndicatorRuntime.RequestReWarmAsync` (ATAS.Indicators)
once they have evidence the real start became known. Defaults to
`false`; the controller never sets this flag itself, so unit
tests and synthetic warm-ups behave like an authoritative range.

```
public bool IsFallbackRange { get; init; }
```

#### Property Value

**bool**

## Methods

### Equals(HeatmapIndicatorWarmupRequest?)

```
public bool Equals(HeatmapIndicatorWarmupRequest? other)
```

#### Parameters

**`other` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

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

### operator ==(HeatmapIndicatorWarmupRequest?, HeatmapIndicatorWarmupRequest?)

```
public static bool operator ==(HeatmapIndicatorWarmupRequest? left, HeatmapIndicatorWarmupRequest? right)
```

#### Parameters

**`left` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

**`right` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorWarmupRequest?, HeatmapIndicatorWarmupRequest?)

```
public static bool operator !=(HeatmapIndicatorWarmupRequest? left, HeatmapIndicatorWarmupRequest? right)
```

#### Parameters

**`left` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

**`right` [HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)**

#### Returns

**bool**
