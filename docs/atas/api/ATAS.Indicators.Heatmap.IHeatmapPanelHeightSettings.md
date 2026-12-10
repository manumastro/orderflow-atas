<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapPanelHeightSettings.html, scaricata il 2026-11-12 -->

# Interface IHeatmapPanelHeightSettings

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Marker contract for heatmap indicator settings DTOs that expose a
user-resizable sub-panel height. Implementing this interface opts the
indicator into mouse-driven panel resize propagation: when the user
drags the sub-panel divider in the renderer the host writes the new
value back here, persists the settings, and re-configures the runner,
so the height survives the settings round-trip.

Added in ATAS 8.0.15.

```
public interface IHeatmapPanelHeightSettings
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

### PanelHeight

 Gets or sets the height of the indicator's sub-panel. The host writes the height set by the user's drag
of the sub-panel divider here and then calls [ConfigureAsync(object, CancellationToken)](ATAS.Indicators.Heatmap.IHeatmapIndicator.md#ATAS_Indicators_Heatmap_IHeatmapIndicator_ConfigureAsync_System_Object_System_Threading_CancellationToken_) with the settings;
pass the value to [PanelHeight](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md#OFT_Rendering_Heatmap_HeatmapIndicatorVisualPresentation_PanelHeight) so the renderer uses it.

```
int PanelHeight { get; set; }
```

#### Property Value

**int**
