<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Position.html, scaricata il 2026-11-12 -->

# Class Position

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a trading position.

```
public class Position : IEntity
```

**Inheritance**

 object

 Position

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.GetCurrencyString(Position?)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_GetCurrencyString_ATAS_DataFeedsCore_Position_)

 [Extensions.GetPositionInTicks(Position)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_GetPositionInTicks_ATAS_DataFeedsCore_Position_)

 [Extensions.IsReducingPosition(Position, OrderDirections)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsReducingPosition_ATAS_DataFeedsCore_Position_ATAS_DataFeedsCore_OrderDirections_)

 [Extensions.IsReplay(Position)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsReplay_ATAS_DataFeedsCore_Position_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### Position()

```
public Position()
```

## Properties

### AccountID

 Gets or sets the unique identifier of the account associated with this position.

```
public string AccountID { get; set; }
```

#### Property Value

**string**

### AveragePrice

 Gets or sets the average price at which the position was acquired.

```
public decimal AveragePrice { get; set; }
```

#### Property Value

**decimal**

### AveragePriceValueType

 Gets or sets the type of value used to calculate the average price of the position.

```
[Browsable(false)]
public PositionAveragePriceValueTypes AveragePriceValueType { get; set; }
```

#### Property Value

**[PositionAveragePriceValueTypes](ATAS.DataFeedsCore.PositionAveragePriceValueTypes.md)**

### Commission

 Gets or sets the commission associated with this position.

```
public decimal Commission { get; set; }
```

#### Property Value

**decimal**

### CurrentBuy

 Gets or sets the current buy price for the financial instrument associated with this position.

```
public decimal CurrentBuy { get; set; }
```

#### Property Value

**decimal**

### CurrentSell

 Gets or sets the current sell price for the financial instrument associated with this position.

```
public decimal CurrentSell { get; set; }
```

#### Property Value

**decimal**

### EntityType

```
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

#### Remarks

 Gets the entity type, which is [Position](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_Position).

### IsInPosition

 Gets or sets whether the position is currently open (in position).

```
public bool IsInPosition { get; set; }
```

#### Property Value

**bool**

### OpenVolume

 Gets or sets the open volume (unfilled quantity) of the financial instrument associated with this position.

```
public decimal OpenVolume { get; set; }
```

#### Property Value

**decimal**

### Parent

 Gets or sets the parent or container object associated with this position.

```
public object? Parent { get; set; }
```

#### Property Value

**object**

### PnlPercentType

 Calculate pnl percent from portfolio balance or position margin.

```
public PnlPercentType PnlPercentType { get; set; }
```

#### Property Value

**[PnlPercentType](ATAS.DataFeedsCore.PnlPercentType.md)**

### Portfolio

 Gets or sets the portfolio associated with this position.

```
public Portfolio Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### RealizedPnL

 Gets or sets the realized profit or loss associated with this position.

```
public decimal RealizedPnL { get; set; }
```

#### Property Value

**decimal**

### Risk

 Gets or sets information about marginal trading options.
Null if marginal trading is not supported.

```
public RiskInfo? Risk { get; set; }
```

#### Property Value

**[RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

### Security

 Gets or sets the security associated with this position.

```
public Security Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### SecurityId

 Gets or sets the unique identifier of the security associated with this position.

```
public string SecurityId { get; set; }
```

#### Property Value

**string**

### TPlusLimit

 Gets or sets the T+ limit associated with this position, if applicable.

```
[Browsable(false)]
public TPlusLimits? TPlusLimit { get; set; }
```

#### Property Value

**[TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)?**

### UnrealizedPnL

 Gets or sets the unrealized profit or loss associated with this position.

```
public decimal UnrealizedPnL { get; set; }
```

#### Property Value

**decimal**

### Volume

 Gets or sets the current volume of the position.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

#### Remarks

 Volume is positive for LONG positions and negative for SHORT.

## Methods

### Clone()

 Creates a deep copy of the current position.

```
public Position Clone()
```

#### Returns

**[Position](ATAS.DataFeedsCore.Position.md)**

 A new instance of the [Position](ATAS.DataFeedsCore.Position.md) class that is a copy of the current position.

### OnPropertyChanged(string)

 Raises the [PropertyChanged](ATAS.DataFeedsCore.Position.md#ATAS_DataFeedsCore_Position_PropertyChanged) event to notify subscribers that a property's value has changed.

```
protected void OnPropertyChanged(string name)
```

#### Parameters

**`name` string**

 The name of the property that changed.

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Events

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
