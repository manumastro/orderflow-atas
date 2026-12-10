<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MarketByOrder.html, scaricata il 2026-11-12 -->

# Class MarketByOrder

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Market by Order (MBO) describes an order-based data feed that provides the ability to view individual
queue position, full depth of book and the size of individual orders at each price level.

```
public class MarketByOrder : IEntity
```

**Inheritance**

 object

 MarketByOrder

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

### MarketByOrder()

```
public MarketByOrder()
```

## Properties

### ExchangeOrderId

 Exchange order id of this order.

```
public long ExchangeOrderId { get; set; }
```

#### Property Value

**long**

### Flags

 Batch boundary markers, when the feed delivers atomic batches.

Not in ATAS 8.0.15 yet: available from the next version.

```
public MarketByOrderFlags Flags { get; set; }
```

#### Property Value

**[MarketByOrderFlags](ATAS.DataFeedsCore.MarketByOrderFlags.md)**

### Price

 Price associated with this order.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Priority

 Priority of this order in the exchange's matching engine queue.

```
public long Priority { get; set; }
```

#### Property Value

**long**

### Reason

 Why the row changed. Stays [Unknown](ATAS.DataFeedsCore.MarketByOrderReason.md#ATAS_DataFeedsCore_MarketByOrderReason_Unknown) unless the feed states it.

Not in ATAS 8.0.15 yet: available from the next version.

```
public MarketByOrderReason Reason { get; set; }
```

#### Property Value

**[MarketByOrderReason](ATAS.DataFeedsCore.MarketByOrderReason.md)**

### ReceivedTime

 UTC time the platform received the row. Stamped by the connector base when left default.

Not in ATAS 8.0.15 yet: available from the next version.

```
public DateTime ReceivedTime { get; set; }
```

#### Property Value

**DateTime**

### Security

 Gets or sets the security associated with the market by order entry.

```
public Security? Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### Side

 Side of the order.

```
public MarketDataType Side { get; set; }
```

#### Property Value

**[MarketDataType](ATAS.DataFeedsCore.MarketDataType.md)**

### SourceTimeNs

 Gets or sets the exchange (source) time of the entry in nanoseconds since the Unix epoch (UTC).
Keeps the sub-tick precision [Time](ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Time) cannot hold; 0 when the feed does not provide it.

Not in ATAS 8.0.15 yet: available from the next version.

```
public long SourceTimeNs { get; set; }
```

#### Property Value

**long**

### Time

 Gets or sets the date and time of the market by order entry.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Type

 Type of market by order update.

```
public MarketByOrderUpdateTypes Type { get; set; }
```

#### Property Value

**[MarketByOrderUpdateTypes](ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md)**

### Volume

 Volume associated with this order.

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
