<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IMessageQueue-1.html, scaricata il 2026-11-12 -->

# Interface IMessageQueue

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The queue that serializes the processing of a connector: the messages and actions put into it are processed one by
one by the connector's thread, and the messages are passed to the handler registered by [Start(IDataFeedConnector, Action)](ATAS.DataFeedsCore.IMessageQueue-1.md#ATAS_DataFeedsCore_IMessageQueue_1_Start_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__).
[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md) starts the queue when it
connects and stops it when it ends up disconnected.

```
public interface IMessageQueue : ILoggerSource
```

#### Type Parameters

**`TMessage`**

 The type of the connector's messages.

**Inherited Members**

 [ILoggerSource.LoggerId](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerId)

 [ILoggerSource.LoggerName](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerName)

 [ILoggerSource.LoggingLevel](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggingLevel)

 [ILoggerSource.ParentLoggerSource](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ParentLoggerSource)

 [ILoggerSource.ChildLoggerSources](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ChildLoggerSources)

 [ILoggerSource.LoggerSettingsChanged](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerSettingsChanged)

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

### HeartbeatTimeout

 Interval of the [Heartbeat](ATAS.DataFeedsCore.IMessageQueue-1.md#ATAS_DataFeedsCore_IMessageQueue_1_Heartbeat) event; System.TimeSpan.Zero disables it. The connector sets it
before it starts the queue.

```
TimeSpan HeartbeatTimeout { get; set; }
```

#### Property Value

**TimeSpan**

## Methods

### Enqueue(IDataFeedConnector, Action)

 Queues an action to run on the connector's thread.

```
void Enqueue(IDataFeedConnector connector, Action action)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the action belongs to.

**`action` Action**

 The action.

### Enqueue(IDataFeedConnector, TMessage)

 Queues a message of the connector for its handler.

```
void Enqueue(IDataFeedConnector connector, TMessage message)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the message belongs to.

**`message` TMessage**

 The message.

### EnqueueContinuation(IDataFeedConnector, Action)

 Queues an await continuation of the connector's thread (the connector's synchronization context).

A continuation belongs to the connection session it was posted in: once that session has ended (the connector's
final disconnect stopped the queue), it must not run in a later one - it would resume the code of an abandoned
connect attempt or of a closed connection inside the new connection (complete the new attempt, start transports,
process stale data). Unlike a message queued while the connector is disconnected, which waits for the next
connect, a continuation posted after its session ended is dropped.

The default implementation queues it as an ordinary action.

Not in ATAS 8.0.15 yet: available from the next version.

```
void EnqueueContinuation(IDataFeedConnector connector, Action continuation)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

**`continuation` Action**

### Start(IDataFeedConnector, Action)

 Starts processing for the connector: its messages go to the handler from now on. Called when the connector
starts connecting.

```
void Start(IDataFeedConnector connector, Action handler)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

**`handler` Action**

 Processes a message of the connector on the queue's thread.

### Stop(IDataFeedConnector)

 Stops processing for the connector. Called when the connector ends up disconnected (not on a connection loss
that is followed by a reconnection).

```
void Stop(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

## Events

### Heartbeat

 Raised on the queue's thread every [HeartbeatTimeout](ATAS.DataFeedsCore.IMessageQueue-1.md#ATAS_DataFeedsCore_IMessageQueue_1_HeartbeatTimeout) while the queue runs.

Added in ATAS 8.0.15.

```
event Action? Heartbeat
```

#### Event Type

**Action**
