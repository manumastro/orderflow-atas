<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.html, scaricata il 2026-11-12 -->

# Class HeatmapLeaseMisuseException

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Thrown when an indicator misuses the visual-state lease API. Distinct
from a plain System.InvalidOperationException so call sites can
catch lease misuse separately from generic invalid-operation errors,
and tests can assert on [Reason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md#ATAS_Indicators_Heatmap_HeatmapLeaseMisuseException_Reason) instead of message text.

Added in ATAS 8.0.15.

```
public sealed class HeatmapLeaseMisuseException : InvalidOperationException
```

**Inheritance**

 object

 Exception

 SystemException

 InvalidOperationException

 HeatmapLeaseMisuseException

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

### Reason

 The misuse class — see [HeatmapLeaseMisuseReason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseReason.md).

```
public HeatmapLeaseMisuseReason Reason { get; }
```

#### Property Value

**[HeatmapLeaseMisuseReason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseReason.md)**
