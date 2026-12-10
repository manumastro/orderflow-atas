<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.html, scaricata il 2026-11-12 -->

# Interface IHeatmapIndicatorDataSources

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 The sources of historical data an indicator reads during one warm-up call. Do not keep them, or the batches they
return, after the call completes.

Added in ATAS 8.0.15.

```
public interface IHeatmapIndicatorDataSources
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

### Profiles

 The source of market-profile snapshots.

```
IHeatmapIndicatorProfileRangeSource Profiles { get; }
```

#### Property Value

**[IHeatmapIndicatorProfileRangeSource](OFT.Rendering.Heatmap.IHeatmapIndicatorProfileRangeSource.md)**

### Trades

 The source of historical trades.

```
IHeatmapIndicatorTradeRangeSource Trades { get; }
```

#### Property Value

**[IHeatmapIndicatorTradeRangeSource](OFT.Rendering.Heatmap.IHeatmapIndicatorTradeRangeSource.md)**
