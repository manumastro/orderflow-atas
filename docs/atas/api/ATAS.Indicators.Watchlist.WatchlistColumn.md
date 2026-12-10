<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Watchlist.WatchlistColumn.html, scaricata il 2026-11-12 -->

# Class WatchlistColumn

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Watchlist](ATAS.Indicators.Watchlist.md)

**Assembly**
ATAS.Indicators.dll

 Base class of a Watchlist column written in a custom assembly. Derive from it, mark the class with
[WatchlistColumnAttribute](ATAS.Indicators.Watchlist.WatchlistColumnAttribute.md) and give it a public parameterless constructor. The column computes the
cell of one instrument: the platform creates one instance per Watchlist row, attaches it to the row's
instrument, feeds it the instrument data and shows what the column publishes in [Value](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Value).

Not in ATAS 8.0.15 yet: available from the next version.

```
[Obfuscation(Feature = "renaming", ApplyToMembers = true, Exclude = true)]
public abstract class WatchlistColumn
```

**Inheritance**

 object

 WatchlistColumn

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

The platform never calls one instance concurrently: the data callbacks and the timer are serialized (all rows of a
column share one lock), so the column needs no locks for its own fields. They are delivered on a platform thread
shortly after the data arrives, never on the thread of the data feed, and never while the Watchlist is drawn.

The column does not draw: it publishes a [WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md) (text, optional sort number and colors)
and the platform draws, sorts and selects the cells like the built-in ones, identically in %ATAS and %ATAS X.

Public read/write properties are the column settings: they are saved with the workspace and the Watchlist lists
and restored into every row instance before [OnInitialize()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnInitialize).

If an override throws, the platform logs the exception, releases every instance of the column ([OnDispose()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnDispose))
and shows the error in the column header; hiding and showing the column, or loading the layout again, starts new
instances with the saved settings.

## Constructors

### WatchlistColumn()

 Initializes the column. The platform creates it with its parameterless constructor; the column is attached to
its row afterwards, so do not use the platform services here.

```
protected WatchlistColumn()
```

## Properties

### Instrument

 The instrument of the row. Available from [OnInitialize()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnInitialize) on. [TimeZone](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZone) /
[TimeZoneOffset](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZoneOffset) are the time zone set for the instrument in the platform, as chart
indicators of the instrument get them (read when the instance is attached to the row).

```
protected IInstrumentInfo Instrument { get; }
```

#### Property Value

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

#### Exceptions

**InvalidOperationException**

 The column is not attached to a row yet.

### IsAttached

 True once the column is attached to a row ([Instrument](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Instrument) is available).

```
protected bool IsAttached { get; }
```

#### Property Value

**bool**

### Value

 The cell the Watchlist shows for the row; `null` (the default) shows an empty cell. Assign a new value
whenever the content changes: the platform redraws the Watchlist on its next update.

```
protected WatchlistCellValue? Value { get; set; }
```

#### Property Value

**[WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md)**

## Methods

### OnBestBidAskChanged(MarketDataArg)

 The best bid or the best ask changed ([DataType](ATAS.Indicators.MarketDataArg.md#ATAS_Indicators_MarketDataArg_DataType) tells which). The latest value is
delivered: changes that happen faster than the platform delivers them are merged.

```
protected virtual void OnBestBidAskChanged(MarketDataArg bestPrice)
```

#### Parameters

**`bestPrice` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### OnDispose()

 The platform stops using this instance: the column was hidden, its row or the column was removed, the Watchlist was
closed (also when the workspace is switched or the platform exits), the column was stopped by an error, the tariff no
longer allows custom columns, its settings were replaced as a whole, or the assembly was reloaded. Called exactly
once for every instance whose constructor completed, even if [OnInitialize()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnInitialize) was not reached or threw.
Release what the instance created (timers, files, subscriptions to your own services, native resources) here; no
other method is called afterwards. An exception thrown here is logged and ignored.

```
protected virtual void OnDispose()
```

### OnInitialize()

 Called once per instance when it is attached to its row, after the saved settings were restored.
[Instrument](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Instrument) is available from here on. The current statistics of the instrument follow in
[OnSummaryChanged(InstrumentDailySummary)](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnSummaryChanged_ATAS_Indicators_InstrumentDailySummary_) right after [OnSettingsChanged()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnSettingsChanged), when the feed has reported them.

```
protected virtual void OnInitialize()
```

### OnNewTrades(IReadOnlyList)

 New trades of the instrument, oldest first. Do not keep the list: it belongs to this call.

```
protected virtual void OnNewTrades(IReadOnlyList trades)
```

#### Parameters

**`trades` IReadOnlyList**

### OnSettingsChanged()

 Called after [OnInitialize()](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_OnInitialize); reserved for setting changes made by the user.

```
protected virtual void OnSettingsChanged()
```

### OnSummaryChanged(InstrumentDailySummary)

 The exchange statistics of the instrument (day open/high/low, volume, previous close, …) changed. The latest
value is delivered: changes that happen faster than the platform delivers them are merged.

```
protected virtual void OnSummaryChanged(InstrumentDailySummary summary)
```

#### Parameters

**`summary` [InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)**

### OnTimer()

 Called about once per second for every row while the column is shown.

```
protected virtual void OnTimer()
```
