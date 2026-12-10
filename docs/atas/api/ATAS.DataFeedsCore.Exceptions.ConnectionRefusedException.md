<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.html, scaricata il 2026-11-12 -->

# Class ConnectionRefusedException

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Exceptions](ATAS.DataFeedsCore.Exceptions.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The counterparty refused the connection for a reason a retry cannot fix (see [ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)).
Raised through `OnConnectionError`, it makes the base connector stop the reconnection timer on the platform
and report the error to the user instead of retrying. It is a fatal connection error for the unattended server
hosts: they keep reconnecting and, once the error reaches them, restart the process as they do for any fatal one.

Added in ATAS 8.0.15.

```
public class ConnectionRefusedException : FatalConnectionErrorEcxeption
```

**Inheritance**

 object

 Exception

 [FatalConnectionErrorEcxeption](ATAS.DataFeedsCore.Exceptions.FatalConnectionErrorEcxeption.md)

 ConnectionRefusedException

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

### ConnectionRefusedException(ConnectionRefusalReason, string)

 Initializes the exception.

```
public ConnectionRefusedException(ConnectionRefusalReason reason, string message)
```

#### Parameters

**`reason` [ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)**

 Why the connection was refused.

**`message` string**

 The error message.

### ConnectionRefusedException(ConnectionRefusalReason, string, Exception)

 Initializes the exception with the error that caused it.

```
public ConnectionRefusedException(ConnectionRefusalReason reason, string message, Exception innerException)
```

#### Parameters

**`reason` [ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)**

 Why the connection was refused.

**`message` string**

 The error message.

**`innerException` Exception**

 The error that caused the refusal.

## Properties

### Reason

 Gets why the connection was refused.

```
public ConnectionRefusalReason Reason { get; }
```

#### Property Value

**[ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)**
