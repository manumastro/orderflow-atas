<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleSeriesRequest.html, scaricata il 2026-11-12 -->

# Class CandleSeriesRequest

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Describes a candle series to request: the timeframe and, optionally, another instrument.

Added in ATAS 8.0.15.

```
public class CandleSeriesRequest
```

**Inheritance**

 object

 CandleSeriesRequest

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

### CandleSeriesRequest()

```
public CandleSeriesRequest()
```

## Properties

### DaysToLoad

 History depth in trading days. Clamped by the host (1..30) and by the tariff.

```
public int DaysToLoad { get; init; }
```

#### Property Value

**int**

### ExoticTimeFrame

 A parameter-heavy aggregation type (RangeX/RangeXV/RangeZ/RangeUS/ReversalX).
When set, [TimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_TimeFrame) is ignored.

```
public ExoticCandleSeriesTimeFrame? ExoticTimeFrame { get; init; }
```

#### Property Value

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

### Instrument

 The instrument; null or empty means the chart's instrument. A plain string
(instrument code) converts implicitly.

```
public CandleSeriesInstrument? Instrument { get; init; }
```

#### Property Value

**[CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)?**

### TimeFrame

 The aggregation timeframe. Required unless [ExoticTimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_ExoticTimeFrame) is set.

```
public CandleSeriesTimeFrame TimeFrame { get; init; }
```

#### Property Value

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

### TradingSessionId

 Trading session id (the same ids the chart's session selector uses, including custom
sessions); null means the instrument's default session.

```
public long? TradingSessionId { get; init; }
```

#### Property Value

**long?**

## Methods

### ToString()

 Returns a short description of the request for logs: the instrument (`` when not set)
followed by [ExoticTimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_ExoticTimeFrame) when set, otherwise [TimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_TimeFrame).

```
public override string ToString()
```

#### Returns

**string**

 The description, e.g. `ESZ6 M5`.
