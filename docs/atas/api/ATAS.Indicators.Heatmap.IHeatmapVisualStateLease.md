<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.html, scaricata il 2026-11-12 -->

# Interface IHeatmapVisualStateLease

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 The exclusive write lease on an [IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md).
Acquired via [BeginUpdate()](ATAS.Indicators.Heatmap.IHeatmapVisualState.md#ATAS_Indicators_Heatmap_IHeatmapVisualState_BeginUpdate); disposing
commits the back-stage to the front. A lease can only be used inside
the calling stack frame — passing it across `await` points or to
background tasks is a misuse pattern (the platform serialises every
indicator callback on a single task, so all legitimate writes happen
from inside one of those callbacks).

Added in ATAS 8.0.15.

```
public interface IHeatmapVisualStateLease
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

## Methods

### Series(HeatmapIndicatorSeriesHandle)

 Direct series-access shortcut. Equivalent to
`Visual(handle.Visual).Series(handle)` but skips the per-call
dictionary lookup for the visual lease wrapper. Use when the indicator
holds the series handle directly (typical reference pattern: one
`static readonly` series handle per metric, captured at descriptor
build time). Style/Presentation overrides still go through
[Visual(HeatmapIndicatorVisualHandle)](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md#ATAS_Indicators_Heatmap_IHeatmapVisualStateLease_Visual_ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_).

```
IHeatmapSeriesLease Series(HeatmapIndicatorSeriesHandle handle)
```

#### Parameters

**`handle` [HeatmapIndicatorSeriesHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)**

#### Returns

**[IHeatmapSeriesLease](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md)**

#### Type Parameters

**`TValue`**

### Visual(HeatmapIndicatorVisualHandle)

 Address a visual for mutation. Throws if the supplied handle does not belong to this state's descriptor.

```
IHeatmapVisualLease Visual(HeatmapIndicatorVisualHandle handle)
```

#### Parameters

**`handle` [HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)**

#### Returns

**[IHeatmapVisualLease](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md)**
