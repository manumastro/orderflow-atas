<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.StrategyNotificationEventArgs.html, scaricata il 2026-11-12 -->

# Class StrategyNotificationEventArgs

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Provides data for the StrategyNotification event.

```
public sealed class StrategyNotificationEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 StrategyNotificationEventArgs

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

### StrategyNotificationEventArgs(IStrategy, string, string, bool)

 Initializes a new instance of the [StrategyNotificationEventArgs](ATAS.Strategies.StrategyNotificationEventArgs.md) class with the specified strategy, message, title, and error status.

Added in ATAS 8.0.15.

```
public StrategyNotificationEventArgs(IStrategy strategy, string message, string title, bool isError)
```

#### Parameters

**`strategy` [IStrategy](ATAS.Strategies.IStrategy.md)**

 The strategy associated with the notification.

**`message` string**

 The message of the notification.

**`title` string**

 The title of the notification.

**`isError` bool**

 A value indicating whether the notification is an error.

## Properties

### IsError

 Gets a value indicating whether the notification is an error.

```
public bool IsError { get; }
```

#### Property Value

**bool**

### Message

 Gets the message of the notification.

Added in ATAS 8.0.15.

```
public string Message { get; }
```

#### Property Value

**string**

### Strategy

 Gets the strategy associated with the notification.

Added in ATAS 8.0.15.

```
public IStrategy Strategy { get; }
```

#### Property Value

**[IStrategy](ATAS.Strategies.IStrategy.md)**

### Title

 Gets the title of the notification.

Added in ATAS 8.0.15.

```
public string Title { get; }
```

#### Property Value

**string**
