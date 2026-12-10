<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IIntCandle.html, scaricata il 2026-11-12 -->

# Interface IIntCandle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an interface for an integer-based candle.

```
public interface IIntCandle
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### Ask

 Ask price of the candle.

```
decimal Ask { get; set; }
```

#### Property Value

**decimal**

### BeginTime

 Starting time of the candle.

```
DateTime BeginTime { get; set; }
```

#### Property Value

**DateTime**

### Betweens

 Volume between bids and asks.

```
decimal Betweens { get; set; }
```

#### Property Value

**decimal**

### Bid

 Bid price of the candle.

```
decimal Bid { get; set; }
```

#### Property Value

**decimal**

### Close

 Close price of the candle.

```
int Close { get; set; }
```

#### Property Value

**int**

### Delta

 Delta value of the candle.

```
decimal Delta { get; }
```

#### Property Value

**decimal**

### High

 High price of the candle.

```
int High { get; set; }
```

#### Property Value

**int**

### LastTime

 Last time of the candle.

```
DateTime LastTime { get; set; }
```

#### Property Value

**DateTime**

### Low

 Low price of the candle.

```
int Low { get; set; }
```

#### Property Value

**int**

### MaxDelta

 Maximum delta value of the candle.

```
decimal MaxDelta { get; set; }
```

#### Property Value

**decimal**

### MaxOI

 Maximum open interest value of the candle.

```
decimal MaxOI { get; set; }
```

#### Property Value

**decimal**

### MinDelta

 Minimum delta value of the candle.

```
decimal MinDelta { get; set; }
```

#### Property Value

**decimal**

### MinOI

 Minimum open interest value of the candle.

```
decimal MinOI { get; set; }
```

#### Property Value

**decimal**

### OI

 Open interest of the candle.

```
decimal OI { get; set; }
```

#### Property Value

**decimal**

### Open

 Open price of the candle.

```
int Open { get; set; }
```

#### Property Value

**int**

### Ticks

 Ticks count of the candle.

```
int Ticks { get; set; }
```

#### Property Value

**int**

### VWAP

 Volume-weighted average price of the candle.

Added in ATAS 8.0.15.

```
decimal VWAP { get; }
```

#### Property Value

**decimal**

### Volume

 Volume of the candle.

```
decimal Volume { get; }
```

#### Property Value

**decimal**
