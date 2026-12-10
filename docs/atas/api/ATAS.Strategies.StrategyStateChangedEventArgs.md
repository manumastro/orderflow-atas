<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.StrategyStateChangedEventArgs.html, scaricata il 2026-11-12 -->

# Class StrategyStateChangedEventArgs

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Provides data for the StrategyStateChanged event.

```
public sealed class StrategyStateChangedEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 StrategyStateChangedEventArgs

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

### StrategyStateChangedEventArgs(IStrategy, StrategyStateDescription)

 Initializes a new instance of the [StrategyStateChangedEventArgs](ATAS.Strategies.StrategyStateChangedEventArgs.md) class with the specified strategy, old state, and new state.

Added in ATAS 8.0.15.

```
public StrategyStateChangedEventArgs(IStrategy strategy, StrategyStateDescription state)
```

#### Parameters

**`strategy` [IStrategy](ATAS.Strategies.IStrategy.md)**

 The strategy associated with the state change.

**`state` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

 The state of the strategy.

## Properties

### State

 Gets the state of the strategy.

Added in ATAS 8.0.15.

```
public StrategyStateDescription State { get; }
```

#### Property Value

**[StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

### Strategy

 Gets the strategy associated with the state change.

Added in ATAS 8.0.15.

```
public IStrategy Strategy { get; }
```

#### Property Value

**[IStrategy](ATAS.Strategies.IStrategy.md)**
