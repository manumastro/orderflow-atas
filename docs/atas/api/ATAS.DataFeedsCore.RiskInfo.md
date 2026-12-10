<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.RiskInfo.html, scaricata il 2026-11-12 -->

# Class RiskInfo

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Contains information about marginal trading for a position
null fields values means value is not received

```
public record RiskInfo
```

**Inheritance**

 object

 RiskInfo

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

### RiskInfo()

```
public RiskInfo()
```

### RiskInfo(RiskInfo)

```
protected RiskInfo(RiskInfo original)
```

#### Parameters

**`original` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

## Properties

### CanAddLeverage

 Use this value to control behaviour of the user UI controls

```
public virtual bool CanAddLeverage { get; }
```

#### Property Value

**bool**

### CanChangeMarginType

 Use this value to control behaviour of the user UI controls

```
public virtual bool CanChangeMarginType { get; }
```

#### Property Value

**bool**

### CanReduceLeverage

 Use this value to control behaviour of the user UI controls

```
public virtual bool CanReduceLeverage { get; }
```

#### Property Value

**bool**

### CantAddLeverageMessage

 Description for a user why he cannot add the leverage if [CantAddLeverageMessage](ATAS.DataFeedsCore.RiskInfo.md#ATAS_DataFeedsCore_RiskInfo_CantAddLeverageMessage) is false

```
public virtual string? CantAddLeverageMessage { get; }
```

#### Property Value

**string**

### CantChangeMarginTypeMessage

 Description for a user why he cannot change the margin if [CanChangeMarginType](ATAS.DataFeedsCore.RiskInfo.md#ATAS_DataFeedsCore_RiskInfo_CanChangeMarginType) is false

```
public virtual string? CantChangeMarginTypeMessage { get; }
```

#### Property Value

**string**

### CantReduceLeverageMessage

 Description for a user why he cannot reduce the leverage if [CanReduceLeverage](ATAS.DataFeedsCore.RiskInfo.md#ATAS_DataFeedsCore_RiskInfo_CanReduceLeverage) is false

```
public virtual string? CantReduceLeverageMessage { get; }
```

#### Property Value

**string**

### EqualityContract

```
protected virtual Type EqualityContract { get; }
```

#### Property Value

**Type**

### InitialMargin

 Gets automatic margin amount used on position opening

```
public decimal? InitialMargin { get; init; }
```

#### Property Value

**decimal?**

### IsIsolated

 null - not yet known
True - in isolated-margin mode. (separate account to maintain a position)
False - Cross-margin mode (all account funds used as margin)

```
public bool? IsIsolated { get; init; }
```

#### Property Value

**bool?**

### Leverage

 Gets current leverage, null means value is not received yet

```
public decimal? Leverage { get; init; }
```

#### Property Value

**decimal?**

### LeverageIncrement

 Minimal change value of the leverage parameter

```
public decimal LeverageIncrement { get; init; }
```

#### Property Value

**decimal**

### LeverageRange

 Possible range of the leverage parameter

```
public (decimal, decimal) LeverageRange { get; init; }
```

#### Property Value

**(decimal, decimal)**

### LeverageSections

 Gets slider labels for leverage user control

```
public decimal[]? LeverageSections { get; init; }
```

#### Property Value

**decimal[]**

### LiquidationPrice

 Gets a price when liquidation will happen according to current margin

```
public decimal? LiquidationPrice { get; init; }
```

#### Property Value

**decimal?**

### MaintenanceMargin

 Gets the minimum required margin value to keep a position open

```
public decimal? MaintenanceMargin { get; init; }
```

#### Property Value

**decimal?**

### Margin

 Gets current margin for a position, null if not received yet

```
public decimal? Margin { get; init; }
```

#### Property Value

**decimal?**

### MarginRate

 Gets a percentage value 0-1. If this value reaches 1 the position will be liquidated and user will lost all his margin.

```
public decimal? MarginRate { get; }
```

#### Property Value

**decimal?**

### ParentPosition

 Gets the position this information belongs to; set when the object is assigned to [Risk](ATAS.DataFeedsCore.Position.md#ATAS_DataFeedsCore_Position_Risk).
Its unrealized PnL is used to calculate the margin ratio.

```
public Position? ParentPosition { get; }
```

#### Property Value

**[Position](ATAS.DataFeedsCore.Position.md)**

## Methods

### Equals(RiskInfo?)

```
public virtual bool Equals(RiskInfo? other)
```

#### Parameters

**`other` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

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

### operator ==(RiskInfo?, RiskInfo?)

```
public static bool operator ==(RiskInfo? left, RiskInfo? right)
```

#### Parameters

**`left` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

**`right` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

#### Returns

**bool**

### operator !=(RiskInfo?, RiskInfo?)

```
public static bool operator !=(RiskInfo? left, RiskInfo? right)
```

#### Parameters

**`left` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

**`right` [RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

#### Returns

**bool**
