<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorDescriptorBuilder

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Fluent builder that produces an immutable [HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)
alongside the typed visual / series handles required by the state builder.
Single-shot: each builder yields exactly one descriptor via [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done);
further mutation throws.

Added in ATAS 8.0.15.

```
public sealed class HeatmapIndicatorDescriptorBuilder
```

**Inheritance**

 object

 HeatmapIndicatorDescriptorBuilder

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Examples

```
private static readonly HeatmapIndicatorDescriptor _descriptor;
private static readonly HeatmapIndicatorVisualHandle _panel;
private static readonly HeatmapIndicatorSeriesHandle _value;

static MyIndicator()
{
 var build = HeatmapIndicator.Describe("vendor.my-indicator", "My Indicator");
 _panel = build.SubPanelScalar("my.panel", "My Panel");
 _value = _panel.Series(
 "my.value",
 HeatmapIndicatorSeriesRole.Scalar,
 HeatmapIndicatorValueKind.Integer,
 metricId: "my.value");
 _descriptor = build.Done();
}
```

## Methods

### Done()

 Seal the builder and produce the immutable descriptor. The visual /
series handles minted by this builder remain usable as state-builder
inputs after [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done); what becomes invalid is mutation
(no more [Visual(string, HeatmapIndicatorVisualKind, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Visual_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_System_String_) calls, no more [Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, Func, HeatmapIndicatorVisualStyle?, string?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md#ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_Series__1_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_OFT_Rendering_Heatmap_HeatmapIndicatorValueKind_System_Func___0_System_Decimal__OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_System_String_System_String_)
calls). Single-shot: a second [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) throws.

```
public HeatmapIndicatorDescriptor Done()
```

#### Returns

**[HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)**

### Histogram(string, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?)

 Adds a visual of kind [Histogram](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_Histogram).

```
public HeatmapIndicatorVisualHandle Histogram(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null, HeatmapIndicatorVisualPresentation? defaultPresentation = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

**`defaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

 Optional renderer hints for the visual; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Remarks

 The built-in heatmap renderer has no drawing for this kind: a histogram visual is drawn only by the custom
renderer named in the `rendererId` argument of [Visual(string, HeatmapIndicatorVisualKind, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Visual_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_System_String_). Added through this method, without
a renderer, the visual keeps its series but is not drawn.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### LevelLine(string, string?, HeatmapIndicatorVisualStyle?)

 Adds a [LevelLine](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_LevelLine) visual: price levels drawn over the heatmap
from its [Level](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Level) series.

```
public HeatmapIndicatorVisualHandle LevelLine(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### PriceLine(string, string?, HeatmapIndicatorVisualStyle?)

 Adds a [PriceLine](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_PriceLine) visual: a line drawn over the heatmap
through the prices of its [Price](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Price) series.

```
public HeatmapIndicatorVisualHandle PriceLine(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### SubPanelPair(string, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?)

 Adds a [SubPanelPair](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_SubPanelPair) visual: a sub-panel below the heatmap
that plots a pair of series, [Buy](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Buy) and [Sell](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Sell), over time.

```
public HeatmapIndicatorVisualHandle SubPanelPair(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null, HeatmapIndicatorVisualPresentation? defaultPresentation = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

**`defaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

 Optional renderer hints for the sub-panel (height, render mode, scale); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### SubPanelScalar(string, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?)

 Adds a [SubPanelScalar](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_SubPanelScalar) visual: a sub-panel below the heatmap
that plots its [Scalar](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Scalar) series over time.

```
public HeatmapIndicatorVisualHandle SubPanelScalar(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null, HeatmapIndicatorVisualPresentation? defaultPresentation = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

**`defaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

 Optional renderer hints for the sub-panel (height, render mode, scale); [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) leaves the renderer defaults.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### ValueArea(string, string?, HeatmapIndicatorVisualStyle?)

 Adds a [ValueArea](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualKind_ValueArea) visual drawn over the heatmap from its
[Poc](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_Poc) series and, when both are declared, its
[ValueAreaHigh](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_ValueAreaHigh) and [ValueAreaLow](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md#OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_ValueAreaLow) series.

```
public HeatmapIndicatorVisualHandle ValueArea(string visualId, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null)
```

#### Parameters

**`visualId` string**

 Identifier of the visual, unique within this descriptor.

**`label` string**

 Optional display label of the visual.

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

 Optional default style of the visual.

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

 The handle used to declare the series of the visual and to update it under a lease.

#### Exceptions

**ArgumentException**

 `visualId` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty.

**InvalidOperationException**

 A visual with the same `visualId` was already added, or [Done()](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_Done) was already called.

### Visual(string, HeatmapIndicatorVisualKind, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?, string?)

 Add a visual of any kind. The kind-specific helpers
([PriceLine(string, string?, HeatmapIndicatorVisualStyle?)](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_PriceLine_System_String_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_), [SubPanelScalar(string, string?, HeatmapIndicatorVisualStyle?, HeatmapIndicatorVisualPresentation?)](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md#ATAS_Indicators_Heatmap_HeatmapIndicatorDescriptorBuilder_SubPanelScalar_System_String_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_), …) are usually
clearer; reach for this one when the kind is computed at runtime.

```
public HeatmapIndicatorVisualHandle Visual(string visualId, HeatmapIndicatorVisualKind kind, string? label = null, HeatmapIndicatorVisualStyle? defaultStyle = null, HeatmapIndicatorVisualPresentation? defaultPresentation = null, string? rendererId = null)
```

#### Parameters

**`visualId` string**

**`kind` [HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)**

**`label` string**

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

**`defaultPresentation` [HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

**`rendererId` string**

#### Returns

**[HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**
