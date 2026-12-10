<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IConnectionWarningSource.html, scaricata il 2026-11-12 -->

# Interface IConnectionWarningSource

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A connector that reports problems of a live connection which do not end it, for example Rithmic
"PnL Connection - Heartbeat has been quiet for 55 seconds": the connection stays open, but positions,
balances and order statuses shown by the platform may be out of date.

[Error](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_Error) is not used for that: it reports the failure of the connection itself.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IConnectionWarningSource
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

## Events

### ConnectionWarning

 Raised with the text of the warning, as the server or the API worded it.

```
event ConnectorEventHandler? ConnectionWarning
```

#### Event Type

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-1.md)**
