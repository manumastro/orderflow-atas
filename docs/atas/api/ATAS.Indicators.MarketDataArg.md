<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MarketDataArg.html, scaricata il 2026-11-12 -->

# Class MarketDataArg

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a data point in the market.

```
public class MarketDataArg : IEntity
```

**Inheritance**

 object

 MarketDataArg

**Implements**

 [IEntity](ATAS.DataFeedsCore.IEntity.md)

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

### MarketDataArg()

 Initializes a new instance of the [MarketDataArg](ATAS.Indicators.MarketDataArg.md) class.

```
public MarketDataArg()
```

## Properties

### AggressorExchangeOrderId

 Gets or sets the aggressor exchange order id (see the [ExchangeOrderId](ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ExchangeOrderId) property) associated with this trade.

```
public long? AggressorExchangeOrderId { get; set; }
```

#### Property Value

**long?**

### DataType

 Type of the market data (Bid, Ask, or Trade).

```
public MarketDataType DataType { get; set; }
```

#### Property Value

**[MarketDataType](ATAS.Indicators.MarketDataType.md)**

### Direction

 Trade direction of the market data (Buy, Sell, or Between).

```
public TradeDirection Direction { get; set; }
```

#### Property Value

**[TradeDirection](ATAS.Indicators.TradeDirection.md)**

### ExchangeOrderId

 Gets or sets the exchange order id (see the [ExchangeOrderId](ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ExchangeOrderId) property) associated with this trade.

```
public long? ExchangeOrderId { get; set; }
```

#### Property Value

**long?**

### IsAsk

 Gets a value indicating whether the market data is of type Ask.

```
public bool IsAsk { get; }
```

#### Property Value

**bool**

### IsBid

 Gets a value indicating whether the market data is of type Bid.

```
public bool IsBid { get; }
```

#### Property Value

**bool**

### OpenInterest

 Open interest associated with the market data.

```
public decimal OpenInterest { get; set; }
```

#### Property Value

**decimal**

### OriginPrice

 Original, not scaled price of the market data.

```
public decimal OriginPrice { get; set; }
```

#### Property Value

**decimal**

### Price

 Price of the market data.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Time

 Time at which the market data occurred.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Volume

 Volume associated with the market data.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**
