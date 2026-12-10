<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.StrategyStateDescription.html, scaricata il 2026-11-12 -->

# Class StrategyStateDescription

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Strategy state.

```
public record StrategyStateDescription
```

**Inheritance**

 object

 StrategyStateDescription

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

### StrategyStateDescription()

```
public StrategyStateDescription()
```

### StrategyStateDescription(StrategyStateDescription)

```
protected StrategyStateDescription(StrategyStateDescription original)
```

#### Parameters

**`original` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

## Properties

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

### ErrorDescriptions

 Gets the [Error](ATAS.Strategies.StrategyStates.md#ATAS_Strategies_StrategyStates_Error) state description.

```
public string[]? ErrorDescriptions { get; init; }
```

#### Property Value

**string[]**

### ErrorType

 Gets the [Error](ATAS.Strategies.StrategyStates.md#ATAS_Strategies_StrategyStates_Error) error type.

```
public StrategyErrorTypes? ErrorType { get; init; }
```

#### Property Value

**[StrategyErrorTypes](ATAS.Strategies.StrategyErrorTypes.md)?**

### NewState

 Gets the new state of the strategy.

```
public StrategyStates NewState { get; init; }
```

#### Property Value

**[StrategyStates](ATAS.Strategies.StrategyStates.md)**

### OldState

 Gets the old state of the strategy.

```
public StrategyStates OldState { get; init; }
```

#### Property Value

**[StrategyStates](ATAS.Strategies.StrategyStates.md)**

## Methods

### Equals(StrategyStateDescription?)

```
public virtual bool Equals(StrategyStateDescription? other)
```

#### Parameters

**`other` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

#### Returns

**bool**

### Equals(object?)

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override int GetHashCode()
```

#### Returns

**int**

### PrintMembers(StringBuilder)

```
protected virtual bool PrintMembers(StringBuilder builder)
```

#### Parameters

**`builder` StringBuilder**

#### Returns

**bool**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(StrategyStateDescription?, StrategyStateDescription?)

```
public static bool operator ==(StrategyStateDescription? left, StrategyStateDescription? right)
```

#### Parameters

**`left` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

**`right` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

#### Returns

**bool**

### operator !=(StrategyStateDescription?, StrategyStateDescription?)

```
public static bool operator !=(StrategyStateDescription? left, StrategyStateDescription? right)
```

#### Parameters

**`left` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

**`right` [StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)**

#### Returns

**bool**
