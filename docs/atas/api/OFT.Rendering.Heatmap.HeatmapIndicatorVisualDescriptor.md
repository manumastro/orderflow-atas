<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorVisualDescriptor

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 The static description of one visual of a heatmap indicator: what kind of drawing it is and which series feed it.

Added in ATAS 8.0.15.

```
public sealed record HeatmapIndicatorVisualDescriptor
```

**Inheritance**

 object

 HeatmapIndicatorVisualDescriptor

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

### HeatmapIndicatorVisualDescriptor(string, HeatmapIndicatorVisualKind, string?, IReadOnlyList, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?, string?)

 The static description of one visual of a heatmap indicator: what kind of drawing it is and which series feed it.

```
public HeatmapIndicatorVisualDescriptor(string VisualId, HeatmapIndicatorVisualKind Kind, string? Label, IReadOnlyList Series, HeatmapIndicatorVisualStyle? DefaultStyle = null, HeatmapIndicatorVisualPresentation? DefaultPresentation = null, string? RendererId = null)
```

#### Parameters

**`VisualId` string**

 The identifier of the visual, unique within the descriptor.

**`Kind` [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)**

 The kind of the visual, which selects the built-in drawing.

**`Label` string**

 The display label of the visual, used in its price badges, tooltips and sub-panel header;
[Label](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_Label) overrides it, and the renderer uses a default text when neither
is set.

**`Series` IReadOnlyList**

 The series of the visual.

**`DefaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 The style the visual has until the indicator sets another one under a lease;
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

**`DefaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

 The renderer hints the visual has until the indicator sets other ones under a
lease; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

**`RendererId` string**

 The identifier of a custom renderer that draws the visual instead of the built-in drawing
of its `Kind`; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for the built-in drawing. Custom renderers are registered by
the platform: a visual whose identifier names no registered renderer is not drawn. A
[Histogram](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_Histogram) visual is drawn only by a custom renderer.

## Properties

### DefaultPresentation

 The renderer hints the visual has until the indicator sets other ones under a
lease; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

```
public HeatmapIndicatorVisualPresentation? DefaultPresentation { get; init; }
```

#### Property Value

**[HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

### DefaultStyle

 The style the visual has until the indicator sets another one under a lease;
[null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

```
public HeatmapIndicatorVisualStyle? DefaultStyle { get; init; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

### Kind

 The kind of the visual, which selects the built-in drawing.

```
public HeatmapIndicatorVisualKind Kind { get; init; }
```

#### Property Value

**[HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)**

### Label

 The display label of the visual, used in its price badges, tooltips and sub-panel header;
[Label](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_Label) overrides it, and the renderer uses a default text when neither
is set.

```
public string? Label { get; init; }
```

#### Property Value

**string**

### RendererId

 The identifier of a custom renderer that draws the visual instead of the built-in drawing
of its `Kind`; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for the built-in drawing. Custom renderers are registered by
the platform: a visual whose identifier names no registered renderer is not drawn. A
[Histogram](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_Histogram) visual is drawn only by a custom renderer.

```
public string? RendererId { get; init; }
```

#### Property Value

**string**

### Series

 The series of the visual.

```
public IReadOnlyList Series { get; init; }
```

#### Property Value

**IReadOnlyList**

### VisualId

 The identifier of the visual, unique within the descriptor.

```
public string VisualId { get; init; }
```

#### Property Value

**string**

## Methods

### Deconstruct(out string, out HeatmapIndicatorVisualKind, out string?, out IReadOnlyList, out HeatmapIndicatorVisualStyle?, out HeatmapIndicatorVisualPresentation?, out string?)

```
public void Deconstruct(out string VisualId, out HeatmapIndicatorVisualKind Kind, out string? Label, out IReadOnlyList Series, out HeatmapIndicatorVisualStyle? DefaultStyle, out HeatmapIndicatorVisualPresentation? DefaultPresentation, out string? RendererId)
```

#### Parameters

**`VisualId` string**

**`Kind` [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)**

**`Label` string**

**`Series` IReadOnlyList**

**`DefaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

**`DefaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

**`RendererId` string**

### Equals(HeatmapIndicatorVisualDescriptor?)

```
public bool Equals(HeatmapIndicatorVisualDescriptor? other)
```

#### Parameters

**`other` [HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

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

### operator ==(HeatmapIndicatorVisualDescriptor?, HeatmapIndicatorVisualDescriptor?)

```
public static bool operator ==(HeatmapIndicatorVisualDescriptor? left, HeatmapIndicatorVisualDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

**`right` [HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

#### Returns

**bool**

### operator !=(HeatmapIndicatorVisualDescriptor?, HeatmapIndicatorVisualDescriptor?)

```
public static bool operator !=(HeatmapIndicatorVisualDescriptor? left, HeatmapIndicatorVisualDescriptor? right)
```

#### Parameters

**`left` [HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

**`right` [HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

#### Returns

**bool**
