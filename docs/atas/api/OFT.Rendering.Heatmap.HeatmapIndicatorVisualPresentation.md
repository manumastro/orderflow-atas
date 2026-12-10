<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorVisualPresentation

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Optional renderer hints carried per-visual. Every nullable knob means
"renderer chooses default"; specify a value only to override.
[PanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_PanelRenderMode) and [ScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_ScalarScaleMode) are
non-nullable enums whose default member (`Auto` / `Fixed`)
already encodes "renderer default" — they do not need null sentinels.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorVisualPresentation
```

**Inheritance**

 object

 HeatmapIndicatorVisualPresentation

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

### HeatmapIndicatorVisualPresentation(int?, int?, int?, HeatmapIndicatorPanelRenderMode, float?, HeatmapIndicatorScalarScaleMode, float?, float?, float?)

 Optional renderer hints carried per-visual. Every nullable knob means
"renderer chooses default"; specify a value only to override.
[PanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_PanelRenderMode) and [ScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_ScalarScaleMode) are
non-nullable enums whose default member (`Auto` / `Fixed`)
already encodes "renderer default" — they do not need null sentinels.

```
public HeatmapIndicatorVisualPresentation(int? PanelHeight = null, int? PanelMinHeight = null, int? PanelMaxHeight = null, HeatmapIndicatorPanelRenderMode PanelRenderMode = HeatmapIndicatorPanelRenderMode.Auto, float? Threshold = null, HeatmapIndicatorScalarScaleMode ScalarScaleMode = HeatmapIndicatorScalarScaleMode.Fixed, float? ScaleMinimum = null, float? ScaleMaximum = null, float? ReferenceValue = null)
```

#### Parameters

**`PanelHeight` int?**

**`PanelMinHeight` int?**

**`PanelMaxHeight` int?**

**`PanelRenderMode` [HeatmapIndicatorPanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.md)**

**`Threshold` float?**

**`ScalarScaleMode` [HeatmapIndicatorScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorScalarScaleMode.md)**

**`ScaleMinimum` float?**

**`ScaleMaximum` float?**

**`ReferenceValue` float?**

## Properties

### PanelHeight

```
public int? PanelHeight { get; init; }
```

#### Property Value

**int?**

### PanelMaxHeight

```
public int? PanelMaxHeight { get; init; }
```

#### Property Value

**int?**

### PanelMinHeight

```
public int? PanelMinHeight { get; init; }
```

#### Property Value

**int?**

### PanelRenderMode

```
public HeatmapIndicatorPanelRenderMode PanelRenderMode { get; init; }
```

#### Property Value

**[HeatmapIndicatorPanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.md)**

### ReferenceValue

```
public float? ReferenceValue { get; init; }
```

#### Property Value

**float?**

### ScalarScaleMode

```
public HeatmapIndicatorScalarScaleMode ScalarScaleMode { get; init; }
```

#### Property Value

**[HeatmapIndicatorScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorScalarScaleMode.md)**

### ScaleMaximum

```
public float? ScaleMaximum { get; init; }
```

#### Property Value

**float?**

### ScaleMinimum

```
public float? ScaleMinimum { get; init; }
```

#### Property Value

**float?**

### Threshold

```
public float? Threshold { get; init; }
```

#### Property Value

**float?**

## Methods

### Deconstruct(out int?, out int?, out int?, out HeatmapIndicatorPanelRenderMode, out float?, out HeatmapIndicatorScalarScaleMode, out float?, out float?, out float?)

```
public void Deconstruct(out int? PanelHeight, out int? PanelMinHeight, out int? PanelMaxHeight, out HeatmapIndicatorPanelRenderMode PanelRenderMode, out float? Threshold, out HeatmapIndicatorScalarScaleMode ScalarScaleMode, out float? ScaleMinimum, out float? ScaleMaximum, out float? ReferenceValue)
```

#### Parameters

**`PanelHeight` int?**

**`PanelMinHeight` int?**

**`PanelMaxHeight` int?**

**`PanelRenderMode` [HeatmapIndicatorPanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.md)**

**`Threshold` float?**

**`ScalarScaleMode` [HeatmapIndicatorScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorScalarScaleMode.md)**

**`ScaleMinimum` float?**

**`ScaleMaximum` float?**

**`ReferenceValue` float?**

### Equals(HeatmapIndicatorVisualPresentation?)

```
public bool Equals(HeatmapIndicatorVisualPresentation? other)
```

#### Parameters

**`other` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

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

### operator ==(HeatmapIndicatorVisualPresentation?, HeatmapIndicatorVisualPresentation?)

```
public static bool operator ==(HeatmapIndicatorVisualPresentation? left, HeatmapIndicatorVisualPresentation? right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

**`right` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorVisualPresentation?, HeatmapIndicatorVisualPresentation?)

```
public static bool operator !=(HeatmapIndicatorVisualPresentation? left, HeatmapIndicatorVisualPresentation? right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

**`right` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

#### Returns

**bool**
