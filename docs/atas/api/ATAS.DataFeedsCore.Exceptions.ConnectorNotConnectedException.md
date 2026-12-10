<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exceptions.ConnectorNotConnectedException.html, scaricata il 2026-11-12 -->

# Class ConnectorNotConnectedException

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Exceptions](ATAS.DataFeedsCore.Exceptions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Thrown, or reported as an order error, when a connector operation requires a connection that is not established.

```
public class ConnectorNotConnectedException : Exception
```

**Inheritance**

 object

 Exception

 ConnectorNotConnectedException

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [ConnectionRefusalExtensions.FindConnectionRefusal(Exception?)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_FindConnectionRefusal_System_Exception_)

 [ConnectionRefusalExtensions.IsConnectionRefusal(Exception?)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_IsConnectionRefusal_System_Exception_)

 [ConnectionRefusalExtensions.TryGetConnectionRefusal(Exception?, out ConnectionRefusalReason)](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md#ATAS_DataFeedsCore_ConnectionRefusalExtensions_TryGetConnectionRefusal_System_Exception_ATAS_DataFeedsCore_ConnectionRefusalReason__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### ConnectorNotConnectedException(string)

 Initializes the exception.

```
public ConnectorNotConnectedException(string message)
```

#### Parameters

**`message` string**

 The error message.
