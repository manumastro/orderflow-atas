<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorSeriesHandle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Strongly typed handle for a series within a visual. Returned from
[Series(string, HeatmapIndicatorSeriesRole, HeatmapIndicatorValueKind, Func, HeatmapIndicatorVisualStyle?, string?, string?)](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md#ATAS_Indicators_Heatmap_HeatmapIndicatorVisualHandle_Series__1_System_String_OFT_Rendering_Heatmap_HeatmapIndicatorSeriesRole_OFT_Rendering_Heatmap_HeatmapIndicatorValueKind_System_Func___0_System_Decimal__OFT_Rendering_Heatmap_HeatmapIndicatorVisualStyle_System_String_System_String_);
the constructor is internal so authors cannot fabricate one.
`TValue` is the indicator-internal sample type — what
the indicator's calculation produces. The handle also carries the
projection that converts the typed sample to a renderer-facing
decimal; the lease applies the projection inline on every
Append so the chunked storage holds decimal samples ready for the renderer.

Added in ATAS 8.0.15.

```
public sealed class HeatmapIndicatorSeriesHandle
```

#### Type Parameters

**`TValue`**

**Inheritance**

 object

 HeatmapIndicatorSeriesHandle<TValue>

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)
