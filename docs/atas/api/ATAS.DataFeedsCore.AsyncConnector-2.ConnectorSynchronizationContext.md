<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnector-2.ConnectorSynchronizationContext.html, scaricata il 2026-11-12 -->

# Class AsyncConnector.ConnectorSynchronizationContext

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Custom synchronization context to forward await continuations to the connector queue

```
public class AsyncConnector.ConnectorSynchronizationContext : SynchronizationContext
```

**Inheritance**

 object

 SynchronizationContext

 AsyncConnector<TPortfolioKey, TSecurityKey>.ConnectorSynchronizationContext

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

### ConnectorSynchronizationContext(AsyncConnector)

 Initializes the context of a connector.

```
public ConnectorSynchronizationContext(AsyncConnector connector)
```

#### Parameters

**`connector` [AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md)**

 The connector whose queue runs the callbacks.

#### Exceptions

**ArgumentNullException**

 `connector` is null.

## Methods

### CreateCopy()

 Creates a new context of the same connector.

```
public override SynchronizationContext CreateCopy()
```

#### Returns

**SynchronizationContext**

 The copy.

### Post(SendOrPostCallback, object?)

 Queues the callback as an await continuation of the connector's thread and returns at once. The callback
is dropped instead of run if the connection session it was posted in ends first
(see [EnqueueContinuation(IDataFeedConnector, Action)](ATAS.DataFeedsCore.IMessageQueue-1.md#ATAS_DataFeedsCore_IMessageQueue_1_EnqueueContinuation_ATAS_DataFeedsCore_IDataFeedConnector_System_Action_)).

Added in ATAS 8.0.15.

```
public override void Post(SendOrPostCallback d, object? state)
```

#### Parameters

**`d` SendOrPostCallback**

 The callback.

**`state` object**

 The state passed to the callback.

### Send(SendOrPostCallback, object?)

 Queues the callback as a message of the connector and blocks the calling thread until the connector's
thread has run it. Must not be called on the connector's thread: it would wait for itself.

Added in ATAS 8.0.15.

```
public override void Send(SendOrPostCallback d, object? state)
```

#### Parameters

**`d` SendOrPostCallback**

 The callback.

**`state` object**

 The state passed to the callback.
