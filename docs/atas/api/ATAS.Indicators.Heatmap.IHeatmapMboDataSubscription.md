<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.IHeatmapMboDataSubscription.html, scaricata il 2026-11-12 -->

# Interface IHeatmapMboDataSubscription

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Consumer lease returned by [Subscribe(Action)](ATAS.Indicators.Heatmap.IHeatmapMboDataSource.md#ATAS_Indicators_Heatmap_IHeatmapMboDataSource_Subscribe_System_Action_ATAS_Indicators_Heatmap_HeatmapMboDataSnapshot__).
Disposing the last lease lets the platform tear down its MBO-core
subscription and heartbeat.

Added in ATAS 8.0.15.

```
public interface IHeatmapMboDataSubscription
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
