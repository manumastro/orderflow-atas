<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Trade.html, scaricata il 2026-11-12 -->

# Class Trade

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents an tick on a financial exchange.

```
public class Trade : IEntity
```

**Inheritance**

 object

 Trade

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

### Trade()

 Initializes a new instance of the [Trade](ATAS.DataFeedsCore.Trade.md) class.

```
public Trade()
```

## Properties

### AggressorExchangeOrderId

 Gets or sets the aggressor exchange order id (see the [ExchangeOrderId](ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ExchangeOrderId) property) associated with this trade.

```
public long? AggressorExchangeOrderId { get; set; }
```

#### Property Value

**long?**

### ECN

 Gets or sets the Electronic Communication Network (ECN) associated with the trade entry.

```
public string ECN { get; set; }
```

#### Property Value

**string**

### EntityType

 Gets the type of the entity.

```
public EntityType EntityType { get; }
```

#### Property Value

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

### ExchangeOrderId

 Gets or sets the exchange order id (see the [ExchangeOrderId](ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ExchangeOrderId) property) associated with this trade.

```
public long? ExchangeOrderId { get; set; }
```

#### Property Value

**long?**

### Id

 Gets or sets the id of the trade.

```
public long Id { get; set; }
```

#### Property Value

**long**

### MatchEventId

 Gets or sets the identifier of the exchange matching event this fill belongs to.
Fills sharing the value were produced by one match cycle - an aggressor's sweep
together with any stop orders it triggered. Null when the feed does not convey
match-event boundaries.

Not in ATAS 8.0.15 yet: available from the next version.

```
public long? MatchEventId { get; set; }
```

#### Property Value

**long?**

### OpenInterest

 Gets or sets the open interest associated with this trade.

```
public decimal OpenInterest { get; set; }
```

#### Property Value

**decimal**

### OrderDirection

 Gets or sets the side of the trade.

```
public TradeDirection OrderDirection { get; set; }
```

#### Property Value

**[TradeDirection](ATAS.DataFeedsCore.TradeDirection.md)**

### Price

 Gets or sets the price associated with this trade.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Security

 Gets or sets the security associated with the trade entry.

```
public Security Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### SourceTimeNs

 Gets or sets the exchange (source) time of the trade in nanoseconds since the Unix epoch (UTC).
Keeps the sub-tick precision [Time](ATAS.DataFeedsCore.Trade.md#ATAS_DataFeedsCore_Trade_Time) cannot hold; 0 when the feed does not provide it.

Not in ATAS 8.0.15 yet: available from the next version.

```
public long SourceTimeNs { get; set; }
```

#### Property Value

**long**

### Time

 Gets or sets the date and time of the trade entry.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Volume

 Gets or sets the volume associated with this trade.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### ToString()

```
public override string ToString()
```

#### Returns

**string**
