<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterQueueFacade.html, scaricata il 2026-11-12 -->

# Class AsyncConnector.AsyncAwaiterQueueFacade

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Facade for `SynchronizationContextQueueAwaiter` to allow explicit call of `ForceToConnectorThreadAsync()`

```
public class AsyncConnector.AsyncAwaiterQueueFacade
```

**Inheritance**

 object

 AsyncConnector<TPortfolioKey, TSecurityKey>.AsyncAwaiterQueueFacade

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

### AsyncAwaiterQueueFacade(SynchronizationContext)

 Initializes the facade of a context.

```
public AsyncAwaiterQueueFacade(SynchronizationContext context)
```

#### Parameters

**`context` SynchronizationContext**

 The context to continue on.

## Methods

### GetAwaiter()

 Returns the awaiter that makes `await` continue on the context through its queue.

```
public AsyncConnector.SynchronizationContextQueueAwaiter GetAwaiter()
```

#### Returns

**[AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md).[SynchronizationContextQueueAwaiter](ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextQueueAwaiter.md)**

 The awaiter.
