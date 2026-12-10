<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.TradingSessionDescription.html, scaricata il 2026-11-12 -->

# Class TradingSessionDescription

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Representing a trading session description.

```
public record TradingSessionDescription
```

**Inheritance**

 object

 TradingSessionDescription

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

### TradingSessionDescription(TradingSessionDescription)

```
protected TradingSessionDescription(TradingSessionDescription original)
```

#### Parameters

**`original` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

### TradingSessionDescription(long?, string)

 Representing a trading session description.

```
public TradingSessionDescription(long? Id, string Name)
```

#### Parameters

**`Id` long?**

**`Name` string**

## Properties

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

### Id

```
public long? Id { get; init; }
```

#### Property Value

**long?**

### Name

```
public string Name { get; init; }
```

#### Property Value

**string**

## Methods

### Deconstruct(out long?, out string)

```
public void Deconstruct(out long? Id, out string Name)
```

#### Parameters

**`Id` long?**

**`Name` string**

### Equals(TradingSessionDescription?)

```
public virtual bool Equals(TradingSessionDescription? other)
```

#### Parameters

**`other` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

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

### operator ==(TradingSessionDescription?, TradingSessionDescription?)

```
public static bool operator ==(TradingSessionDescription? left, TradingSessionDescription? right)
```

#### Parameters

**`left` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

**`right` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

#### Returns

**bool**

### operator !=(TradingSessionDescription?, TradingSessionDescription?)

```
public static bool operator !=(TradingSessionDescription? left, TradingSessionDescription? right)
```

#### Parameters

**`left` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

**`right` [TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

#### Returns

**bool**
