<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SimpleMessageQueue-1.html, scaricata il 2026-11-12 -->

# Class SimpleMessageQueue

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The queue of a single connector with its own process thread; the default queue of
[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md).

```
public sealed class SimpleMessageQueue : BaseMessageQueue, ILoggerSource
```

#### Type Parameters

**`TMessage`**

 The type of the connector's messages.

**Inheritance**

 object

 BaseLoggerSource

 [BaseMessageQueue](ATAS.DataFeedsCore.BaseMessageQueue-2.md)<TMessage, (TMessage Message, Action Action)>

 SimpleMessageQueue<TMessage>

**Implements**

 [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)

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

### SimpleMessageQueue()

```
public SimpleMessageQueue()
```

## Methods

### CreateItem(IDataFeedConnector, TMessage?, Action?)

 Packs a message or an action of a connector into a queue item; exactly one of `message` and
`action` is set.

Added in ATAS 8.0.15.

```
protected override (TMessage? Message, Action? Action) CreateItem(IDataFeedConnector connector, TMessage? message, Action? action)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector the item belongs to.

**`message` TMessage**

 The message, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for an action.

**`action` Action**

 The action, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for a message.

#### Returns

**(TMessage Message, Action Action)**

 The queue item.

### DescribeItem((TMessage? Message, Action? Action))

 Short representation of a queued item for debug logging. Full message dumps are
logged by connectors on receive; dumping them again here would double the cost.

Added in ATAS 8.0.15.

```
protected override object? DescribeItem((TMessage? Message, Action? Action) item)
```

#### Parameters

**`item` (TMessage Message, Action Action)**

#### Returns

**object**

### OnProcess((TMessage? Message, Action? Action))

 Passes the message to the handler and runs the action; with no handler registered the item is dropped with a
warning.

```
protected override void OnProcess((TMessage? Message, Action? Action) item)
```

#### Parameters

**`item` (TMessage Message, Action Action)**

 The item.

### OnStart(IDataFeedConnector, Action)

 Takes the handler; the queue serves one connector, a later start replaces it.

```
protected override void OnStart(IDataFeedConnector connector, Action handler)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

**`handler` Action**

 The connector's message handler.

### OnStop(IDataFeedConnector)

 Drops the handler; the session always ends.

```
protected override bool OnStop(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector.

#### Returns

**bool**

 Always [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
