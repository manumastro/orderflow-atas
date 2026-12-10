<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ICandleSeriesSubscription.html, scaricata il 2026-11-12 -->

# Interface ICandleSeriesSubscription

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A live candle series: history plus live updates. Implements [ICandleCreator](ATAS.Indicators.ICandleCreator.md),
so it plugs directly into [CandlePartSeries](ATAS.Indicators.CandlePartSeries.md) (and through it into nested
indicators' SourceDataSeries). Dispose to release.

The per-candle events cover LIVE updates only: history snapshots (initial load, reloads)
are applied silently to [Candles](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_Candles) and signalled by
[Reloaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Reloaded) - re-read the list there instead of expecting
[OnNewCandle](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnNewCandle) per historical candle.

Threading: [OnNewCandle](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnNewCandle), [OnRemoveCandle](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnRemoveCandle)
and [OnCandleChanged](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnCandleChanged) fire on the SOURCE instrument's
data-processing thread — for another instrument this is a different thread than the chart's
own callbacks. Handlers must be fast (a slow handler stalls that instrument's data pipeline);
use [DoActionInGuiThread(Action)](ATAS.Indicators.IIndicatorDataProvider.md#ATAS_Indicators_IIndicatorDataProvider_DoActionInGuiThread_System_Action_) for UI work.
[Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded) continuations run by normal task-scheduling rules (thread pool),
not on the source thread. Read [Candles](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_Candles) from the candle events
(or copy a snapshot there) — the list is appended on the source thread.

Added in ATAS 8.0.15.

```
public interface ICandleSeriesSubscription : ICandleCreator
```

**Inherited Members**

 [ICandleCreator.Name](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_Name)

 [ICandleCreator.Candles](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_Candles)

 [ICandleCreator.OnNewCandle](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnNewCandle)

 [ICandleCreator.OnRemoveCandle](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnRemoveCandle)

 [ICandleCreator.OnCandleChanged](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_OnCandleChanged)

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

### Instrument

 The resolved instrument name (chart's instrument when
[Instrument](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_Instrument) is null or empty).

```
string Instrument { get; }
```

#### Property Value

**string**

### IsLoaded

 True when history is loaded and live updates are flowing.

```
bool IsLoaded { get; }
```

#### Property Value

**bool**

### Loaded

 Completes when history is loaded and live updates are flowing; faults with the load
error otherwise. Replaced with a new task when the source resets (reconnect/rollover)
and the series reloads.

```
Task Loaded { get; }
```

#### Property Value

**Task**

### Request

 The request this subscription was created from.

```
CandleSeriesRequest Request { get; }
```

#### Property Value

**[CandleSeriesRequest](ATAS.Indicators.CandleSeriesRequest.md)**

## Methods

### GetCandleByTime(DateTime)

 The last candle that had started at or before the given time, or null when the series
has no such candle. Binary search; call from a candle event or the chart's calculation
callbacks (the list is appended on the source instrument's data thread).

LOOKAHEAD WARNING: the returned candle may still have been FORMING at
`time` - on historical data its OHLCV are the final values, which
were not known at that moment. An indicator that reads them for historical chart bars
looks into the future and will repaint (its historical and live values diverge).
For historical calculations use [GetClosedCandleByTime(DateTime)](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_GetClosedCandleByTime_System_DateTime_); use this method
for the live forming value only.

```
IndicatorCandle? GetCandleByTime(DateTime time)
```

#### Parameters

**`time` DateTime**

#### Returns

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

### GetClosedCandleByTime(DateTime)

 The last candle that was already CLOSED at the given time (its successor had started
at or before `time`), or null when the series has no such candle.
This is the anti-repaint lookup for historical calculations: the returned candle's
values were fully known at `time`, so historical and live results
match. Conservative by construction - a candle is only considered closed once the
next one exists. Same threading rules as [GetCandleByTime(DateTime)](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_GetCandleByTime_System_DateTime_).

```
IndicatorCandle? GetClosedCandleByTime(DateTime time)
```

#### Parameters

**`time` DateTime**

#### Returns

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

### LoadMoreHistoryAsync(int)

 Deepens the loaded history to at least the given number of trading days without
resubscribing. The returned task is the new [Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded). No-op (returns the
current [Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded)) when the series is already at least that deep.
The host clamps the depth the same way as the initial request.

```
Task LoadMoreHistoryAsync(int days)
```

#### Parameters

**`days` int**

#### Returns

**Task**

## Events

### Reloaded

 Raised every time the series content is rebuilt: after the initial history load AND
after automatic reloads (source reset on reconnect/rollover/replay transitions,
deeper history). Consumers should re-read [Candles](ATAS.Indicators.ICandleCreator.md#ATAS_Indicators_ICandleCreator_Candles)
and recalculate - the [Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded) task instance is replaced on reloads, so a
one-shot continuation on it misses them. When a reload FAILED the series is empty and
[Loaded](ATAS.Indicators.ICandleSeriesSubscription.md#ATAS_Indicators_ICandleSeriesSubscription_Loaded) is faulted with the reason. A handler attached after the series
is already loaded is invoked immediately (replay-on-attach), so this event alone is
sufficient to drive a consumer. Threading: fires on background/data threads, and on
the attaching thread for the replay-on-attach delivery - never assume the UI thread.

```
event Action? Reloaded
```

#### Event Type

**Action**
