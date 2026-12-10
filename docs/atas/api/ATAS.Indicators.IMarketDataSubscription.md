<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IMarketDataSubscription.html, scaricata il 2026-11-12 -->

# Interface IMarketDataSubscription

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A live market-data subscription for one instrument. Dispose to release.

Threading: every event fires on the SOURCE instrument's data-processing thread - for
another instrument this is a different thread than the chart's own callbacks. Handlers
must be fast (a slow handler stalls that instrument's data pipeline); use
[DoActionInGuiThread(Action)](ATAS.Indicators.IIndicatorDataProvider.md#ATAS_Indicators_IIndicatorDataProvider_DoActionInGuiThread_System_Action_) for UI work.

Added in ATAS 8.0.15.

```
public interface IMarketDataSubscription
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

### BestAsk

 The latest best ask, when known.

```
MarketDataArg? BestAsk { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### BestBid

 The latest best bid, when known.

```
MarketDataArg? BestBid { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### Instrument

 The resolved instrument name.

```
string Instrument { get; }
```

#### Property Value

**string**

### IsLoaded

 True when the feed is established.

```
bool IsLoaded { get; }
```

#### Property Value

**bool**

### Loaded

 Completes when the feed subscription is established and the current best bid/ask
(when the feed already knows them) are cached in [BestBid](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_BestBid)/[BestAsk](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_BestAsk);
faults with the error otherwise. Event handlers receive the cached best prices via
the [BestBidAskChanged](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_BestBidAskChanged) replay-on-attach, not through this task.
A failed feed subscription is retried when a new subscription for the instrument is
created; this property then returns the new attempt's task.

```
Task Loaded { get; }
```

#### Property Value

**Task**

### Request

 The request this subscription was created from.

```
MarketDataSubscriptionRequest Request { get; }
```

#### Property Value

**[MarketDataSubscriptionRequest](ATAS.Indicators.MarketDataSubscriptionRequest.md)**

## Methods

### GetMarketDepthSnapshot()

 The current order book snapshot (bids and asks). Returns an empty sequence when the
subscription was created without [MarketDepth](ATAS.Indicators.MarketDataSubscriptionTypes.md#ATAS_Indicators_MarketDataSubscriptionTypes_MarketDepth).

```
IEnumerable GetMarketDepthSnapshot()
```

#### Returns

**IEnumerable**

## Events

### BestBidAskChanged

 Best bid or ask change. Requires [BestBidAsk](ATAS.Indicators.MarketDataSubscriptionTypes.md#ATAS_Indicators_MarketDataSubscriptionTypes_BestBidAsk).
A newly attached handler is invoked immediately with the cached best bid and ask
(when known) - on the attaching thread - so it does not wait for the next live quote.

```
event Action? BestBidAskChanged
```

#### Event Type

**Action**

### MarketDepthsChanged

 Market depth changes (batched; Volume == 0 means the level was removed).
Requires [MarketDepth](ATAS.Indicators.MarketDataSubscriptionTypes.md#ATAS_Indicators_MarketDataSubscriptionTypes_MarketDepth).

```
event Action>? MarketDepthsChanged
```

#### Event Type

**Action>**

### NewTrades

 New trades of the instrument (batched). Requires [Trades](ATAS.Indicators.MarketDataSubscriptionTypes.md#ATAS_Indicators_MarketDataSubscriptionTypes_Trades).

```
event Action>? NewTrades
```

#### Event Type

**Action>**
