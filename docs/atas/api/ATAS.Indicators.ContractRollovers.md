<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ContractRollovers.html, scaricata il 2026-11-12 -->

# Class ContractRollovers

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents historical contract rollover events for a continuous instrument.
Contains a collection of rollover dates mapped to corresponding instrument contracts.

Added in ATAS 8.0.15.

```
public record ContractRollovers
```

**Inheritance**

 object

 ContractRollovers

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

### ContractRollovers()

```
public ContractRollovers()
```

### ContractRollovers(ContractRollovers)

```
[SetsRequiredMembers]
protected ContractRollovers(ContractRollovers original)
```

#### Parameters

**`original` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

## Properties

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

### Rollovers

 Gets the collection of rollover events in chronological order from oldest to newest.

```
public required ContractRollover[] Rollovers { get; init; }
```

#### Property Value

**[ContractRollover](ATAS.Indicators.ContractRollover.md)[]**

### Type

 Gets the rollover calculation method used to determine these rollover dates.

```
public ContractRolloverType Type { get; init; }
```

#### Property Value

**[ContractRolloverType](ATAS.Indicators.ContractRolloverType.md)**

## Methods

### Equals(ContractRollovers?)

```
public virtual bool Equals(ContractRollovers? other)
```

#### Parameters

**`other` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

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

### operator ==(ContractRollovers?, ContractRollovers?)

```
public static bool operator ==(ContractRollovers? left, ContractRollovers? right)
```

#### Parameters

**`left` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

**`right` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

#### Returns

**bool**

### operator !=(ContractRollovers?, ContractRollovers?)

```
public static bool operator !=(ContractRollovers? left, ContractRollovers? right)
```

#### Parameters

**`left` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

**`right` [ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

#### Returns

**bool**
