<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IInstrumentInfo.html, scaricata il 2026-11-12 -->

# Interface IInstrumentInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface representing instrument information.

```
public interface IInstrumentInfo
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

### Exchange

 Gets the name of the exchange where the instrument is traded.

```
string Exchange { get; }
```

#### Property Value

**string**

### Instrument

 Gets the name of the instrument.

```
string Instrument { get; }
```

#### Property Value

**string**

### TickSize

 Gets the tick size of the instrument, which is the minimum price movement.

```
decimal TickSize { get; }
```

#### Property Value

**decimal**

### TimeZone

 Gets the time zone of the instrument, rounded to whole hours.
For fractional zones (e.g. UTC+5:30) use [TimeZoneOffset](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZoneOffset).

```
int TimeZone { get; }
```

#### Property Value

**int**

### TimeZoneOffset

 Gets the minute-precision UTC offset applied to the instrument's times.
Supports fractional zones such as UTC+5:30.
The default implementation falls back to the whole-hour [TimeZone](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZone) value,
so pre-existing third-party implementations keep compiling.

Added in ATAS 8.0.15.

```
TimeSpan TimeZoneOffset { get; }
```

#### Property Value

**TimeSpan**

### Valuation

 Gets the service that values the instrument's volumes in money (PLAT-5080),
or null when the host does not provide one.
The default implementation returns null, so pre-existing third-party implementations keep compiling.

Not in ATAS 8.0.15 yet: available from the next version.

```
IVolumeValuation? Valuation { get; }
```

#### Property Value

**[IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**
