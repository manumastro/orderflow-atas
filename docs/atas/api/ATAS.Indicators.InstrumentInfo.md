<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.InstrumentInfo.html, scaricata il 2026-11-12 -->

# Class InstrumentInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Implementation of the [IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md) interface representing instrument information.

```
public class InstrumentInfo : IInstrumentInfo
```

**Inheritance**

 object

 InstrumentInfo

**Implements**

 [IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)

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

### InstrumentInfo(string, string, decimal, int)

 Constructor to create an [InstrumentInfo](ATAS.Indicators.InstrumentInfo.md) object with the specified parameters.

```
public InstrumentInfo(string instrument, string exchange, decimal tickSize, int timeZone)
```

#### Parameters

**`instrument` string**

 The name of the instrument.

**`exchange` string**

 The name of the exchange where the instrument is traded.

**`tickSize` decimal**

 The tick size of the instrument (minimum price movement).

**`timeZone` int**

 The time zone associated with the instrument.

## Properties

### Exchange

 Gets the name of the exchange where the instrument is traded.

```
public string Exchange { get; }
```

#### Property Value

**string**

### Instrument

 Gets the name of the instrument.

```
public string Instrument { get; }
```

#### Property Value

**string**

### TickSize

 Gets the tick size of the instrument, which is the minimum price movement.

```
public decimal TickSize { get; }
```

#### Property Value

**decimal**

### TimeZone

 Gets the time zone of the instrument, rounded to whole hours.
For fractional zones (e.g. UTC+5:30) use [TimeZoneOffset](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZoneOffset).

```
public int TimeZone { get; set; }
```

#### Property Value

**int**

### TimeZoneOffset

 Gets or sets the minute-precision UTC offset applied to the instrument's times
(supports fractional zones such as UTC+5:30). This is the authoritative value;
[TimeZone](ATAS.Indicators.InstrumentInfo.md#ATAS_Indicators_InstrumentInfo_TimeZone) is a rounded whole-hour view of it.

Added in ATAS 8.0.15.

```
public TimeSpan TimeZoneOffset { get; set; }
```

#### Property Value

**TimeSpan**

### Valuation

 Gets or sets the service that values the instrument's volumes in money; null when not available.

Not in ATAS 8.0.15 yet: available from the next version.

```
public IVolumeValuation? Valuation { get; set; }
```

#### Property Value

**[IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**
