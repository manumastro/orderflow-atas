<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MarketDepth.html, scaricata il 2026-11-12 -->

# Class MarketDepth

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents a market depth entry.

```
public class MarketDepth : IEntity, IMarketDepth
```

**Inheritance**

 object

 MarketDepth

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

 [IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md)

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

### MarketDepth()

 Initializes a new instance of the [MarketDepth](ATAS.DataFeedsCore.MarketDepth.md) class.

```
public MarketDepth()
```

## Properties

### ECN

 Gets or sets the Electronic Communication Network (ECN) associated with the market depth entry.

```
public string ECN { get; set; }
```

#### Property Value

**string**

### EntityType

 Gets the entity type, which is [MarketDepth](ATAS.DataFeedsCore.EntityType.md#ATAS_DataFeedsCore_EntityType_MarketDepth).

```
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### IsAsk

 Gets a value indicating whether the market depth entry represents an ask (sell) order.

```
public bool IsAsk { get; }
```

#### Property Value

**bool**

### IsBid

 Gets a value indicating whether the market depth entry represents a bid (buy) order.

```
public bool IsBid { get; }
```

#### Property Value

**bool**

### OrdersCount

 Gets or sets the number of orders at the market depth entry.

```
public int OrdersCount { get; set; }
```

#### Property Value

**int**

### Price

 Gets or sets the price of the market depth entry.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Security

 Gets or sets the security associated with the market depth entry.

```
public Security Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### Time

 Gets or sets the date and time of the market depth entry.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Type

 Gets or sets the market data type of the market depth entry.

```
public MarketDataType Type { get; set; }
```

#### Property Value

**[MarketDataType](ATAS.DataFeedsCore.MarketDataType.md)**

### Volume

 Gets or sets the volume of the market depth entry.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### Clone()

 Creates a new instance of the [IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md) interface that is a copy of the current instance.

```
public IMarketDepth Clone()
```

#### Returns

**[IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md)**

 A new instance that is a copy of the current instance.

### ToString()

 Returns a string representation of the market depth entry.

```
public override string ToString()
```

#### Returns

**string**

 A string containing the date and time, market data type, price, volume, and security of the market depth entry.
