<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.IHeatmapIndicatorProfileRangeSource.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorProfileRangeSource

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 A source of market-profile snapshots for indicators.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorProfileRangeSource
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

### GetProfilesAsync(HeatmapIndicatorProfileRangeRequest, CancellationToken)

 Returns the market-profile snapshots for `request`. The source of the platform heatmap returns
at most one snapshot, the latest profile of [Period](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md#OFT_Rendering_Heatmap_HeatmapIndicatorProfileRangeRequest_Period), and an empty
list when no instrument is selected, the profile is still loading or it has no data yet.

```
ValueTask> GetProfilesAsync(HeatmapIndicatorProfileRangeRequest request, CancellationToken cancellationToken)
```

#### Parameters

**`request` [HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)**

 The profile period and time range.

**`cancellationToken` CancellationToken**

 Cancels the request.

#### Returns

**ValueTask>**

 The snapshots; an empty list when there are none.
