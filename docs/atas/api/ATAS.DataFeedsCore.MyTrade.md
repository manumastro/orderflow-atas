<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MyTrade.html, scaricata il 2026-11-12 -->

# Class MyTrade

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a trade entity in the system.

```
public class MyTrade : IEntity
```

**Inheritance**

 object

 MyTrade

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.IsReplay(MyTrade)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsReplay_ATAS_DataFeedsCore_MyTrade_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### MyTrade()

```
public MyTrade()
```

## Properties

### AccountID

 Gets or sets the account ID associated with the trade.

```
public string? AccountID { get; set; }
```

#### Property Value

**string**

### BrokerCommission

 Commission as the broker reported or priced it, regardless of what the user sees in
[Commission](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_Commission) (PLAT-4891): a connector that computes the fee from the broker's rate
only on demand (Rithmic RMS) still fills this one. Null when the broker gave nothing.

Not in ATAS 8.0.15 yet: available from the next version.

```
public decimal? BrokerCommission { get; set; }
```

#### Property Value

**decimal?**

### Commission

 Gets or sets the commission amount of the trade.

```
public decimal? Commission { get; set; }
```

#### Property Value

**decimal?**

### CommissionCurrency

 Gets or sets the currency of the commission for the trade.

```
public string? CommissionCurrency { get; set; }
```

#### Property Value

**string**

### CommissionSource

 Where [Commission](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_Commission) came from. Set by the platform when the trade is registered.

Not in ATAS 8.0.15 yet: available from the next version.

```
public CommissionSource CommissionSource { get; set; }
```

#### Property Value

**[CommissionSource](ATAS.DataFeedsCore.CommissionSource.md)**

### EntityType

```
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

#### Remarks

 Gets the entity type, which is [MyTrade](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_MyTrade).

### Id

 Gets or sets the unique ID of the trade.

```
public string Id { get; set; }
```

#### Property Value

**string**

### IsMaker

 Gets or sets whether the trade is a maker trade.

```
public bool? IsMaker { get; set; }
```

#### Property Value

**bool?**

### IsNew

 Gets or sets a flag indicating whether the trade is new.

```
public bool IsNew { get; set; }
```

#### Property Value

**bool**

### OpenVolume

 Gets or sets the open volume of the trade.

```
public decimal OpenVolume { get; set; }
```

#### Property Value

**decimal**

### Order

 Gets or sets the order associated with the trade.

```
public Order? Order { get; set; }
```

#### Property Value

**[Order](ATAS.DataFeedsCore.Order.md)**

### OrderDirection

 Gets or sets the direction of the order (Buy or Sell) associated with the trade.

```
public OrderDirections OrderDirection { get; set; }
```

#### Property Value

**[OrderDirections](ATAS.DataFeedsCore.OrderDirections.md)**

### OrderId

 Gets or sets the ID of the order associated with the trade.

```
public string OrderId { get; set; }
```

#### Property Value

**string**

### Parent

 Gets or sets the parent object associated with the trade.

```
public object? Parent { get; set; }
```

#### Property Value

**object**

### Portfolio

 Gets or sets the portfolio associated with the trade.

```
public Portfolio? Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### Price

 Gets or sets the price at which the trade was executed.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Route

 Gets or sets the route associated with the trade.

```
public string Route { get; set; }
```

#### Property Value

**string**

### Security

 Gets or sets the security associated with the trade.

```
public Security? Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### SecurityId

 Gets or sets the security ID associated with the trade.

```
public string? SecurityId { get; set; }
```

#### Property Value

**string**

### Time

 Gets or sets the timestamp of the trade.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Volume

 Gets or sets the volume of the trade.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### Clone()

 Creates a shallow copy of the trade; the order, security and portfolio references are shared.
Because the [Volume](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_Volume) setter also sets [OpenVolume](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_OpenVolume), the copy's [OpenVolume](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_OpenVolume) equals [Volume](ATAS.DataFeedsCore.MyTrade.md#ATAS_DataFeedsCore_MyTrade_Volume).

```
public MyTrade Clone()
```

#### Returns

**[MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 The copy.

### Display()

 Returns a compact description of the trade for logs: ID, direction, time (`yyyy.MM.dd HH:mm:ss.fff`), volume and price.

```
public string Display()
```

#### Returns

**string**

 The description in the form `Id Direction Time VolumexPrice`.

### OnPropertyChanged(string)

 Notifies subscribers that a property value has changed.

```
protected void OnPropertyChanged(string name)
```

#### Parameters

**`name` string**

 The name of the property that changed.

### ToString()

 Returns the order ID, external order ID, trade ID, direction, security, price and volume of the trade.

```
public override string ToString()
```

#### Returns

**string**

## Events

### PropertyChanged

 Raised when a property of the trade changes.

```
 Added in ATAS 8.0.15.

```

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
