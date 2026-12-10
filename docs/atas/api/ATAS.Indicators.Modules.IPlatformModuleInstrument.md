<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.IPlatformModuleInstrument.html, scaricata il 2026-11-12 -->

# Interface IPlatformModuleInstrument

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 An instrument a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) asked for in addition to the one selected in its panel
([AddInstrument(string, string?, bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_AddInstrument_System_String_System_String_System_Boolean_)): what it is and the latest market data delivered to the module.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface IPlatformModuleInstrument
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

## Remarks

 Like the members of [IPlatformModuleContext](ATAS.Indicators.Modules.IPlatformModuleContext.md), the data members return the state as of the last data
delivered to the module and do not change while one of its methods runs.

## Properties

### BestAsk

 Best ask (price and volume), or `null` while unknown.

```
MarketDataArg? BestAsk { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### BestBid

 Best bid (price and volume), or `null` while unknown.

```
MarketDataArg? BestBid { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### HasDepth

 True if the module asked for the order book of the instrument.

```
bool HasDepth { get; }
```

#### Property Value

**bool**

### Id

 The identifier of the instrument in the platform: an opaque text that stays the same between runs of the
platform. A module that keeps its instruments in its settings saves this and passes it to
[AddInstrument(string, string?, bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_AddInstrument_System_String_System_String_System_Boolean_) again.

```
string Id { get; }
```

#### Property Value

**string**

### Instrument

 The instrument: name, exchange, tick size and the time zone set for it in the platform.

```
IInstrumentInfo Instrument { get; }
```

#### Property Value

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

### IsDelayed

 True for an instrument of a delayed data source (its data comes with a delay, typically 15 minutes).

```
bool IsDelayed { get; }
```

#### Property Value

**bool**

### LastTrade

 The last trade of the instrument delivered to the module, or `null` while there was none.

```
MarketDataArg? LastTrade { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### State

 What the platform currently does with the instrument.

```
PlatformModuleInstrumentState State { get; }
```

#### Property Value

**[PlatformModuleInstrumentState](ATAS.Indicators.Modules.PlatformModuleInstrumentState.md)**

### Summary

 The exchange statistics of the instrument, or `null` while the data feed has not reported them.

```
InstrumentDailySummary? Summary { get; }
```

#### Property Value

**[InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)**

## Methods

### FormatPrice(decimal)

 Formats a price with the number of decimals of the instrument tick size.

```
string FormatPrice(decimal price)
```

#### Parameters

**`price` decimal**

#### Returns

**string**

### GetDepth(bool)

 The bid (`isAsk` = false) or ask levels of the order book, best first (copies), as of the
delivered depth changes. Empty unless the instrument was added with the order book ([HasDepth](ATAS.Indicators.Modules.IPlatformModuleInstrument.md#ATAS_Indicators_Modules_IPlatformModuleInstrument_HasDepth)).

```
IReadOnlyList GetDepth(bool isAsk)
```

#### Parameters

**`isAsk` bool**

#### Returns

**IReadOnlyList**
