<!-- Fonte: https://docs.atas.net/api/Utils.Common.Logging.LoggingLevel.html, scaricata il 2026-11-12 -->

# Enum LoggingLevel

**Namespace**
Utils.[Common](Utils.Common.md).[Logging](Utils.Common.Logging.md)

**Assembly**
Utils.Common.dll

 The minimum severity of the messages a logger source writes; messages of a lower level are discarded.

```
public enum LoggingLevel
```

**Extension Methods**

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Inherit = 0`**

 Use the level of the parent source; a source without a parent uses [Info](Utils.Common.Logging.LoggingLevel.md#Utils_Common_Logging_LoggingLevel_Info).

**`Debug = 1`**

 Diagnostic details; the most verbose level.

**`Info = 2`**

 Normal operation messages.

**`Warning = 3`**

 Unexpected situations the code recovers from.

**`Error = 4`**

 Failed operations.

**`Fatal = 5`**

 Failures the application cannot continue after.
