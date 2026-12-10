<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnectorMessage.html, scaricata il 2026-11-12 -->

# Class AsyncConnectorMessage

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Service message for passing continuations to the connector thread

```
public class AsyncConnectorMessage
```

**Inheritance**

 object

 AsyncConnectorMessage

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### AsyncConnectorMessage()

```
public AsyncConnectorMessage()
```

## Properties

### Callback

 Gets or sets the continuation to run on the connector thread.

```
public SendOrPostCallback? Callback { get; set; }
```

#### Property Value

**SendOrPostCallback**

### IsSetupMessage

 Indicates that synchronization context should be set up on the connector queue thread

```
public bool IsSetupMessage { get; }
```

#### Property Value

**bool**

### State

 Gets or sets the state passed to [Callback](ATAS.DataFeedsCore.AsyncConnectorMessage.md#ATAS_DataFeedsCore_AsyncConnectorMessage_Callback).

```
public object? State { get; set; }
```

#### Property Value

**object**

### Sync

 Gets or sets the event signalled after [Callback](ATAS.DataFeedsCore.AsyncConnectorMessage.md#ATAS_DataFeedsCore_AsyncConnectorMessage_Callback) has run, for a synchronous send; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for a post.

```
public ManualResetEvent? Sync { get; set; }
```

#### Property Value

**ManualResetEvent**
