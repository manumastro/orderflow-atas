<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ContractRollover.html, scaricata il 2026-11-12 -->

# Class ContractRollover

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents historical contract rollover event.

Added in ATAS 8.0.15.

```
public record ContractRollover
```

**Inheritance**

 object

 ContractRollover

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

### ContractRollover()

```
public ContractRollover()
```

### ContractRollover(ContractRollover)

```
protected ContractRollover(ContractRollover original)
```

#### Parameters

**`original` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

## Properties

### Code

 Gets the instrument code/contract symbol (e.g., "CLZ3" for Crude Oil December 2023).

```
public string Code { get; init; }
```

#### Property Value

**string**

### Date

 Gets the date when this contract became active (rollover date).

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

## Methods

### Equals(ContractRollover?)

```
public virtual bool Equals(ContractRollover? other)
```

#### Parameters

**`other` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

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

### operator ==(ContractRollover?, ContractRollover?)

```
public static bool operator ==(ContractRollover? left, ContractRollover? right)
```

#### Parameters

**`left` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

**`right` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

#### Returns

**bool**

### operator !=(ContractRollover?, ContractRollover?)

```
public static bool operator !=(ContractRollover? left, ContractRollover? right)
```

#### Parameters

**`left` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

**`right` [ContractRollover](ATAS.Indicators.ContractRollover.md)**

#### Returns

**bool**
