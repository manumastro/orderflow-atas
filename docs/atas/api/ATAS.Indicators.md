<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators

### Classes

**[BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md)**

 Base generic data series class providing common functionality.

**[BaseIndicator](ATAS.Indicators.BaseIndicator.md)**

 Base class for custom indicators in a chart.

**[Candle](ATAS.Indicators.Candle.md)**

 Represents a candle in trading, which includes open, high, low, and close prices.

**[CandleDataSeries](ATAS.Indicators.CandleDataSeries.md)**

 Represents a data series of candles. Each element in the series is a [Candle](ATAS.Indicators.Candle.md).

**[CandlePartSeries](ATAS.Indicators.CandlePartSeries.md)**

 Represents a data series of decimal values derived from specific parts of an IndicatorCandle created by an ICandleCreator.

**[CandleSeriesRequest](ATAS.Indicators.CandleSeriesRequest.md)**

 Describes a candle series to request: the timeframe and, optionally, another instrument.

Added in ATAS 8.0.15.

**[ChartObject](ATAS.Indicators.ChartObject.md)**

 Base class for objects in a chart.

**[ContractRollover](ATAS.Indicators.ContractRollover.md)**

 Represents historical contract rollover event.

Added in ATAS 8.0.15.

**[ContractRollovers](ATAS.Indicators.ContractRollovers.md)**

 Represents historical contract rollover events for a continuous instrument.
Contains a collection of rollover dates mapped to corresponding instrument contracts.

Added in ATAS 8.0.15.

**[CumulativeTrade](ATAS.Indicators.CumulativeTrade.md)**

 Represents a cumulative trade, which is a trade that includes multiple prints or executions.

**[CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md)**

 Represents a request to retrieve cumulative trade data within a specified time range or for a particular date.

**[CustomValue](ATAS.Indicators.CustomValue.md)**

 Represents a custom value with associated properties.

**[ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)**

 An exotic candle series timeframe. Create instances via the factory methods.
Kept separate from [CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md): these types carry extra
parameters, and the common struct stays two-field forever.

Added in ATAS 8.0.15.

**[ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)**

 An extended base class for custom indicators that provide additional functionality for drawing, alerts, market data handling, etc.

**[Extensions](ATAS.Indicators.Extensions.md)**

 Contains extension methods for various types.

**[FavoriteByDefaultAttribute](ATAS.Indicators.FavoriteByDefaultAttribute.md)**

 Adds the indicator to the user's favorites once, when it first appears in the indicators
catalog. Honored only for indicators the platform installed as personal-account modules;
any other custom indicator ignores it. Each indicator is seeded at most one time, so a user
who removes the star afterwards is not overridden on later launches.

Added in ATAS 8.0.15.

**[Filter](ATAS.Indicators.Filter.md)**

 Represents a filter with a decimal value type.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TValue` is set to decimal and `TFilter` is set to [Filter](ATAS.Indicators.Filter.md).
The filter's JSON serialization is handled by the custom converter ATAS.Indicators.Filters.Converters.FilterJsonConverter.

**[FilterBase](ATAS.Indicators.FilterBase.md)**

 Base class for filters implementing the [IFilter](ATAS.Indicators.IFilter.md) interface.

**[FilterBool](ATAS.Indicators.FilterBool.md)**

 Represents a filter with a boolean value type.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TValue` is set to bool and `TFilter` is set to [FilterBool](ATAS.Indicators.FilterBool.md).

**[FilterColor](ATAS.Indicators.FilterColor.md)**

 Represents a filter with a value type of System.Windows.Media.Color.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TValue` is set to System.Windows.Media.Color and `TFilter` is set to [FilterColor](ATAS.Indicators.FilterColor.md).

**[FilterEnum](ATAS.Indicators.FilterEnum-1.md)**

 Represents a filter whose value is a member of the enumeration `TEnum`.

**[FilterExtensions](ATAS.Indicators.FilterExtensions.md)**

 Provides extension methods for working with filters.

**[FilterHeatmapTypes](ATAS.Indicators.FilterHeatmapTypes.md)**

 Represents a filter for heatmap types with custom JSON serialization/deserialization.

**[FilterInt](ATAS.Indicators.FilterInt.md)**

 Represents a filter for integer values with custom JSON serialization/deserialization.

**[FilterKey](ATAS.Indicators.FilterKey.md)**

 Represents a filter for key values with custom JSON serialization/deserialization.

**[FilterRangeBase](ATAS.Indicators.FilterRangeBase-2.md)**

 Represents an abstract base class for filters that represent a range of values with custom JSON serialization/deserialization.

**[FilterRangeInt](ATAS.Indicators.FilterRangeInt.md)**

 Represents a filter that represents a range of integer values with custom JSON serialization/deserialization.

**[FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)**

 Represents a range of values of type `TValue` with support for property change notifications.

**[FilterRenderPen](ATAS.Indicators.FilterRenderPen.md)**

 Represents a filter for [PenSettings](OFT.Rendering.Settings.PenSettings.md) objects with support for property change notifications.

**[FilterString](ATAS.Indicators.FilterString.md)**

 Represents a filter for string values with support for property change notifications.

**[FilterTimeSpan](ATAS.Indicators.FilterTimeSpan.md)**

 Represents a filter for System.TimeSpan values with custom JSON serialization/deserialization.

**[Filter](ATAS.Indicators.Filter-1.md)**

 Represents a filter with a specific value type `TValue`.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TFilter` is set to [Filter](ATAS.Indicators.Filter-1.md).

**[Filter](ATAS.Indicators.Filter-2.md)**

 Generic filter class that implements the [IFilterValue](ATAS.Indicators.IFilterValue.md) interface.

**[FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md)**

 Represents a request for a fixed profile with a specific period.

**[Indicator](ATAS.Indicators.Indicator.md)**

 Base class for custom indicators.

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 Represents an Indicator Candle.

**[IndicatorCategories](ATAS.Indicators.IndicatorCategories.md)**

 Category names for the System.ComponentModel.CategoryAttribute of an indicator, which selects its group in the list of indicators.
The list accepts only [VolumeOrderFlow](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_VolumeOrderFlow), [OrderBook](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_OrderBook), [OptionsAnalytics](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_OptionsAnalytics),
[CommitmentsOfTradersCOT](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_CommitmentsOfTradersCOT), [TechnicalIndicators](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_TechnicalIndicators), [CryptoMetrics](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_CryptoMetrics), [Trading](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Trading)
and [Samples](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Samples); any other value puts the indicator into [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom). For an indicator from a third-party library the category
is honored only when the module was installed from the Personal Area and the attribute is declared directly on the class.

**[IndicatorDataProvider](ATAS.Indicators.IndicatorDataProvider.md)**

 Implementation of the [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md) interface that provides access to various data and services related to an indicator.

**[IndicatorSeries](ATAS.Indicators.IndicatorSeries.md)**

 Represents a custom data series for an indicator, derived from BaseDataSeries<decimal>.

**[IndicatorStorageException](ATAS.Indicators.IndicatorStorageException.md)**

 Base exception for indicator storage failures.

Not in ATAS 8.0.15 yet: available from the next version.

**[InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)**

 The statistics of an instrument reported by the exchange (best prices, the last trade, the current and the
previous day, the last 24 hours), as the built-in Watchlist columns show them; delivered to Watchlist columns and
custom modules. Every value is `null` while the data feed has not reported it; which values a feed reports
depends on the exchange.

Not in ATAS 8.0.15 yet: available from the next version.

**[InstrumentInfo](ATAS.Indicators.InstrumentInfo.md)**

 Implementation of the [IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md) interface representing instrument information.

**[LineSeries](ATAS.Indicators.LineSeries.md)**

 Represents a horizontal line with a single value.

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

 Represents a data point in the market.

**[MarketDataSubscriptionRequest](ATAS.Indicators.MarketDataSubscriptionRequest.md)**

 Describes a live market-data subscription: the instrument and the data kinds.

Added in ATAS 8.0.15.

**[MarketDepthInfoProvider](ATAS.Indicators.MarketDepthInfoProvider.md)**

 A class that implements the [IMarketDepthInfoProvider](ATAS.Indicators.IMarketDepthInfoProvider.md) interface to provide market depth information.

**[MarketDepthSnapshot](ATAS.Indicators.MarketDepthSnapshot.md)**

 Represents the end state of market depth over a specified time period

**[MarketDepthSnapshotRequest](ATAS.Indicators.MarketDepthSnapshotRequest.md)**

 Represents a request to retrieve a snapshot of the market depth for a specified time range

**[MboAnalyticsDataProviderExtensions](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md)**

 Extension methods for optional MBO analytics support.

Added in ATAS 8.0.15.

**[NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)**

 Base class for implementing the System.ComponentModel.INotifyPropertyChanged interface.

**[ObjectDataSeries](ATAS.Indicators.ObjectDataSeries.md)**

 Represents a data series of objects, allowing storing any type of data elements.

**[PaintbarsDataSeries](ATAS.Indicators.PaintbarsDataSeries.md)**

 Represents a data series of paintbars, each element is a nullable System.Windows.Media.Color value.

**[PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md)**

 Represents a data series of price selection values, each element is a synchronized list of [PriceSelectionValue](ATAS.Indicators.PriceSelectionValue.md).

**[PriceSelectionValue](ATAS.Indicators.PriceSelectionValue.md)**

 Represents a class for defining price level selection in clusters and bars. Using in [PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md).

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 Represents information on volumes at a specific price.

**[RangeDataSeries](ATAS.Indicators.RangeDataSeries.md)**

 Represents a data series of range values, each element is a [RangeValue](ATAS.Indicators.RangeValue.md).

**[RangeValue](ATAS.Indicators.RangeValue.md)**

 RangeDataSeries element.

**[RedrawArg](ATAS.Indicators.RedrawArg.md)**

 Represents the arguments for requesting a redraw of a chart.

**[StorageConflictException](ATAS.Indicators.StorageConflictException.md)**

 Indicates that a storage entry is owned by another incompatible operation.

Not in ATAS 8.0.15 yet: available from the next version.

**[StorageEntryInfo](ATAS.Indicators.StorageEntryInfo.md)**

 Contains path-free metadata for an indicator storage entry.

Not in ATAS 8.0.15 yet: available from the next version.

**[StorageInvalidNameException](ATAS.Indicators.StorageInvalidNameException.md)**

 Indicates that a logical storage name is invalid.

Not in ATAS 8.0.15 yet: available from the next version.

**[StorageNotFoundException](ATAS.Indicators.StorageNotFoundException.md)**

 Indicates that a requested storage file does not exist.

Not in ATAS 8.0.15 yet: available from the next version.

**[StorageQuotaExceededException](ATAS.Indicators.StorageQuotaExceededException.md)**

 Indicates that an indicator storage quota would be exceeded.

Not in ATAS 8.0.15 yet: available from the next version.

**[StorageUnavailableException](ATAS.Indicators.StorageUnavailableException.md)**

 Indicates that the current indicator host does not provide storage.

Not in ATAS 8.0.15 yet: available from the next version.

**[TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)**

 Representing a trading session description.

**[ValueArea](ATAS.Indicators.ValueArea.md)**

 Represents information on Value area high/low

**[ValueChangingEventArgs](ATAS.Indicators.ValueChangingEventArgs-1.md)**

 Provides event arguments for a value changing event.

**[ValueDataSeries](ATAS.Indicators.ValueDataSeries.md)**

 Represents a data series of decimal values, each element is a decimal.

**[ValueDataSeries.BarColors](ATAS.Indicators.ValueDataSeries.BarColors.md)**

 Manages colors per bar for the associated [ValueDataSeries](ATAS.Indicators.ValueDataSeries.md).

**[VolumeFilter](ATAS.Indicators.VolumeFilter.md)**

 A volume threshold that can be set either in instrument volume units or in money (PLAT-5080).

Not in ATAS 8.0.15 yet: available from the next version.

**[VolumeFilterUnitOption](ATAS.Indicators.VolumeFilterUnitOption.md)**

 An item of the unit list shown by [VolumeFilter](ATAS.Indicators.VolumeFilter.md) editors.

Not in ATAS 8.0.15 yet: available from the next version.

**[VolumeValuationExtensions](ATAS.Indicators.VolumeValuationExtensions.md)**

 Helpers for indicators that show volumes in money (PLAT-5080).

Not in ATAS 8.0.15 yet: available from the next version.

### Structs

**[CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)**

 Identifies an instrument for a candle series request. Provide any one of the keys;
they are tried most-specific first: [ContractId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_ContractId), [SecurityId](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_SecurityId),
[Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code) + [Exchange](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Exchange), then [Code](ATAS.Indicators.CandleSeriesInstrument.md#ATAS_Indicators_CandleSeriesInstrument_Code) alone.
A plain string converts implicitly to a code-only descriptor.

Added in ATAS 8.0.15.

**[CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)**

 A candle series timeframe: aggregation type plus its numeric parameter
(minutes, seconds, ticks, lots or price-range ticks depending on the type).
Create instances via the factory methods.

Added in ATAS 8.0.15.

**[FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)**

 The result of a fixed profile request: the profile of the requested period as candles at the chart price scale and at the instrument tick size.
A data provider that does not support fixed profiles returns the default value, in which both candles are [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**[MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)**

 A played history window, UTC.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

**[SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

 A trading session working window.

Added in ATAS 8.0.15.

**[VolumeValueFactor](ATAS.Indicators.VolumeValueFactor.md)**

 Converts a traded volume of an instrument into money of one currency:
`money = volume × Multiplier × (PriceDependent ? price : 1)`.

Not in ATAS 8.0.15 yet: available from the next version.

### Interfaces

**[IAtasAccessTokenProvider](ATAS.Indicators.IAtasAccessTokenProvider.md)**

 Gives an indicator the access token of the ATAS account the platform is signed in with: an access token of
the ATAS identity server (id.atas.net), which ATAS data services check before they answer. The Options X-Ray
indicators send it to the options data server, which serves ATAS accounts only.
Resolved through [IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md); hosts that do not register it have no token to
give, and so does a host whose account the identity server does not know.

Not in ATAS 8.0.15 yet: available from the next version.

**[ICandleCreator](ATAS.Indicators.ICandleCreator.md)**

 Represents an interface for creating and managing indicator candles.

**[ICandleSeriesSubscription](ATAS.Indicators.ICandleSeriesSubscription.md)**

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

**[ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md)**

 Provides indicators with candle series of other timeframes and/or other instruments,
with history and live updates.

Candle series are a scarce resource: each live series costs a history download and a live
tick pipeline. Subscribe to what the indicator analyzes and dispose subscriptions that are
no longer needed; the host disposes everything left when the indicator detaches.

Added in ATAS 8.0.15.

**[IChart](ATAS.Indicators.IChart.md)**

 Interface for a chart containing various chart-related information and methods.

**[IChartColorsStore](ATAS.Indicators.IChartColorsStore.md)**

 Interface for accessing colors and pens used in a chart's rendering.

**[IChartContainer](ATAS.Indicators.IChartContainer.md)**

 Interface for a chart container that holds chart-related information and methods.

**[IChartCoordinatesManager](ATAS.Indicators.IChartCoordinatesManager.md)**

 Interface for managing chart coordinates and scaling.

**[IContainer](ATAS.Indicators.IContainer.md)**

 Interface for defining a container that represents a rectangular region.

**[IDataSeries](ATAS.Indicators.IDataSeries.md)**

 Interface for data series, providing essential properties and methods.

**[IDataSeries](ATAS.Indicators.IDataSeries-1.md)**

 Interface for typed data series, providing essential properties and methods.

**[IDrawingObjectsListInfo](ATAS.Indicators.IDrawingObjectsListInfo.md)**

 Interface for providing information about the list of drawing objects on the chart.

**[IFilter](ATAS.Indicators.IFilter.md)**

 Represents a filter with common properties and functionality.

**[IFilterEnum](ATAS.Indicators.IFilterEnum.md)**

 Represents a filter whose value is an enumeration member.

**[IFilterValue](ATAS.Indicators.IFilterValue.md)**

 Represents a filter with a flexible value that can hold data of any type.
Inherits the properties of [IFilter](ATAS.Indicators.IFilter.md).

**[IIndicatorContainer](ATAS.Indicators.IIndicatorContainer.md)**

 Interface for an indicator container that holds indicator-related information and methods.

**[IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 Represents a data provider for an indicator, providing access to various data and services related to the indicator.

**[IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md)**

 Provides indicators with the services registered for them by the host application.

Added in ATAS 8.0.15.

**[IIndicatorStorage](ATAS.Indicators.IIndicatorStorage.md)**

 Provides path-free access to storage owned by the current indicator.

Not in ATAS 8.0.15 yet: available from the next version.

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

 Interface representing instrument information.

**[IInstrumentMarketDataProvider](ATAS.Indicators.IInstrumentMarketDataProvider.md)**

 Provides indicators with live market data (trades, best bid/ask, order book) of other
instruments, with the same lifecycle guarantees as the candle series API: subscriptions
are disposable, and everything an indicator leaves behind is released when it detaches
from the chart.

Added in ATAS 8.0.15.

**[IIntCandle](ATAS.Indicators.IIntCandle.md)**

 Represents an interface for an integer-based candle.

**[IKeyboardInfo](ATAS.Indicators.IKeyboardInfo.md)**

 Interface for providing information about the keyboard state.

**[IKnowFixedProfiles](ATAS.Indicators.IKnowFixedProfiles.md)**

 Represents an interface for objects that know fixed profiles and can request them.

**[IMarketByOrdersCache](ATAS.Indicators.IMarketByOrdersCache.md)**

 Interface for manager that provides access to market by orders cache.

**[IMarketByOrdersDataProvider](ATAS.Indicators.IMarketByOrdersDataProvider.md)**

 Interface for manager that provides access to market by order data.

**[IMarketByOrdersWithTradesCache](ATAS.Indicators.IMarketByOrdersWithTradesCache.md)**

 Interface for manager that provides access to market by orders and trades cache.

**[IMarketDataModeProvider](ATAS.Indicators.IMarketDataModeProvider.md)**

 Tells an indicator whether the platform shows the live market or plays history (Market Replay).
Indicators that load external data by time use it to stop taking live updates during replay and to know
which window is played. Resolved through [IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md); hosts that do not register
it have no replay, so its absence means live.

Not in ATAS 8.0.15 yet: available from the next version.

**[IMarketDataSubscription](ATAS.Indicators.IMarketDataSubscription.md)**

 A live market-data subscription for one instrument. Dispose to release.

Threading: every event fires on the SOURCE instrument's data-processing thread - for
another instrument this is a different thread than the chart's own callbacks. Handlers
must be fast (a slow handler stalls that instrument's data pipeline); use
[DoActionInGuiThread(Action)](ATAS.Indicators.IIndicatorDataProvider.md#ATAS_Indicators_IIndicatorDataProvider_DoActionInGuiThread_System_Action_) for UI work.

Added in ATAS 8.0.15.

**[IMarketDepthInfoProvider](ATAS.Indicators.IMarketDepthInfoProvider.md)**

 Interface for providing market depth information.

**[IMarketTimeProvider](ATAS.Indicators.IMarketTimeProvider.md)**

 Provides the current market and UTC time and timers driven by market data time.

**[IMouseLocationInfo](ATAS.Indicators.IMouseLocationInfo.md)**

 Interface for providing information about the mouse location within the chart.

**[INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)**

 Notifies clients that a panel property value has changed.

**[IOnlineDataProvider](ATAS.Indicators.IOnlineDataProvider.md)**

 Interface for an online data provider that provides access to real-time market data.

**[IOptionQuoteSubscription](ATAS.Indicators.IOptionQuoteSubscription.md)**

 A live subscription to one option's quotes. Dispose to unsubscribe.

Added in ATAS 8.0.15.

**[IOptionsDataProvider](ATAS.Indicators.IOptionsDataProvider.md)**

 Provides indicators with access to options data (series, chains and live quotes)
whose underlying is the chart's security.

The data source is the connector of the chart's selected portfolio when it supports
options; otherwise any connected options-capable connector that resolves the chart's
instrument (see [IsAvailable](ATAS.Indicators.IOptionsDataProvider.md#ATAS_Indicators_IOptionsDataProvider_IsAvailable)). Quote updates are delivered on
data-processing threads - use
[DoActionInGuiThread(Action)](ATAS.Indicators.IIndicatorDataProvider.md#ATAS_Indicators_IIndicatorDataProvider_DoActionInGuiThread_System_Action_) for any UI work.

Options data is real-time only: an indicator accumulates it from the moment of
subscription, there is no historical options data for past bars.

Added in ATAS 8.0.15.

**[IPlatformSettings](ATAS.Indicators.IPlatformSettings.md)**

 Interface for accessing platform settings.

**[IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

 The settings editor (property grid) that shows the settings of an indicator; lets the indicator expand and collapse
setting categories and expandable properties. The platform passes it through [PropertiesEditor](ATAS.Indicators.IPropertiesEditorOwner.md#ATAS_Indicators_IPropertiesEditorOwner_PropertiesEditor).

**[IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)**

 An object whose settings can be shown in the platform's settings editor (property grid).

**[IStorageAppendSession](ATAS.Indicators.IStorageAppendSession.md)**

 Represents an ordered append operation.

Not in ATAS 8.0.15 yet: available from the next version.

**[IStorageWriteSession](ATAS.Indicators.IStorageWriteSession.md)**

 Represents an atomic create-or-replace operation.

Not in ATAS 8.0.15 yet: available from the next version.

**[ISupportedPriceInfo](ATAS.Indicators.ISupportedPriceInfo.md)**

 Represents an interface for supporting price information.

**[ITimeMarketDataCache](ATAS.Indicators.ITimeMarketDataCache-1.md)**

 Cache that holds recent items based on a specified amount of time.

**[ITradesCache](ATAS.Indicators.ITradesCache.md)**

 Interface for manager that provides access to trades cache.

**[ITradingManager](ATAS.Indicators.ITradingManager.md)**

 Interface representing a trading manager for handling trading-related operations.

**[ITradingVolumeInfo](ATAS.Indicators.ITradingVolumeInfo.md)**

 Interface for providing information about the volume selector.

**[IVolumeSelectorItem](ATAS.Indicators.IVolumeSelectorItem.md)**

 Interface representing the volume template

**[IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

 Values traded volumes of one instrument in money (PLAT-5080).
Provided by the platform through [Valuation](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_Valuation).

Not in ATAS 8.0.15 yet: available from the next version.

### Enums

**[CandleSeriesExoticType](ATAS.Indicators.CandleSeriesExoticType.md)**

 Parameter-heavy aggregation types served by [ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md) through
[ExoticTimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_ExoticTimeFrame).

Added in ATAS 8.0.15.

**[CandleSeriesPeriodType](ATAS.Indicators.CandleSeriesPeriodType.md)**

 Candle aggregation period types supported by [ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md).

Added in ATAS 8.0.15.

**[CandleTooltipAnchor](ATAS.Indicators.CandleTooltipAnchor.md)**

 Determines which point of the candle is used as the tooltip anchor.

Added in ATAS 8.0.15.

**[CandleVisualMode](ATAS.Indicators.CandleVisualMode.md)**

 Visualization mode in [CandleDataSeries](ATAS.Indicators.CandleDataSeries.md).

**[ChartVisualModes](ATAS.Indicators.ChartVisualModes.md)**

 Enumerates the visual modes available for displaying price chart data on a chart.

**[ContractRolloverType](ATAS.Indicators.ContractRolloverType.md)**

 Specifies the type of contract rollover calculation to use.

Added in ATAS 8.0.15.

**[CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)**

 Specifies the mode used to filter cumulative trades by their aggregated volume.

Added in ATAS 8.0.15.

**[DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 Enum representing different types of data series available.

**[DrawingLayouts](ATAS.Indicators.DrawingLayouts.md)**

 Enumerates the different drawing layouts available for chart drawings.

**[FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)**

 Enumeration representing fixed profile periods.

**[FootprintColorSchemes](ATAS.Indicators.FootprintColorSchemes.md)**

 Footprint (cluster) color schemes: how the price levels of a footprint candle are filled.
Used by [FootprintColorScheme](ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintColorScheme). Proportional schemes scale against the maximum
chosen by the chart's footprint proportion setting (per candle, across the loaded data, or a custom value).

**[FootprintContentModes](ATAS.Indicators.FootprintContentModes.md)**

 Footprint (cluster) content modes: which values are printed as text in each price level of a footprint candle.
Used by [FootprintContentMode](ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintContentMode).

**[FootprintVisualModes](ATAS.Indicators.FootprintVisualModes.md)**

 Footprint (cluster) visual modes: the shape drawn for each price level of a footprint candle.
Used by [FootprintVisualMode](ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintVisualMode). Histogram lengths scale against the maximum chosen by the
chart's footprint proportion setting (per candle, across the loaded data, or a custom value).

**[MarketDataSubscriptionTypes](ATAS.Indicators.MarketDataSubscriptionTypes.md)**

 Kinds of live market data an [IMarketDataSubscription](ATAS.Indicators.IMarketDataSubscription.md) delivers.

Added in ATAS 8.0.15.

**[MarketDataType](ATAS.Indicators.MarketDataType.md)**

 Specifies the type of market data.

**[ObjectType](ATAS.Indicators.ObjectType.md)**

 Enumeration representing different types of graphic objects for [PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md).

**[SelectionType](ATAS.Indicators.SelectionType.md)**

 Enumeration representing different types of selection for a price level.

**[StorageEntryKind](ATAS.Indicators.StorageEntryKind.md)**

 Describes the logical kind of an indicator storage entry.

Not in ATAS 8.0.15 yet: available from the next version.

**[TradeDirection](ATAS.Indicators.TradeDirection.md)**

 Represents the possible trade directions.

**[VisualMode](ATAS.Indicators.VisualMode.md)**

 Represents the visual modes available for displaying data series on a chart.

**[VolumeFilterUnit](ATAS.Indicators.VolumeFilterUnit.md)**

 Unit a [VolumeFilter](ATAS.Indicators.VolumeFilter.md) threshold is set in.

Not in ATAS 8.0.15 yet: available from the next version.
