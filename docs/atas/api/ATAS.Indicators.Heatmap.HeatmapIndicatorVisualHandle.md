<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorVisualHandle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Strongly typed handle for a visual added to a descriptor via
[HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md). The handle captures the
owning descriptor's identity so the state builder can reject handles
from a different descriptor at runtime, and the constructor is internal
so authors cannot fabricate handles by hand.

Added in ATAS 8.0.15.

```
public sealed class HeatmapIndicatorVisualHandle
```

**Inheritance**

 object

 HeatmapIndicatorVisualHandle

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, HeatmapIndicatorVisualStyle?, string?, string?)

 Decimal fast path: the series stores decimal samples and no
projection is required. Equivalent to the generic overload with the
identity projection, but avoids the delegate.

```
public HeatmapIndicatorSeriesHandle Series(string seriesId, HeatmapIndicatorSeriesRole role, HeatmapIndicatorValueKind valueKind, HeatmapIndicatorVisualStyle? defaultStyle = null, string? metricId = null, string? unit = null)
```

#### Parameters

**`seriesId` string**

**`role` [HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)**

**`valueKind` [HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)**

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

**`metricId` string**

**`unit` string**

#### Returns

**[HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

### Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, Func, HeatmapIndicatorVisualStyle?, string?, string?)

 Add a typed series to this visual. `TValue` is the
indicator-internal sample type — the type the indicator computes (e.g.
`HeatmapPriceLineSample`, `HeatmapValueAreaSample`, custom
records). Each Append on the lease projects the typed value to the
renderer-facing decimal via `valueProjection`.

For series whose values are already `decimal`, prefer the
no-projection overload [Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, HeatmapIndicatorVisualStyle?, string?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md#ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_Series_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_OFT_Rendering_Heatmap_HeatmapIndicatorValueKind_OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_System_String_System_String_)
— the projection is implicitly identity and you avoid one delegate hop
per Append.

```
public HeatmapIndicatorSeriesHandle Series(string seriesId, HeatmapIndicatorSeriesRole role, HeatmapIndicatorValueKind valueKind, Func valueProjection, HeatmapIndicatorVisualStyle? defaultStyle = null, string? metricId = null, string? unit = null)
```

#### Parameters

**`seriesId` string**

**`role` [HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)**

**`valueKind` [HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)**

**`valueProjection` Func**

**`defaultStyle` [HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

**`metricId` string**

**`unit` string**

#### Returns

**[HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

#### Type Parameters

**`TValue`**
