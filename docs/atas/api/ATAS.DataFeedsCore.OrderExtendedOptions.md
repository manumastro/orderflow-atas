<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.OrderExtendedOptions.html, scaricata il 2026-11-12 -->

# Class OrderExtendedOptions

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents additional options for an order.

```
public record OrderExtendedOptions
```

**Inheritance**

 object

 OrderExtendedOptions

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

### OrderExtendedOptions()

```
public OrderExtendedOptions()
```

### OrderExtendedOptions(OrderExtendedOptions)

```
protected OrderExtendedOptions(OrderExtendedOptions original)
```

#### Parameters

**`original` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

## Properties

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

## Methods

### Equals(OrderExtendedOptions?)

```
public virtual bool Equals(OrderExtendedOptions? other)
```

#### Parameters

**`other` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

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

 Returns a string that represents the current object.

```
public override sealed string ToString()
```

#### Returns

**string**

 A string that represents the current object.

## Operators

### operator ==(OrderExtendedOptions?, OrderExtendedOptions?)

```
public static bool operator ==(OrderExtendedOptions? left, OrderExtendedOptions? right)
```

#### Parameters

**`left` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

**`right` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

#### Returns

**bool**

### operator !=(OrderExtendedOptions?, OrderExtendedOptions?)

```
public static bool operator !=(OrderExtendedOptions? left, OrderExtendedOptions? right)
```

#### Parameters

**`left` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

**`right` [OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

#### Returns

**bool**
