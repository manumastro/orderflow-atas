<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.BaseMessageQueue-2.html, scaricata il 2026-11-12 -->

# Class BaseMessageQueue

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A queue processed by its own thread.

The queue runs in sessions: [Start(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Start_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__) begins one (the first connector of a shared queue), [Stop(IDataFeedConnector)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Stop_ATAS_DataFeedsCore_IDataFeedConnector_)
ends it (the last connector). An item belongs to the session it was queued in: the items still queued when the
session ends are dropped - also when the next session has already begun (a connect issued right after a disconnect)
and the thread of the stopped session goes on to serve it. A message or an action queued while no session runs waits
for the next session (unless a thread of the stopped queue is still alive and drops it); a continuation
([EnqueueContinuation(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_EnqueueContinuation_ATAS_DataFeedsCore_IDataFeedConnector_System_Action_)) queued after a session ended is dropped, it never runs in a later session.

```
public abstract class BaseMessageQueue : BaseLoggerSource, ILoggerSource
```

#### Type Parameters

**`TMessage`**

**`TItem`**

**Inheritance**

 object

 BaseLoggerSource

 BaseMessageQueue<TMessage, TItem>

**Implements**

 [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)

**Derived**

 [SimpleMessageQueue](ATAS.DataFeedsCore.SimpleMessageQueue-1.md)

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

### BaseMessageQueue()

 Initializes the queue with the logger name "Queue" and the logging level inherited from its parent.

```
protected BaseMessageQueue()
```

## Properties

### HeartbeatTimeout

 Interval of the [Heartbeat](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Heartbeat) event; System.TimeSpan.Zero disables it. It also bounds how long
the idle thread waits for an item, so the heartbeat is raised when no items arrive.

```
public TimeSpan HeartbeatTimeout { get; set; }
```

#### Property Value

**TimeSpan**

## Methods

### CreateItem(IDataFeedConnector, TMessage?, Action?)

 Packs a message or an action of a connector into a queue item; exactly one of `message` and
`action` is set.

Added in ATAS 8.0.15.

```
protected abstract TItem CreateItem(IDataFeedConnector connector, TMessage? message, Action? action)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the item belongs to.

**`message` TMessage**

 The message, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for an action.

**`action` Action**

 The action, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for a message.

#### Returns

**TItem**

 The queue item.

### DescribeItem(TItem)

 Short representation of a queued item for debug logging. Full message dumps are
logged by connectors on receive; dumping them again here would double the cost.

Added in ATAS 8.0.15.

```
protected virtual object? DescribeItem(TItem item)
```

#### Parameters

**`item` TItem**

#### Returns

**object**

### Enqueue(IDataFeedConnector, Action)

 Queues an action to run on the connector's thread.

```
public void Enqueue(IDataFeedConnector connector, Action action)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the action belongs to.

**`action` Action**

 The action.

#### Exceptions

**ArgumentNullException**

 `connector` or `action` is null.

### Enqueue(IDataFeedConnector, TMessage)

 Queues a message of the connector for its handler.

```
public void Enqueue(IDataFeedConnector connector, TMessage message)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the message belongs to.

**`message` TMessage**

 The message.

#### Exceptions

**ArgumentNullException**

 `connector` or `message` is null.

### EnqueueContinuation(IDataFeedConnector, Action)

 Not in ATAS 8.0.15 yet: available from the next version.

```
public void EnqueueContinuation(IDataFeedConnector connector, Action continuation)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

**`continuation` Action**

#### Exceptions

**ArgumentNullException**

 `connector` or `continuation` is null.

### OnProcess(TItem)

 Processes an item of the running session on the process thread: passes the message to the handler of its
connector or runs the action. An exception is logged and processing goes on.

```
protected abstract void OnProcess(TItem item)
```

#### Parameters

**`item` TItem**

 The item.

### OnStart(IDataFeedConnector, Action)

 Registers the handler of a connector; called by [Start(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Start_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__) under the queue's lifetime lock.

```
protected abstract void OnStart(IDataFeedConnector connector, Action handler)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

**`handler` Action**

 The connector's message handler.

### OnStop(IDataFeedConnector)

 Unregisters a connector; called by [Stop(IDataFeedConnector)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Stop_ATAS_DataFeedsCore_IDataFeedConnector_) under the queue's lifetime lock.

```
protected abstract bool OnStop(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when no connector is left and the session may end.

### Start(IDataFeedConnector, Action)

 Registers the connector's handler ([OnStart(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_OnStart_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__)) and begins a session if none runs; starts the process
thread unless the thread of the stopped session is still alive, which then serves the new session.

```
public void Start(IDataFeedConnector connector, Action handler)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

**`handler` Action**

 Processes a message of the connector on the process thread.

#### Exceptions

**ArgumentNullException**

 `connector` or `handler` is null.

### Stop(IDataFeedConnector)

 Unregisters the connector ([OnStop(IDataFeedConnector)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_OnStop_ATAS_DataFeedsCore_IDataFeedConnector_)) and, when that was the last one, ends the session: the items
still queued are dropped and the process thread exits once the queue is empty.

```
public void Stop(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

#### Exceptions

**ArgumentNullException**

 `connector` is null.

## Events

### Heartbeat

 Raised on the process thread every [HeartbeatTimeout](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_HeartbeatTimeout) while a session runs; the first interval of
the thread only starts the count and raises nothing.

Added in ATAS 8.0.15.

```
public event Action? Heartbeat
```

#### Event Type

**Action**
