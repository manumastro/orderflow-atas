<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MarketDataSubscriptionRequest.html, scaricata il 2026-11-12 -->

# Class MarketDataSubscriptionRequest

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Describes a live market-data subscription: the instrument and the data kinds.

Added in ATAS 8.0.15.

```
public class MarketDataSubscriptionRequest
```

**Inheritance**

 object

 MarketDataSubscriptionRequest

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

### MarketDataSubscriptionRequest()

```
public MarketDataSubscriptionRequest()
```

## Properties

### Instrument

 The instrument; null or empty means the chart's instrument. A plain string
(instrument code) converts implicitly.

```
public CandleSeriesInstrument? Instrument { get; init; }
```

#### Property Value

**[CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)?**

### Types

 Requested data kinds.

```
public MarketDataSubscriptionTypes Types { get; init; }
```

#### Property Value

**[MarketDataSubscriptionTypes](ATAS.Indicators.MarketDataSubscriptionTypes.md)**

## Methods

### ToString()

 Returns a short description of the request for logs: the instrument (`` when not set)
followed by the requested [Types](ATAS.Indicators.MarketDataSubscriptionRequest.md#ATAS_Indicators_MarketDataSubscriptionRequest_Types).

```
public override string ToString()
```

#### Returns

**string**

 The description, e.g. `ESZ6 Trades, BestBidAsk`.
