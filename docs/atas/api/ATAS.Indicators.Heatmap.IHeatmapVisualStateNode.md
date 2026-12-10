<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.html, scaricata il 2026-11-12 -->

# Interface IHeatmapVisualStateNode

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Read-only handle to a visual within an [IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md).
Carries the descriptor metadata plus the list of series; mutation goes
through the lease ([Visual(HeatmapIndicatorVisualHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualStateLease_Visual_ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_)).

Added in ATAS 8.0.15.

```
public interface IHeatmapVisualStateNode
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

### CustomPayload

 Opaque renderer-specific payload committed with this visual. The SDK
does not inspect or serialise the object; a renderer selected through
[RendererId](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_RendererId) owns its
runtime type and interpretation.

```
object? CustomPayload { get; }
```

#### Property Value

**object**

### Descriptor

 The descriptor for this visual — kind, default style, default presentation.

```
HeatmapIndicatorVisualDescriptor Descriptor { get; }
```

#### Property Value

**[HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)**

### Presentation

 Active layout / presentation hints (panel height, scale, threshold).
Defaults to [DefaultPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_DefaultPresentation);
mutated through [Presentation](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Presentation).

```
HeatmapIndicatorVisualPresentation? Presentation { get; }
```

#### Property Value

**[HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

### Series

 The series declared by the descriptor. Schema is fixed; collection never changes shape.

```
IReadOnlyList Series { get; }
```

#### Property Value

**IReadOnlyList**

### Style

 Active visual style. Defaults to [DefaultStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualDescriptor_DefaultStyle);
mutated through [Style](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Style). Renderer reads with
`Volatile.Read` semantics; a style-only change still commits via the lease.

```
HeatmapIndicatorVisualStyle? Style { get; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

### VisualId

 Stable visual id, matches the descriptor entry.

```
string VisualId { get; }
```

#### Property Value

**string**
