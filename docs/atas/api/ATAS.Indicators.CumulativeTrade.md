<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CumulativeTrade.html, scaricata il 2026-11-12 -->

# Class CumulativeTrade

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a cumulative trade, which is a trade that includes multiple prints or executions.

```
public class CumulativeTrade
```

**Inheritance**

 object

 CumulativeTrade

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.IsEqual(CumulativeTrade, CumulativeTrade)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_IsEqual_ATAS_Indicators_CumulativeTrade_ATAS_Indicators_CumulativeTrade_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### CumulativeTrade()

```
public CumulativeTrade()
```

## Properties

### Direction

 Gets or sets the trade direction (Buy or Sell).

```
public TradeDirection Direction { get; set; }
```

#### Property Value

**[TradeDirection](ATAS.Indicators.TradeDirection.md)**

### FirstPrice

 Gets or sets the first price of the trade.

```
public decimal FirstPrice { get; set; }
```

#### Property Value

**decimal**

### Lastprice

 Gets or sets the last price of the trade.

```
public decimal Lastprice { get; set; }
```

#### Property Value

**decimal**

### NewAsk

 Gets or sets the best ask after the trade.

```
public MarketDataArg NewAsk { get; set; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### NewBid

 Gets or sets the best bid after the trade.

```
public MarketDataArg NewBid { get; set; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### PreviousAsk

 Gets or sets the best ask before the trade.

```
public MarketDataArg PreviousAsk { get; set; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### PreviousBid

 Gets or sets the best bid before the trade.

```
public MarketDataArg PreviousBid { get; set; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### Ticks

 Gets or sets the list of individual ticks ([MarketDataArg](ATAS.Indicators.MarketDataArg.md)) included in the cumulative trade.

```
public List Ticks { get; set; }
```

#### Property Value

**List**

### Time

 Gets or sets the time of the trade.

```
public DateTime Time { get; set; }
```

#### Property Value

**DateTime**

### Volume

 Gets or sets the cumulative volume of the trade.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### ToString()

 Returns a string representation of the [CumulativeTrade](ATAS.Indicators.CumulativeTrade.md) object.

```
public override string ToString()
```

#### Returns

**string**

 A string containing the trade information.
