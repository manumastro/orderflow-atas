<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exceptions.FatalConnectionErrorEcxeption.html, scaricata il 2026-11-12 -->

# Class FatalConnectionErrorEcxeption

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Exceptions](ATAS.DataFeedsCore.Exceptions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Connection error after which the connector cannot continue the session, e.g. the server is unreachable or stops sending data.
Raised through the connector error event; unattended hosts restart on it.

```
public class FatalConnectionErrorEcxeption : Exception
```

**Inheritance**

 object

 Exception

 FatalConnectionErrorEcxeption

**Derived**

 [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)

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

### FatalConnectionErrorEcxeption(string)

 Creates the exception.

```
public FatalConnectionErrorEcxeption(string message)
```

#### Parameters

**`message` string**

 Description of the error.

### FatalConnectionErrorEcxeption(string, Exception)

 Creates the exception with the underlying error.

```
 Added in ATAS 8.0.15.

```

```
public FatalConnectionErrorEcxeption(string message, Exception innerException)
```

#### Parameters

**`message` string**

 Description of the error.

**`innerException` Exception**

 The underlying error.
