<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorSeriesDescriptor

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Static description of a single series within an indicator visual.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorSeriesDescriptor
```

**Inheritance**

 object

 HeatmapIndicatorSeriesDescriptor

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

### HeatmapIndicatorSeriesDescriptor(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, HeatmapIndicatorVisualStyle?, string?, string?)

 Static description of a single series within an indicator visual.

```
public HeatmapIndicatorSeriesDescriptor(string SeriesId, HeatmapIndicatorSeriesRole Role, HeatmapIndicatorValueKind ValueKind, HeatmapIndicatorVisualStyle? DefaultStyle = null, string? MetricId = null, string? Unit = null)
```

#### Parameters

**`SeriesId` string**

 Stable identifier within the visual (e.g. "vwap.price").

**`Role` [HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)**

 Coarse semantic role used by renderers (Buy/Sell/Scalar/Price/...).

**`ValueKind` [HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)**

 Domain of [Value](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualSample_Value).

**`DefaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Default visual style; can be overridden per snapshot.

**`MetricId` string**

 Optional unique semantic identifier of the metric (e.g. `cvd.value`).
[Role](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_Role) only categorises generically; [MetricId](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_MetricId)
is the unique handle to a specific metric.

**`Unit` string**

 Optional human-readable unit displayed in tooltips.

## Properties

### DefaultStyle

 Default visual style; can be overridden per snapshot.

```
public HeatmapIndicatorVisualStyle? DefaultStyle { get; init; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

### MetricId

 Optional unique semantic identifier of the metric (e.g. `cvd.value`).
[Role](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_Role) only categorises generically; [MetricId](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesDescriptor_MetricId)
is the unique handle to a specific metric.

```
public string? MetricId { get; init; }
```

#### Property Value

**string**

### Role

 Coarse semantic role used by renderers (Buy/Sell/Scalar/Price/...).

```
public HeatmapIndicatorSeriesRole Role { get; init; }
```

#### Property Value

**[HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)**

### SeriesId

 Stable identifier within the visual (e.g. "vwap.price").

```
public string SeriesId { get; init; }
```

#### Property Value

**string**

### Unit

 Optional human-readable unit displayed in tooltips.

```
public string? Unit { get; init; }
```

#### Property Value

**string**

### ValueKind

 Domain of [Value](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualSample_Value).

```
public HeatmapIndicatorValueKind ValueKind { get; init; }
```

#### Property Value

**[HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)**

## Methods

### Deconstruct(out string, out HeatmapIndicatorSeriesRole, out HeatmapIndicatorValueKind, out HeatmapIndicatorVisualStyle?, out string?, out string?)

```
public void Deconstruct(out string SeriesId, out HeatmapIndicatorSeriesRole Role, out HeatmapIndicatorValueKind ValueKind, out HeatmapIndicatorVisualStyle? DefaultStyle, out string? MetricId, out string? Unit)
```

#### Parameters

**`SeriesId` string**

**`Role` [HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)**

**`ValueKind` [HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)**

**`DefaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

**`MetricId` string**

**`Unit` string**

### Equals(HeatmapIndicatorSeriesDescriptor?)

```
public bool Equals(HeatmapIndicatorSeriesDescriptor? other)
```

#### Parameters

**`other` [HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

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

### operator ==(HeatmapIndicatorSeriesDescriptor?, HeatmapIndicatorSeriesDescriptor?)

```
public static bool operator ==(HeatmapIndicatorSeriesDescriptor? left, HeatmapIndicatorSeriesDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

**`right` [HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorSeriesDescriptor?, HeatmapIndicatorSeriesDescriptor?)

```
public static bool operator !=(HeatmapIndicatorSeriesDescriptor? left, HeatmapIndicatorSeriesDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

**`right` [HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)**

#### Returns

**bool**
