<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapVisualLease.html, scaricata il 2026-11-12 -->

# Interface IHeatmapVisualLease

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Per-visual mutation surface inside the lease. Style and presentation
are mutable properties on the lease; series content is mutated through
[Series(HeatmapIndicatorSeriesHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualLease_Series__1_ATAS_Indicators_Heatmap_HeatmapIndicatorSeriesHandle___0__).

Added in ATAS 8.0.15.

```
public interface IHeatmapVisualLease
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

### Presentation

 Set the active presentation hints. Setting `null` falls back to the descriptor default.

```
HeatmapIndicatorVisualPresentation? Presentation { get; set; }
```

#### Property Value

**[HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)**

### Style

 Set the active visual style. Setting `null` falls back to the descriptor default.

```
HeatmapIndicatorVisualStyle? Style { get; set; }
```

#### Property Value

**[HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)**

## Methods

### Series(HeatmapIndicatorSeriesHandle)

 Address a series for mutation. Throws if the supplied handle does not belong to this visual.

```
IHeatmapSeriesLease Series(HeatmapIndicatorSeriesHandle handle)
```

#### Parameters

**`handle` [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

#### Returns

**[IHeatmapSeriesLease](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md)**

#### Type Parameters

**`TValue`**

### SetCustomPayload(object?)

 Stage an opaque renderer-specific payload. The value becomes visible
through [CustomPayload](ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.md#ATAS_Indicators_Heatmap_IHeatmapVisualStateNode_CustomPayload) only when
the owning state lease is disposed.

```
void SetCustomPayload(object? payload)
```

#### Parameters

**`payload` object**
