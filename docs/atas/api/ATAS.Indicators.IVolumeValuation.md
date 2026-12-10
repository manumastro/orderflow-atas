<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IVolumeValuation.html, scaricata il 2026-11-12 -->

# Interface IVolumeValuation

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Values traded volumes of one instrument in money (PLAT-5080).
Provided by the platform through [Valuation](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_Valuation).

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IVolumeValuation
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [VolumeValuationExtensions.TryGetDisplayFactor(IVolumeValuation?, out VolumeValueFactor)](ATAS.Indicators.VolumeValuationExtensions.md#ATAS_Indicators_VolumeValuationExtensions_TryGetDisplayFactor_ATAS_Indicators_IVolumeValuation_ATAS_Indicators_VolumeValueFactor__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### DisplayCurrency

 Currency selected in the platform settings for money values; null means the instrument currency.

```
string? DisplayCurrency { get; }
```

#### Property Value

**string**

### InstrumentCurrency

 Currency the instrument's notional value is denominated in (USDT for BTCUSDT, USD for ES, EUR for FDAX);
null when the platform cannot value the instrument.

```
string? InstrumentCurrency { get; }
```

#### Property Value

**string**

### ReferencePrice

 Last known price of the instrument, used to show volume thresholds in money and back; null when unknown.

```
decimal? ReferencePrice { get; }
```

#### Property Value

**decimal?**

### Version

 Incremented whenever an exchange rate, the display currency or the instrument model changes.
Lets callers cache factors cheaply.

```
int Version { get; }
```

#### Property Value

**int**

## Methods

### TryGetFactor(string?, out VolumeValueFactor)

 Gets the factor that converts the instrument's volume into money of `currency`.

```
bool TryGetFactor(string? currency, out VolumeValueFactor factor)
```

#### Parameters

**`currency` string**

 Target currency code; null or empty means the instrument currency (no exchange rate).

**`factor` [VolumeValueFactor](ATAS.Indicators.VolumeValueFactor.md)**

 The factor when available.

#### Returns

**bool**

 False when the instrument cannot be valued or no exchange rate to the currency is known.

## Events

### Changed

 Raised after [Version](ATAS.Indicators.IVolumeValuation.md#ATAS_Indicators_IVolumeValuation_Version) changes. May be raised on any thread.

```
event EventHandler? Changed
```

#### Event Type

**EventHandler**
