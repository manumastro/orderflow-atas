# Il Riferimento Dell'API Di ATAS

902 pagine, dalla sitemap di https://docs.atas.net/, 2026-11-12.

## ATAS

- [Namespace ATAS.DataFeedsCore](ATAS.DataFeedsCore.md)
- [Namespace ATAS.Indicators](ATAS.Indicators.md)
- [Namespace ATAS.Strategies](ATAS.Strategies.md)

## ATAS.DataFeedsCore

- [Enum AccountKind](ATAS.DataFeedsCore.AccountKind.md)
- [Class AsyncConnector<TPortfolioKey, TSecurityKey>](ATAS.DataFeedsCore.AsyncConnector-2.md)
- [Class AsyncConnectorMessage](ATAS.DataFeedsCore.AsyncConnectorMessage.md)
- [Class BaseConnector<TMessage, TPortfolioKey, TSecurityKey>](ATAS.DataFeedsCore.BaseConnector-3.md)
- [Class BaseConnector<TMessage, TPortfolioKey, TSecurityKey, TSecurityPositionManager>](ATAS.DataFeedsCore.BaseConnector-4.md)
- [Class BaseMarketDataOnlyConnectorSettings<T, TSelf>](ATAS.DataFeedsCore.BaseMarketDataOnlyConnectorSettings-2.md)
- [Class BaseMessageQueue<TMessage, TItem>](ATAS.DataFeedsCore.BaseMessageQueue-2.md)
- [Namespace ATAS.DataFeedsCore.Commissions](ATAS.DataFeedsCore.Commissions.md)
- [Enum CommissionSource](ATAS.DataFeedsCore.CommissionSource.md)
- [Class ConnectionRefusalExtensions](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md)
- [Enum ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)
- [Class ConnectionStateEventArgs](ATAS.DataFeedsCore.ConnectionStateEventArgs.md)
- [Delegate ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler.md)
- [Delegate ConnectorEventHandler<T>](ATAS.DataFeedsCore.ConnectorEventHandler-1.md)
- [Delegate ConnectorEventHandler<T1, T2>](ATAS.DataFeedsCore.ConnectorEventHandler-2.md)
- [Delegate ConnectorEventHandler<T1, T2, T3>](ATAS.DataFeedsCore.ConnectorEventHandler-3.md)
- [Enum Currencies](ATAS.DataFeedsCore.Currencies.md)
- [Struct CurrencyInfo](ATAS.DataFeedsCore.CurrencyInfo.md)
- [Class DailyNote](ATAS.DataFeedsCore.DailyNote.md)
- [Enum EntityAction](ATAS.DataFeedsCore.EntityAction.md)
- [Enum EntityType](ATAS.DataFeedsCore.EntityType.md)
- [Namespace ATAS.DataFeedsCore.Exceptions](ATAS.DataFeedsCore.Exceptions.md)
- [Class Exchange](ATAS.DataFeedsCore.Exchange.md)
- [Class Extensions](ATAS.DataFeedsCore.Extensions.md)
- [Class HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)
- [Interface IConnectionWarningSource](ATAS.DataFeedsCore.IConnectionWarningSource.md)
- [Interface IConnectorExchangeInfoProvider](ATAS.DataFeedsCore.IConnectorExchangeInfoProvider.md)
- [Interface IConnectorLatencyManager](ATAS.DataFeedsCore.IConnectorLatencyManager.md)
- [Interface IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)
- [Interface IEntity](ATAS.DataFeedsCore.IEntity.md)
- [Interface IEntityFactory](ATAS.DataFeedsCore.IEntityFactory.md)
- [Interface IKnowSession](ATAS.DataFeedsCore.IKnowSession.md)
- [Interface ILiquidationFeed](ATAS.DataFeedsCore.ILiquidationFeed.md)
- [Interface IMarketDataPublisher](ATAS.DataFeedsCore.IMarketDataPublisher.md)
- [Interface IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md)
- [Interface IMarketDepthHistoryProvider](ATAS.DataFeedsCore.IMarketDepthHistoryProvider.md)
- [Interface IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)
- [Interface IMboCapabilitiesProvider](ATAS.DataFeedsCore.IMboCapabilitiesProvider.md)
- [Interface IMessageQueue<TMessage>](ATAS.DataFeedsCore.IMessageQueue-1.md)
- [Interface IOptionsDataFeed](ATAS.DataFeedsCore.IOptionsDataFeed.md)
- [Interface IOrderOptionCloseOnTrigger](ATAS.DataFeedsCore.IOrderOptionCloseOnTrigger.md)
- [Interface IOrderOptionPostOnly](ATAS.DataFeedsCore.IOrderOptionPostOnly.md)
- [Interface IOrderOptionReduceOnly](ATAS.DataFeedsCore.IOrderOptionReduceOnly.md)
- [Interface IPortfolioExtendedInfo](ATAS.DataFeedsCore.IPortfolioExtendedInfo.md)
- [Interface IPriceFormatter](ATAS.DataFeedsCore.IPriceFormatter.md)
- [Interface ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md)
- [Interface ISecurityTradingOptions](ATAS.DataFeedsCore.ISecurityTradingOptions.md)
- [Interface ISupportChangePosition](ATAS.DataFeedsCore.ISupportChangePosition.md)
- [Interface ISupportMarketDataOnly](ATAS.DataFeedsCore.ISupportMarketDataOnly.md)
- [Interface ISupportMarketDataRejects](ATAS.DataFeedsCore.ISupportMarketDataRejects.md)
- [Class MarketByOrder](ATAS.DataFeedsCore.MarketByOrder.md)
- [Enum MarketByOrderFlags](ATAS.DataFeedsCore.MarketByOrderFlags.md)
- [Enum MarketByOrderReason](ATAS.DataFeedsCore.MarketByOrderReason.md)
- [Enum MarketByOrderUpdateTypes](ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md)
- [Enum MarketDataDelayPeriods](ATAS.DataFeedsCore.MarketDataDelayPeriods.md)
- [Enum MarketDataType](ATAS.DataFeedsCore.MarketDataType.md)
- [Class MarketDepth](ATAS.DataFeedsCore.MarketDepth.md)
- [Struct MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)
- [Struct MarketDepthHistoryQuote](ATAS.DataFeedsCore.MarketDepthHistoryQuote.md)
- [Class MboAnalyticsDataStatus](ATAS.DataFeedsCore.MboAnalyticsDataStatus.md)
- [Class MboAnnotatedTrade](ATAS.DataFeedsCore.MboAnnotatedTrade.md)
- [Enum MboCapabilities](ATAS.DataFeedsCore.MboCapabilities.md)
- [Class MboHiddenDetectEvidence](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md)
- [Class MboIcebergOrderEvent](ATAS.DataFeedsCore.MboIcebergOrderEvent.md)
- [Class MboIcebergRecord](ATAS.DataFeedsCore.MboIcebergRecord.md)
- [Enum MboIcebergStatus](ATAS.DataFeedsCore.MboIcebergStatus.md)
- [Class MboIcebergTrade](ATAS.DataFeedsCore.MboIcebergTrade.md)
- [Class MboOrderEvent](ATAS.DataFeedsCore.MboOrderEvent.md)
- [Enum MboOrderSide](ATAS.DataFeedsCore.MboOrderSide.md)
- [Enum MboOrderUpdateType](ATAS.DataFeedsCore.MboOrderUpdateType.md)
- [Class MboPriorityRefreshEvidence](ATAS.DataFeedsCore.MboPriorityRefreshEvidence.md)
- [Enum MboReasonSource](ATAS.DataFeedsCore.MboReasonSource.md)
- [Enum MboTradeKind](ATAS.DataFeedsCore.MboTradeKind.md)
- [Enum MissingDataCases](ATAS.DataFeedsCore.MissingDataCases.md)
- [Struct Money](ATAS.DataFeedsCore.Money.md)
- [Class MyTrade](ATAS.DataFeedsCore.MyTrade.md)
- [Class News](ATAS.DataFeedsCore.News.md)
- [Enum NewsType](ATAS.DataFeedsCore.NewsType.md)
- [Class OptionRequestGuard](ATAS.DataFeedsCore.OptionRequestGuard.md)
- [Struct OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)
- [Enum OptionSeriesType](ATAS.DataFeedsCore.OptionSeriesType.md)
- [Enum OptionTypes](ATAS.DataFeedsCore.OptionTypes.md)
- [Class Order](ATAS.DataFeedsCore.Order.md)
- [Enum OrderDirections](ATAS.DataFeedsCore.OrderDirections.md)
- [Class OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)
- [Enum OrderStates](ATAS.DataFeedsCore.OrderStates.md)
- [Enum OrderStatus](ATAS.DataFeedsCore.OrderStatus.md)
- [Enum OrderTypes](ATAS.DataFeedsCore.OrderTypes.md)
- [Class Playbook](ATAS.DataFeedsCore.Playbook.md)
- [Enum PnlPercentType](ATAS.DataFeedsCore.PnlPercentType.md)
- [Class Portfolio](ATAS.DataFeedsCore.Portfolio.md)
- [Class PortfolioBrokerInfo](ATAS.DataFeedsCore.PortfolioBrokerInfo.md)
- [Class PortfolioChange](ATAS.DataFeedsCore.PortfolioChange.md)
- [Enum PortfolioChangeType](ATAS.DataFeedsCore.PortfolioChangeType.md)
- [Class PortfolioGroup](ATAS.DataFeedsCore.PortfolioGroup.md)
- [Class PortfolioViewer](ATAS.DataFeedsCore.PortfolioViewer.md)
- [Class Position](ATAS.DataFeedsCore.Position.md)
- [Enum PositionAveragePriceValueTypes](ATAS.DataFeedsCore.PositionAveragePriceValueTypes.md)
- [Struct PriceUnit](ATAS.DataFeedsCore.PriceUnit.md)
- [Enum PriceUnitTypes](ATAS.DataFeedsCore.PriceUnitTypes.md)
- [Namespace ATAS.DataFeedsCore.Pricing](ATAS.DataFeedsCore.Pricing.md)
- [Enum RebateResult](ATAS.DataFeedsCore.RebateResult.md)
- [Class RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)
- [Enum SecType](ATAS.DataFeedsCore.SecType.md)
- [Class Security](ATAS.DataFeedsCore.Security.md)
- [Class SecurityFilter](ATAS.DataFeedsCore.SecurityFilter.md)
- [Class SecurityRoute](ATAS.DataFeedsCore.SecurityRoute.md)
- [Class SecurityRouteCache](ATAS.DataFeedsCore.SecurityRouteCache.md)
- [Class SecuritySummary](ATAS.DataFeedsCore.SecuritySummary.md)
- [Class SimpleMessageQueue<TMessage>](ATAS.DataFeedsCore.SimpleMessageQueue-1.md)
- [Namespace ATAS.DataFeedsCore.Statistics](ATAS.DataFeedsCore.Statistics.md)
- [Class SubscriptionStatistics](ATAS.DataFeedsCore.SubscriptionStatistics.md)
- [Class SubscriptionStatisticsSnapshot](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md)
- [Enum SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)
- [Enum TimeInForce](ATAS.DataFeedsCore.TimeInForce.md)
- [Enum TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)
- [Class Trade](ATAS.DataFeedsCore.Trade.md)
- [Enum TradeDirection](ATAS.DataFeedsCore.TradeDirection.md)
- [Class TradingOptions](ATAS.DataFeedsCore.TradingOptions.md)
- [Enum TriggerPriceType](ATAS.DataFeedsCore.TriggerPriceType.md)
- [Class User](ATAS.DataFeedsCore.User.md)
- [Class UserChange](ATAS.DataFeedsCore.UserChange.md)
- [Enum UserChangeTypes](ATAS.DataFeedsCore.UserChangeTypes.md)
- [Class UserGroup](ATAS.DataFeedsCore.UserGroup.md)
- [Class UserRole](ATAS.DataFeedsCore.UserRole.md)
- [Namespace ATAS.DataFeedsCore.Valuation](ATAS.DataFeedsCore.Valuation.md)
- [Class WorkingTime](ATAS.DataFeedsCore.WorkingTime.md)

## ATAS.DataFeedsCore.AsyncConnector-2

- [Class AsyncConnector<TPortfolioKey, TSecurityKey>.AsyncAwaiterFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterFacade.md)
- [Class AsyncConnector<TPortfolioKey, TSecurityKey>.AsyncAwaiterQueueFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterQueueFacade.md)
- [Class AsyncConnector<TPortfolioKey, TSecurityKey>.ConnectorSynchronizationContext](ATAS.DataFeedsCore.AsyncConnector-2.ConnectorSynchronizationContext.md)
- [Struct AsyncConnector<TPortfolioKey, TSecurityKey>.SynchronizationContextAwaiter](ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextAwaiter.md)
- [Struct AsyncConnector<TPortfolioKey, TSecurityKey>.SynchronizationContextQueueAwaiter](ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextQueueAwaiter.md)

## ATAS.DataFeedsCore.Commissions

- [Class CommissionGroup](ATAS.DataFeedsCore.Commissions.CommissionGroup.md)
- [Class CommissionGroupItem](ATAS.DataFeedsCore.Commissions.CommissionGroupItem.md)
- [Class CommissionRulesGroup](ATAS.DataFeedsCore.Commissions.CommissionRulesGroup.md)
- [Interface ICommissionRule](ATAS.DataFeedsCore.Commissions.ICommissionRule.md)

## ATAS.DataFeedsCore.Exceptions

- [Class ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)
- [Class ConnectorNotConnectedException](ATAS.DataFeedsCore.Exceptions.ConnectorNotConnectedException.md)
- [Class FatalConnectionErrorEcxeption](ATAS.DataFeedsCore.Exceptions.FatalConnectionErrorEcxeption.md)
- [Class MarketDataStreamEndedException](ATAS.DataFeedsCore.Exceptions.MarketDataStreamEndedException.md)

## ATAS.DataFeedsCore.OptionRequestGuard

- [Struct OptionRequestGuard.BudgetedScope](ATAS.DataFeedsCore.OptionRequestGuard.BudgetedScope.md)

## ATAS.DataFeedsCore.Pricing

- [Class BlackScholesPricer](ATAS.DataFeedsCore.Pricing.BlackScholesPricer.md)

## ATAS.DataFeedsCore.Pricing.BlackScholesPricer

- [Struct BlackScholesPricer.GreeksResult](ATAS.DataFeedsCore.Pricing.BlackScholesPricer.GreeksResult.md)

## ATAS.DataFeedsCore.Statistics

- [Struct EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)
- [Interface IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)
- [Interface IStatisticsParameterGroup](ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.md)
- [Interface ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)
- [Interface ITradingStatisticsProvider](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md)
- [Class StatisticsParameter](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md)

## ATAS.DataFeedsCore.Valuation

- [Class MoneyCurrencies](ATAS.DataFeedsCore.Valuation.MoneyCurrencies.md)
- [Class MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)
- [Class NotionalSpec](ATAS.DataFeedsCore.Valuation.NotionalSpec.md)

## ATAS.Indicators

- [Class BaseDataSeries<T>](ATAS.Indicators.BaseDataSeries-1.md)
- [Class BaseIndicator](ATAS.Indicators.BaseIndicator.md)
- [Class Candle](ATAS.Indicators.Candle.md)
- [Class CandleDataSeries](ATAS.Indicators.CandleDataSeries.md)
- [Class CandlePartSeries](ATAS.Indicators.CandlePartSeries.md)
- [Enum CandleSeriesExoticType](ATAS.Indicators.CandleSeriesExoticType.md)
- [Struct CandleSeriesInstrument](ATAS.Indicators.CandleSeriesInstrument.md)
- [Enum CandleSeriesPeriodType](ATAS.Indicators.CandleSeriesPeriodType.md)
- [Class CandleSeriesRequest](ATAS.Indicators.CandleSeriesRequest.md)
- [Struct CandleSeriesTimeFrame](ATAS.Indicators.CandleSeriesTimeFrame.md)
- [Enum CandleTooltipAnchor](ATAS.Indicators.CandleTooltipAnchor.md)
- [Enum CandleVisualMode](ATAS.Indicators.CandleVisualMode.md)
- [Class ChartObject](ATAS.Indicators.ChartObject.md)
- [Enum ChartVisualModes](ATAS.Indicators.ChartVisualModes.md)
- [Class ContractRollover](ATAS.Indicators.ContractRollover.md)
- [Class ContractRollovers](ATAS.Indicators.ContractRollovers.md)
- [Enum ContractRolloverType](ATAS.Indicators.ContractRolloverType.md)
- [Class CumulativeTrade](ATAS.Indicators.CumulativeTrade.md)
- [Enum CumulativeTradesMode](ATAS.Indicators.CumulativeTradesMode.md)
- [Class CumulativeTradesRequest](ATAS.Indicators.CumulativeTradesRequest.md)
- [Class CustomValue](ATAS.Indicators.CustomValue.md)
- [Enum DataSeriesType](ATAS.Indicators.DataSeriesType.md)
- [Namespace ATAS.Indicators.Drawing](ATAS.Indicators.Drawing.md)
- [Enum DrawingLayouts](ATAS.Indicators.DrawingLayouts.md)
- [Class ExoticCandleSeriesTimeFrame](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md)
- [Class ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)
- [Class Extensions](ATAS.Indicators.Extensions.md)
- [Class FavoriteByDefaultAttribute](ATAS.Indicators.FavoriteByDefaultAttribute.md)
- [Class Filter](ATAS.Indicators.Filter.md)
- [Class Filter<TValue>](ATAS.Indicators.Filter-1.md)
- [Class Filter<TValue, TFilter>](ATAS.Indicators.Filter-2.md)
- [Class FilterBase](ATAS.Indicators.FilterBase.md)
- [Class FilterBool](ATAS.Indicators.FilterBool.md)
- [Class FilterColor](ATAS.Indicators.FilterColor.md)
- [Class FilterEnum<TEnum>](ATAS.Indicators.FilterEnum-1.md)
- [Class FilterExtensions](ATAS.Indicators.FilterExtensions.md)
- [Class FilterHeatmapTypes](ATAS.Indicators.FilterHeatmapTypes.md)
- [Class FilterInt](ATAS.Indicators.FilterInt.md)
- [Class FilterKey](ATAS.Indicators.FilterKey.md)
- [Class FilterRangeBase<TValue, TFilter>](ATAS.Indicators.FilterRangeBase-2.md)
- [Class FilterRangeInt](ATAS.Indicators.FilterRangeInt.md)
- [Class FilterRangeValue<TValue>](ATAS.Indicators.FilterRangeValue-1.md)
- [Class FilterRenderPen](ATAS.Indicators.FilterRenderPen.md)
- [Namespace ATAS.Indicators.Filters](ATAS.Indicators.Filters.md)
- [Class FilterString](ATAS.Indicators.FilterString.md)
- [Class FilterTimeSpan](ATAS.Indicators.FilterTimeSpan.md)
- [Enum FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)
- [Class FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md)
- [Struct FixedProfileResponse](ATAS.Indicators.FixedProfileResponse.md)
- [Enum FootprintColorSchemes](ATAS.Indicators.FootprintColorSchemes.md)
- [Enum FootprintContentModes](ATAS.Indicators.FootprintContentModes.md)
- [Enum FootprintVisualModes](ATAS.Indicators.FootprintVisualModes.md)
- [Namespace ATAS.Indicators.Heatmap](ATAS.Indicators.Heatmap.md)
- [Interface IAtasAccessTokenProvider](ATAS.Indicators.IAtasAccessTokenProvider.md)
- [Interface ICandleCreator](ATAS.Indicators.ICandleCreator.md)
- [Interface ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md)
- [Interface ICandleSeriesSubscription](ATAS.Indicators.ICandleSeriesSubscription.md)
- [Interface IChart](ATAS.Indicators.IChart.md)
- [Interface IChartColorsStore](ATAS.Indicators.IChartColorsStore.md)
- [Interface IChartContainer](ATAS.Indicators.IChartContainer.md)
- [Interface IChartCoordinatesManager](ATAS.Indicators.IChartCoordinatesManager.md)
- [Interface IContainer](ATAS.Indicators.IContainer.md)
- [Interface IDataSeries](ATAS.Indicators.IDataSeries.md)
- [Interface IDataSeries<T>](ATAS.Indicators.IDataSeries-1.md)
- [Interface IDrawingObjectsListInfo](ATAS.Indicators.IDrawingObjectsListInfo.md)
- [Interface IFilter](ATAS.Indicators.IFilter.md)
- [Interface IFilterEnum](ATAS.Indicators.IFilterEnum.md)
- [Interface IFilterValue](ATAS.Indicators.IFilterValue.md)
- [Interface IIndicatorContainer](ATAS.Indicators.IIndicatorContainer.md)
- [Interface IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)
- [Interface IIndicatorServiceProvider](ATAS.Indicators.IIndicatorServiceProvider.md)
- [Interface IIndicatorStorage](ATAS.Indicators.IIndicatorStorage.md)
- [Interface IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)
- [Interface IInstrumentMarketDataProvider](ATAS.Indicators.IInstrumentMarketDataProvider.md)
- [Interface IIntCandle](ATAS.Indicators.IIntCandle.md)
- [Interface IKeyboardInfo](ATAS.Indicators.IKeyboardInfo.md)
- [Interface IKnowFixedProfiles](ATAS.Indicators.IKnowFixedProfiles.md)
- [Interface IMarketByOrdersCache](ATAS.Indicators.IMarketByOrdersCache.md)
- [Interface IMarketByOrdersDataProvider](ATAS.Indicators.IMarketByOrdersDataProvider.md)
- [Interface IMarketByOrdersWithTradesCache](ATAS.Indicators.IMarketByOrdersWithTradesCache.md)
- [Interface IMarketDataModeProvider](ATAS.Indicators.IMarketDataModeProvider.md)
- [Interface IMarketDataSubscription](ATAS.Indicators.IMarketDataSubscription.md)
- [Interface IMarketDepthInfoProvider](ATAS.Indicators.IMarketDepthInfoProvider.md)
- [Interface IMarketTimeProvider](ATAS.Indicators.IMarketTimeProvider.md)
- [Interface IMouseLocationInfo](ATAS.Indicators.IMouseLocationInfo.md)
- [Class Indicator](ATAS.Indicators.Indicator.md)
- [Class IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)
- [Class IndicatorCategories](ATAS.Indicators.IndicatorCategories.md)
- [Class IndicatorDataProvider](ATAS.Indicators.IndicatorDataProvider.md)
- [Class IndicatorSeries](ATAS.Indicators.IndicatorSeries.md)
- [Class IndicatorStorageException](ATAS.Indicators.IndicatorStorageException.md)
- [Interface INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)
- [Class InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)
- [Class InstrumentInfo](ATAS.Indicators.InstrumentInfo.md)
- [Interface IOnlineDataProvider](ATAS.Indicators.IOnlineDataProvider.md)
- [Interface IOptionQuoteSubscription](ATAS.Indicators.IOptionQuoteSubscription.md)
- [Interface IOptionsDataProvider](ATAS.Indicators.IOptionsDataProvider.md)
- [Interface IPlatformSettings](ATAS.Indicators.IPlatformSettings.md)
- [Interface IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)
- [Interface IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)
- [Interface IStorageAppendSession](ATAS.Indicators.IStorageAppendSession.md)
- [Interface IStorageWriteSession](ATAS.Indicators.IStorageWriteSession.md)
- [Interface ISupportedPriceInfo](ATAS.Indicators.ISupportedPriceInfo.md)
- [Interface ITimeMarketDataCache<T>](ATAS.Indicators.ITimeMarketDataCache-1.md)
- [Interface ITradesCache](ATAS.Indicators.ITradesCache.md)
- [Interface ITradingManager](ATAS.Indicators.ITradingManager.md)
- [Interface ITradingVolumeInfo](ATAS.Indicators.ITradingVolumeInfo.md)
- [Interface IVolumeSelectorItem](ATAS.Indicators.IVolumeSelectorItem.md)
- [Interface IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)
- [Class LineSeries](ATAS.Indicators.LineSeries.md)
- [Class MarketDataArg](ATAS.Indicators.MarketDataArg.md)
- [Struct MarketDataPlaybackRange](ATAS.Indicators.MarketDataPlaybackRange.md)
- [Class MarketDataSubscriptionRequest](ATAS.Indicators.MarketDataSubscriptionRequest.md)
- [Enum MarketDataSubscriptionTypes](ATAS.Indicators.MarketDataSubscriptionTypes.md)
- [Enum MarketDataType](ATAS.Indicators.MarketDataType.md)
- [Class MarketDepthInfoProvider](ATAS.Indicators.MarketDepthInfoProvider.md)
- [Class MarketDepthSnapshot](ATAS.Indicators.MarketDepthSnapshot.md)
- [Class MarketDepthSnapshotRequest](ATAS.Indicators.MarketDepthSnapshotRequest.md)
- [Class MboAnalyticsDataProviderExtensions](ATAS.Indicators.MboAnalyticsDataProviderExtensions.md)
- [Namespace ATAS.Indicators.Modules](ATAS.Indicators.Modules.md)
- [Namespace ATAS.Indicators.News](ATAS.Indicators.News.md)
- [Class NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)
- [Class ObjectDataSeries](ATAS.Indicators.ObjectDataSeries.md)
- [Enum ObjectType](ATAS.Indicators.ObjectType.md)
- [Class PaintbarsDataSeries](ATAS.Indicators.PaintbarsDataSeries.md)
- [Class PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md)
- [Class PriceSelectionValue](ATAS.Indicators.PriceSelectionValue.md)
- [Class PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)
- [Class RangeDataSeries](ATAS.Indicators.RangeDataSeries.md)
- [Class RangeValue](ATAS.Indicators.RangeValue.md)
- [Class RedrawArg](ATAS.Indicators.RedrawArg.md)
- [Enum SelectionType](ATAS.Indicators.SelectionType.md)
- [Struct SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)
- [Namespace ATAS.Indicators.SmartDom](ATAS.Indicators.SmartDom.md)
- [Class StorageConflictException](ATAS.Indicators.StorageConflictException.md)
- [Class StorageEntryInfo](ATAS.Indicators.StorageEntryInfo.md)
- [Enum StorageEntryKind](ATAS.Indicators.StorageEntryKind.md)
- [Class StorageInvalidNameException](ATAS.Indicators.StorageInvalidNameException.md)
- [Class StorageNotFoundException](ATAS.Indicators.StorageNotFoundException.md)
- [Class StorageQuotaExceededException](ATAS.Indicators.StorageQuotaExceededException.md)
- [Class StorageUnavailableException](ATAS.Indicators.StorageUnavailableException.md)
- [Namespace ATAS.Indicators.Technical](ATAS.Indicators.Technical.md)
- [Enum TradeDirection](ATAS.Indicators.TradeDirection.md)
- [Class TradingSessionDescription](ATAS.Indicators.TradingSessionDescription.md)
- [Class ValueArea](ATAS.Indicators.ValueArea.md)
- [Class ValueChangingEventArgs<TValue>](ATAS.Indicators.ValueChangingEventArgs-1.md)
- [Class ValueDataSeries](ATAS.Indicators.ValueDataSeries.md)
- [Enum VisualMode](ATAS.Indicators.VisualMode.md)
- [Class VolumeFilter](ATAS.Indicators.VolumeFilter.md)
- [Enum VolumeFilterUnit](ATAS.Indicators.VolumeFilterUnit.md)
- [Class VolumeFilterUnitOption](ATAS.Indicators.VolumeFilterUnitOption.md)
- [Class VolumeValuationExtensions](ATAS.Indicators.VolumeValuationExtensions.md)
- [Struct VolumeValueFactor](ATAS.Indicators.VolumeValueFactor.md)
- [Namespace ATAS.Indicators.Watchlist](ATAS.Indicators.Watchlist.md)

## ATAS.Indicators.Drawing

- [Class BaseDrawingText](ATAS.Indicators.Drawing.BaseDrawingText.md)
- [Class DefaultColors](ATAS.Indicators.Drawing.DefaultColors.md)
- [Class DrawingRectangle](ATAS.Indicators.Drawing.DrawingRectangle.md)
- [Class DrawingText](ATAS.Indicators.Drawing.DrawingText.md)
- [Class HorizontalChannel](ATAS.Indicators.Drawing.HorizontalChannel.md)
- [Class HorizontalLine](ATAS.Indicators.Drawing.HorizontalLine.md)
- [Class LineTillTouch](ATAS.Indicators.Drawing.LineTillTouch.md)
- [Class TrendLine](ATAS.Indicators.Drawing.TrendLine.md)

## ATAS.Indicators.Drawing.DrawingText

- [Enum DrawingText.TextAlign](ATAS.Indicators.Drawing.DrawingText.TextAlign.md)

## ATAS.Indicators.Filters

- [Class TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

## ATAS.Indicators.Heatmap

- [Class HeatmapIndicator](ATAS.Indicators.Heatmap.HeatmapIndicator.md)
- [Class HeatmapIndicator<TSettings>](ATAS.Indicators.Heatmap.HeatmapIndicator-1.md)
- [Class HeatmapIndicatorAlert](ATAS.Indicators.Heatmap.HeatmapIndicatorAlert.md)
- [Class HeatmapIndicatorAttribute](ATAS.Indicators.Heatmap.HeatmapIndicatorAttribute.md)
- [Class HeatmapIndicatorColors](ATAS.Indicators.Heatmap.HeatmapIndicatorColors.md)
- [Class HeatmapIndicatorDescriptorBuilder](ATAS.Indicators.Heatmap.HeatmapIndicatorDescriptorBuilder.md)
- [Class HeatmapIndicatorFallbackReWarmGuard](ATAS.Indicators.Heatmap.HeatmapIndicatorFallbackReWarmGuard.md)
- [Class HeatmapIndicatorSeriesHandle<TValue>](ATAS.Indicators.Heatmap.HeatmapIndicatorSeriesHandle-1.md)
- [Class HeatmapIndicatorVisualHandle](ATAS.Indicators.Heatmap.HeatmapIndicatorVisualHandle.md)
- [Class HeatmapLeaseMisuseException](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseException.md)
- [Enum HeatmapLeaseMisuseReason](ATAS.Indicators.Heatmap.HeatmapLeaseMisuseReason.md)
- [Class HeatmapMboDataSnapshot](ATAS.Indicators.Heatmap.HeatmapMboDataSnapshot.md)
- [Struct HeatmapViewport](ATAS.Indicators.Heatmap.HeatmapViewport.md)
- [Class HeatmapWorkingRangeUpdate](ATAS.Indicators.Heatmap.HeatmapWorkingRangeUpdate.md)
- [Interface IHeatmapDisposableIndicator](ATAS.Indicators.Heatmap.IHeatmapDisposableIndicator.md)
- [Interface IHeatmapHistoricalDataLoadedConsumer](ATAS.Indicators.Heatmap.IHeatmapHistoricalDataLoadedConsumer.md)
- [Interface IHeatmapIndicator](ATAS.Indicators.Heatmap.IHeatmapIndicator.md)
- [Interface IHeatmapIndicatorContext](ATAS.Indicators.Heatmap.IHeatmapIndicatorContext.md)
- [Interface IHeatmapIndicatorRuntime](ATAS.Indicators.Heatmap.IHeatmapIndicatorRuntime.md)
- [Interface IHeatmapMboConsumer](ATAS.Indicators.Heatmap.IHeatmapMboConsumer.md)
- [Interface IHeatmapMboDataSource](ATAS.Indicators.Heatmap.IHeatmapMboDataSource.md)
- [Interface IHeatmapMboDataSubscription](ATAS.Indicators.Heatmap.IHeatmapMboDataSubscription.md)
- [Interface IHeatmapPanelHeightSettings](ATAS.Indicators.Heatmap.IHeatmapPanelHeightSettings.md)
- [Interface IHeatmapProfileConsumer](ATAS.Indicators.Heatmap.IHeatmapProfileConsumer.md)
- [Interface IHeatmapSeriesLease<TValue>](ATAS.Indicators.Heatmap.IHeatmapSeriesLease-1.md)
- [Interface IHeatmapSeriesStateNode](ATAS.Indicators.Heatmap.IHeatmapSeriesStateNode.md)
- [Interface IHeatmapTimerConsumer](ATAS.Indicators.Heatmap.IHeatmapTimerConsumer.md)
- [Interface IHeatmapTradeTickConsumer](ATAS.Indicators.Heatmap.IHeatmapTradeTickConsumer.md)
- [Interface IHeatmapVisualLease](ATAS.Indicators.Heatmap.IHeatmapVisualLease.md)
- [Interface IHeatmapVisualState](ATAS.Indicators.Heatmap.IHeatmapVisualState.md)
- [Interface IHeatmapVisualStateLease](ATAS.Indicators.Heatmap.IHeatmapVisualStateLease.md)
- [Interface IHeatmapVisualStateNode](ATAS.Indicators.Heatmap.IHeatmapVisualStateNode.md)
- [Interface IHeatmapWarmupIndicator](ATAS.Indicators.Heatmap.IHeatmapWarmupIndicator.md)

## ATAS.Indicators.Modules

- [Interface IPlatformModuleContext](ATAS.Indicators.Modules.IPlatformModuleContext.md)
- [Interface IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)
- [Class PlatformModule](ATAS.Indicators.Modules.PlatformModule.md)
- [Class PlatformModuleAttribute](ATAS.Indicators.Modules.PlatformModuleAttribute.md)
- [Class PlatformModuleButton](ATAS.Indicators.Modules.PlatformModuleButton.md)
- [Class PlatformModuleIcons](ATAS.Indicators.Modules.PlatformModuleIcons.md)
- [Class PlatformModuleInstrumentInfo](ATAS.Indicators.Modules.PlatformModuleInstrumentInfo.md)
- [Enum PlatformModuleInstrumentState](ATAS.Indicators.Modules.PlatformModuleInstrumentState.md)
- [Class PlatformModuleKeyEventArgs](ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.md)
- [Enum PlatformModuleStandardButtons](ATAS.Indicators.Modules.PlatformModuleStandardButtons.md)

## ATAS.Indicators.News

- [Class Dividend](ATAS.Indicators.News.Dividend.md)
- [Class DividendEvent](ATAS.Indicators.News.DividendEvent.md)
- [Class EarningsEvent](ATAS.Indicators.News.EarningsEvent.md)
- [Class EarningsTrend](ATAS.Indicators.News.EarningsTrend.md)
- [Class EconomicEvent](ATAS.Indicators.News.EconomicEvent.md)
- [Enum EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)
- [Class EconomicEventComparisonExtensions](ATAS.Indicators.News.EconomicEventComparisonExtensions.md)
- [Enum EconomicEventImportance](ATAS.Indicators.News.EconomicEventImportance.md)
- [Interface INewsProvider](ATAS.Indicators.News.INewsProvider.md)
- [Class NewsArticle](ATAS.Indicators.News.NewsArticle.md)
- [Class NewsSentiment](ATAS.Indicators.News.NewsSentiment.md)

## ATAS.Indicators.SmartDom

- [Interface ISmartDomColumnContext](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md)
- [Struct SmartDomCell](ATAS.Indicators.SmartDom.SmartDomCell.md)
- [Class SmartDomColumn](ATAS.Indicators.SmartDom.SmartDomColumn.md)
- [Class SmartDomColumnAttribute](ATAS.Indicators.SmartDom.SmartDomColumnAttribute.md)

## ATAS.Indicators.Technical

- [Class ACBW](ATAS.Indicators.Technical.ACBW.md)
- [Class AccountInfoDisplay](ATAS.Indicators.Technical.AccountInfoDisplay.md)
- [Class ACDC](ATAS.Indicators.Technical.ACDC.md)
- [Class ACR](ATAS.Indicators.Technical.ACR.md)
- [Class ActiveVolume](ATAS.Indicators.Technical.ActiveVolume.md)
- [Class AD](ATAS.Indicators.Technical.AD.md)
- [Class AdaptiveBinaryWaveMA](ATAS.Indicators.Technical.AdaptiveBinaryWaveMA.md)
- [Class AdaptiveRsiAverage](ATAS.Indicators.Technical.AdaptiveRsiAverage.md)
- [Class ADF](ATAS.Indicators.Technical.ADF.md)
- [Class ADR](ATAS.Indicators.Technical.ADR.md)
- [Class ADX](ATAS.Indicators.Technical.ADX.md)
- [Class ADXR](ATAS.Indicators.Technical.ADXR.md)
- [Class Alligator](ATAS.Indicators.Technical.Alligator.md)
- [Class AMA](ATAS.Indicators.Technical.AMA.md)
- [Class Angle](ATAS.Indicators.Technical.Angle.md)
- [Class AroonIndicator](ATAS.Indicators.Technical.AroonIndicator.md)
- [Class AroonOscillator](ATAS.Indicators.Technical.AroonOscillator.md)
- [Class AskBidBars](ATAS.Indicators.Technical.AskBidBars.md)
- [Class ATR](ATAS.Indicators.Technical.ATR.md)
- [Class ATRN](ATAS.Indicators.Technical.ATRN.md)
- [Class AverageDelta](ATAS.Indicators.Technical.AverageDelta.md)
- [Class AveragePriceBar](ATAS.Indicators.Technical.AveragePriceBar.md)
- [Class AwesomeOscillator](ATAS.Indicators.Technical.AwesomeOscillator.md)
- [Class BalanceOI](ATAS.Indicators.Technical.BalanceOI.md)
- [Class BandsEnvelope](ATAS.Indicators.Technical.BandsEnvelope.md)
- [Class BarDifference](ATAS.Indicators.Technical.BarDifference.md)
- [Class BarNumbering](ATAS.Indicators.Technical.BarNumbering.md)
- [Class BarRange](ATAS.Indicators.Technical.BarRange.md)
- [Class BarsPattern](ATAS.Indicators.Technical.BarsPattern.md)
- [Class BarTimer](ATAS.Indicators.Technical.BarTimer.md)
- [Class BarVolumeFilter](ATAS.Indicators.Technical.BarVolumeFilter.md)
- [Class BidAsk](ATAS.Indicators.Technical.BidAsk.md)
- [Class BidAskVR](ATAS.Indicators.Technical.BidAskVR.md)
- [Class BlockMA](ATAS.Indicators.Technical.BlockMA.md)
- [Class BollingerBands](ATAS.Indicators.Technical.BollingerBands.md)
- [Class BollingerBandsBandwidth](ATAS.Indicators.Technical.BollingerBandsBandwidth.md)
- [Class BollingerBandsPercent](ATAS.Indicators.Technical.BollingerBandsPercent.md)
- [Class BollingerSqueeze](ATAS.Indicators.Technical.BollingerSqueeze.md)
- [Class BollingerSqueezeV2](ATAS.Indicators.Technical.BollingerSqueezeV2.md)
- [Class BollingerSqueezeV3](ATAS.Indicators.Technical.BollingerSqueezeV3.md)
- [Class BOP](ATAS.Indicators.Technical.BOP.md)
- [Class BWMA](ATAS.Indicators.Technical.BWMA.md)
- [Class CamarillaPivots](ATAS.Indicators.Technical.CamarillaPivots.md)
- [Class CandleStatistics](ATAS.Indicators.Technical.CandleStatistics.md)
- [Class CAV](ATAS.Indicators.Technical.CAV.md)
- [Class CBI](ATAS.Indicators.Technical.CBI.md)
- [Class CCI](ATAS.Indicators.Technical.CCI.md)
- [Class CFO](ATAS.Indicators.Technical.CFO.md)
- [Class ChaikinOscillator](ATAS.Indicators.Technical.ChaikinOscillator.md)
- [Class ChandeMomentum](ATAS.Indicators.Technical.ChandeMomentum.md)
- [Class ClusterSearch](ATAS.Indicators.Technical.ClusterSearch.md)
- [Class ClusterStatistic](ATAS.Indicators.Technical.ClusterStatistic.md)
- [Class CMF](ATAS.Indicators.Technical.CMF.md)
- [Class CMO](ATAS.Indicators.Technical.CMO.md)
- [Class CMS](ATAS.Indicators.Technical.CMS.md)
- [Class ColorBarHighLow](ATAS.Indicators.Technical.ColorBarHighLow.md)
- [Class ColorBarOpenClose](ATAS.Indicators.Technical.ColorBarOpenClose.md)
- [Class CoppockCurve](ATAS.Indicators.Technical.CoppockCurve.md)
- [Class CotHigh](ATAS.Indicators.Technical.CotHigh.md)
- [Class CumulativeDailyVolume](ATAS.Indicators.Technical.CumulativeDailyVolume.md)
- [Class CumulativeDelta](ATAS.Indicators.Technical.CumulativeDelta.md)
- [Class CurrentPrice](ATAS.Indicators.Technical.CurrentPrice.md)
- [Class CustomClass](ATAS.Indicators.Technical.CustomClass.md)
- [Class DailyChange](ATAS.Indicators.Technical.DailyChange.md)
- [Class DailyHighLow](ATAS.Indicators.Technical.DailyHighLow.md)
- [Class DailyLines](ATAS.Indicators.Technical.DailyLines.md)
- [Class Delta](ATAS.Indicators.Technical.Delta.md)
- [Class DeltaColoredCandles](ATAS.Indicators.Technical.DeltaColoredCandles.md)
- [Class DeltaStrength](ATAS.Indicators.Technical.DeltaStrength.md)
- [Class DeltaTurnaround](ATAS.Indicators.Technical.DeltaTurnaround.md)
- [Class DEMA](ATAS.Indicators.Technical.DEMA.md)
- [Class Demand](ATAS.Indicators.Technical.Demand.md)
- [Class DeMarker](ATAS.Indicators.Technical.DeMarker.md)
- [Class DeTrended](ATAS.Indicators.Technical.DeTrended.md)
- [Class DeTrendedDi](ATAS.Indicators.Technical.DeTrendedDi.md)
- [Class DINeg](ATAS.Indicators.Technical.DINeg.md)
- [Class DIPos](ATAS.Indicators.Technical.DIPos.md)
- [Class Dispersion](ATAS.Indicators.Technical.Dispersion.md)
- [Class DividedByPrice](ATAS.Indicators.Technical.DividedByPrice.md)
- [Class DMI](ATAS.Indicators.Technical.DMI.md)
- [Class DmIndex](ATAS.Indicators.Technical.DmIndex.md)
- [Class DmOscillator](ATAS.Indicators.Technical.DmOscillator.md)
- [Class DOM](ATAS.Indicators.Technical.DOM.md)
- [Class DomPower](ATAS.Indicators.Technical.DomPower.md)
- [Class DomStrength](ATAS.Indicators.Technical.DomStrength.md)
- [Class Donchian](ATAS.Indicators.Technical.Donchian.md)
- [Class DoubleStochastic](ATAS.Indicators.Technical.DoubleStochastic.md)
- [Class DoubleStochasticBressert](ATAS.Indicators.Technical.DoubleStochasticBressert.md)
- [Class DtOscillator](ATAS.Indicators.Technical.DtOscillator.md)
- [Class DX](ATAS.Indicators.Technical.DX.md)
- [Class DynamicLevels](ATAS.Indicators.Technical.DynamicLevels.md)
- [Class DynamicLevelsChannel](ATAS.Indicators.Technical.DynamicLevelsChannel.md)
- [Class ElderRay](ATAS.Indicators.Technical.ElderRay.md)
- [Class EMA](ATAS.Indicators.Technical.EMA.md)
- [Class EMV](ATAS.Indicators.Technical.EMV.md)
- [Class Ergodic](ATAS.Indicators.Technical.Ergodic.md)
- [Class Exhaustion](ATAS.Indicators.Technical.Exhaustion.md)
- [Class ExternalCharts](ATAS.Indicators.Technical.ExternalCharts.md)
- [Class FairValueGap](ATAS.Indicators.Technical.FairValueGap.md)
- [Class FCV](ATAS.Indicators.Technical.FCV.md)
- [Class FilterColor](ATAS.Indicators.Technical.FilterColor.md)
- [Class FisherTransform](ATAS.Indicators.Technical.FisherTransform.md)
- [Class FisherTransformInverse](ATAS.Indicators.Technical.FisherTransformInverse.md)
- [Class FisherTransformInverseRsi](ATAS.Indicators.Technical.FisherTransformInverseRsi.md)
- [Class ForceIndex](ATAS.Indicators.Technical.ForceIndex.md)
- [Class Fractals](ATAS.Indicators.Technical.Fractals.md)
- [Class Gaps](ATAS.Indicators.Technical.Gaps.md)
- [Class GMMA](ATAS.Indicators.Technical.GMMA.md)
- [Class GreatestSwing](ATAS.Indicators.Technical.GreatestSwing.md)
- [Class HeikenAshi](ATAS.Indicators.Technical.HeikenAshi.md)
- [Class HeikenAshiSmoothed](ATAS.Indicators.Technical.HeikenAshiSmoothed.md)
- [Class HerrickPayoff](ATAS.Indicators.Technical.HerrickPayoff.md)
- [Class Highest](ATAS.Indicators.Technical.Highest.md)
- [Class HighLow](ATAS.Indicators.Technical.HighLow.md)
- [Class HMA](ATAS.Indicators.Technical.HMA.md)
- [Class HRanges](ATAS.Indicators.Technical.HRanges.md)
- [Class HurstExponent](ATAS.Indicators.Technical.HurstExponent.md)
- [Class HVR](ATAS.Indicators.Technical.HVR.md)
- [Class Ichimoku](ATAS.Indicators.Technical.Ichimoku.md)
- [Class ImbalanceRatio](ATAS.Indicators.Technical.ImbalanceRatio.md)
- [Class Inertia](ATAS.Indicators.Technical.Inertia.md)
- [Class Inertia2](ATAS.Indicators.Technical.Inertia2.md)
- [Class InitialBalance](ATAS.Indicators.Technical.InitialBalance.md)
- [Class InsideEqualsBar](ATAS.Indicators.Technical.InsideEqualsBar.md)
- [Class KAMA](ATAS.Indicators.Technical.KAMA.md)
- [Class KdFast](ATAS.Indicators.Technical.KdFast.md)
- [Class KDJ](ATAS.Indicators.Technical.KDJ.md)
- [Class KdSlow](ATAS.Indicators.Technical.KdSlow.md)
- [Class KeltnerChannel](ATAS.Indicators.Technical.KeltnerChannel.md)
- [Class Kurtosis](ATAS.Indicators.Technical.Kurtosis.md)
- [Enum LabelPosition](ATAS.Indicators.Technical.LabelPosition.md)
- [Class LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)
- [Class LinearReg](ATAS.Indicators.Technical.LinearReg.md)
- [Enum LineType](ATAS.Indicators.Technical.LineType.md)
- [Class LinRegChannel](ATAS.Indicators.Technical.LinRegChannel.md)
- [Class LinRegSlope](ATAS.Indicators.Technical.LinRegSlope.md)
- [Class Logo](ATAS.Indicators.Technical.Logo.md)
- [Class Lowest](ATAS.Indicators.Technical.Lowest.md)
- [Class MACD](ATAS.Indicators.Technical.MACD.md)
- [Class MacdBbImproved](ATAS.Indicators.Technical.MacdBbImproved.md)
- [Class MacdBbStandart](ATAS.Indicators.Technical.MacdBbStandart.md)
- [Class MacdLeader](ATAS.Indicators.Technical.MacdLeader.md)
- [Class MacdVW](ATAS.Indicators.Technical.MacdVW.md)
- [Class MaDifference](ATAS.Indicators.Technical.MaDifference.md)
- [Class MaEnvelope](ATAS.Indicators.Technical.MaEnvelope.md)
- [Class MarginZones](ATAS.Indicators.Technical.MarginZones.md)
- [Class MarketFacilitation](ATAS.Indicators.Technical.MarketFacilitation.md)
- [Class MarketPower](ATAS.Indicators.Technical.MarketPower.md)
- [Class MaxLevels](ATAS.Indicators.Technical.MaxLevels.md)
- [Class McClellanOscillator](ATAS.Indicators.Technical.McClellanOscillator.md)
- [Class MeanDev](ATAS.Indicators.Technical.MeanDev.md)
- [Class MFI](ATAS.Indicators.Technical.MFI.md)
- [Class MMed](ATAS.Indicators.Technical.MMed.md)
- [Class Momentum](ATAS.Indicators.Technical.Momentum.md)
- [Class MomentumOscillator](ATAS.Indicators.Technical.MomentumOscillator.md)
- [Class MomentumTrend](ATAS.Indicators.Technical.MomentumTrend.md)
- [Class MovingAverage](ATAS.Indicators.Technical.MovingAverage.md)
- [Class MSI](ATAS.Indicators.Technical.MSI.md)
- [Class MultiMarketPower](ATAS.Indicators.Technical.MultiMarketPower.md)
- [Class MurrayMath](ATAS.Indicators.Technical.MurrayMath.md)
- [Class MutualFundBars](ATAS.Indicators.Technical.MutualFundBars.md)
- [Class NotifiableObject](ATAS.Indicators.Technical.NotifiableObject.md)
- [Class OBV](ATAS.Indicators.Technical.OBV.md)
- [Class OHLCPlus](ATAS.Indicators.Technical.OHLCPlus.md)
- [Class OIAnalyzer](ATAS.Indicators.Technical.OIAnalyzer.md)
- [Class OpenInterest](ATAS.Indicators.Technical.OpenInterest.md)
- [Class OpenLine](ATAS.Indicators.Technical.OpenLine.md)
- [Class OrderBlock](ATAS.Indicators.Technical.OrderBlock.md)
- [Class OrderBookAlerts](ATAS.Indicators.Technical.OrderBookAlerts.md)
- [Class OrderFlow](ATAS.Indicators.Technical.OrderFlow.md)
- [Class OSMA](ATAS.Indicators.Technical.OSMA.md)
- [Class OutsideBar](ATAS.Indicators.Technical.OutsideBar.md)
- [Class ParabolicSAR](ATAS.Indicators.Technical.ParabolicSAR.md)
- [Class PercentagePrice](ATAS.Indicators.Technical.PercentagePrice.md)
- [Enum PictureChoiceSample](ATAS.Indicators.Technical.PictureChoiceSample.md)
- [Class Pivots](ATAS.Indicators.Technical.Pivots.md)
- [Class PolarizedFractal](ATAS.Indicators.Technical.PolarizedFractal.md)
- [Class QQE](ATAS.Indicators.Technical.QQE.md)
- [Class QStick](ATAS.Indicators.Technical.QStick.md)
- [Class Ratio](ATAS.Indicators.Technical.Ratio.md)
- [Class RelativeVigorIndex](ATAS.Indicators.Technical.RelativeVigorIndex.md)
- [Class RelativeVolume](ATAS.Indicators.Technical.RelativeVolume.md)
- [Class Repulse](ATAS.Indicators.Technical.Repulse.md)
- [Class RMI](ATAS.Indicators.Technical.RMI.md)
- [Class RMO](ATAS.Indicators.Technical.RMO.md)
- [Class ROC](ATAS.Indicators.Technical.ROC.md)
- [Class RolloverDates](ATAS.Indicators.Technical.RolloverDates.md)
- [Class RoundNr](ATAS.Indicators.Technical.RoundNr.md)
- [Class RSI](ATAS.Indicators.Technical.RSI.md)
- [Class RVI](ATAS.Indicators.Technical.RVI.md)
- [Class RVI2](ATAS.Indicators.Technical.RVI2.md)
- [Class RWI](ATAS.Indicators.Technical.RWI.md)
- [Class SampleCustomViewIndicator](ATAS.Indicators.Technical.SampleCustomViewIndicator.md)
- [Class SampleProperties](ATAS.Indicators.Technical.SampleProperties.md)
- [Class SchaffTrendCycle](ATAS.Indicators.Technical.SchaffTrendCycle.md)
- [Class SessionColor](ATAS.Indicators.Technical.SessionColor.md)
- [Class SMA](ATAS.Indicators.Technical.SMA.md)
- [Class SMMA](ATAS.Indicators.Technical.SMMA.md)
- [Class SpeedOfTape](ATAS.Indicators.Technical.SpeedOfTape.md)
- [Class SpreadVolume](ATAS.Indicators.Technical.SpreadVolume.md)
- [Class SPVO](ATAS.Indicators.Technical.SPVO.md)
- [Class SqueezeMomentum](ATAS.Indicators.Technical.SqueezeMomentum.md)
- [Class StackedImbalance](ATAS.Indicators.Technical.StackedImbalance.md)
- [Class StarcBands](ATAS.Indicators.Technical.StarcBands.md)
- [Class StdDev](ATAS.Indicators.Technical.StdDev.md)
- [Class StdDevBands](ATAS.Indicators.Technical.StdDevBands.md)
- [Class StdErrBands](ATAS.Indicators.Technical.StdErrBands.md)
- [Class Stochastic](ATAS.Indicators.Technical.Stochastic.md)
- [Class StochasticDiNapoli](ATAS.Indicators.Technical.StochasticDiNapoli.md)
- [Class StochasticMomentum](ATAS.Indicators.Technical.StochasticMomentum.md)
- [Class StochasticRsi](ATAS.Indicators.Technical.StochasticRsi.md)
- [Class StohasticPercentile](ATAS.Indicators.Technical.StohasticPercentile.md)
- [Class SuperTrend](ATAS.Indicators.Technical.SuperTrend.md)
- [Class SwingHighLow](ATAS.Indicators.Technical.SwingHighLow.md)
- [Class SWWMA](ATAS.Indicators.Technical.SWWMA.md)
- [Class SyntheticVix](ATAS.Indicators.Technical.SyntheticVix.md)
- [Class SZMA](ATAS.Indicators.Technical.SZMA.md)
- [Class T3](ATAS.Indicators.Technical.T3.md)
- [Class TapePattern](ATAS.Indicators.Technical.TapePattern.md)
- [Class TDSequential](ATAS.Indicators.Technical.TDSequential.md)
- [Class TEMA](ATAS.Indicators.Technical.TEMA.md)
- [Class TMA](ATAS.Indicators.Technical.TMA.md)
- [Class TradesOnChart](ATAS.Indicators.Technical.TradesOnChart.md)
- [Class TRIX](ATAS.Indicators.Technical.TRIX.md)
- [Class TrueRange](ATAS.Indicators.Technical.TrueRange.md)
- [Class TSI](ATAS.Indicators.Technical.TSI.md)
- [Class TVI](ATAS.Indicators.Technical.TVI.md)
- [Class UltimateOscillator](ATAS.Indicators.Technical.UltimateOscillator.md)
- [Class UnfinishedAuctionMod](ATAS.Indicators.Technical.UnfinishedAuctionMod.md)
- [Class UpDownVolumeRatio](ATAS.Indicators.Technical.UpDownVolumeRatio.md)
- [Class VBRR](ATAS.Indicators.Technical.VBRR.md)
- [Class VerticalGrid](ATAS.Indicators.Technical.VerticalGrid.md)
- [Class VerticalHorizontalFilter](ATAS.Indicators.Technical.VerticalHorizontalFilter.md)
- [Class VolatilityChaikins](ATAS.Indicators.Technical.VolatilityChaikins.md)
- [Class VolatilityHist](ATAS.Indicators.Technical.VolatilityHist.md)
- [Class VolatilityTrend](ATAS.Indicators.Technical.VolatilityTrend.md)
- [Class Volume](ATAS.Indicators.Technical.Volume.md)
- [Class VolumeIndex](ATAS.Indicators.Technical.VolumeIndex.md)
- [Class VolumeOnChart](ATAS.Indicators.Technical.VolumeOnChart.md)
- [Class VolumePerTrade](ATAS.Indicators.Technical.VolumePerTrade.md)
- [Class VolumeSupResZones](ATAS.Indicators.Technical.VolumeSupResZones.md)
- [Class VolumeTrend](ATAS.Indicators.Technical.VolumeTrend.md)
- [Class VolumeZone](ATAS.Indicators.Technical.VolumeZone.md)
- [Class Vortex](ATAS.Indicators.Technical.Vortex.md)
- [Class VPF](ATAS.Indicators.Technical.VPF.md)
- [Class VsaBetterVolume](ATAS.Indicators.Technical.VsaBetterVolume.md)
- [Class VsaWsd](ATAS.Indicators.Technical.VsaWsd.md)
- [Class VWAP](ATAS.Indicators.Technical.VWAP.md)
- [Class VWMA](ATAS.Indicators.Technical.VWMA.md)
- [Class WAD](ATAS.Indicators.Technical.WAD.md)
- [Class WAO](ATAS.Indicators.Technical.WAO.md)
- [Class Watermark](ATAS.Indicators.Technical.Watermark.md)
- [Class Wavetrend](ATAS.Indicators.Technical.Wavetrend.md)
- [Class WeissWave](ATAS.Indicators.Technical.WeissWave.md)
- [Class WilliamsR](ATAS.Indicators.Technical.WilliamsR.md)
- [Class WMA](ATAS.Indicators.Technical.WMA.md)
- [Class WoodiesCCI](ATAS.Indicators.Technical.WoodiesCCI.md)
- [Class WPR](ATAS.Indicators.Technical.WPR.md)
- [Class WWMA](ATAS.Indicators.Technical.WWMA.md)
- [Class Zigzag](ATAS.Indicators.Technical.Zigzag.md)
- [Class ZLEMA](ATAS.Indicators.Technical.ZLEMA.md)
- [Class ZScore](ATAS.Indicators.Technical.ZScore.md)

## ATAS.Indicators.Technical.AccountInfoDisplay

- [Enum AccountInfoDisplay.HorizontalAlignment](ATAS.Indicators.Technical.AccountInfoDisplay.HorizontalAlignment.md)
- [Enum AccountInfoDisplay.VerticalAlignment](ATAS.Indicators.Technical.AccountInfoDisplay.VerticalAlignment.md)

## ATAS.Indicators.Technical.ActiveVolume

- [Enum ActiveVolume.CalcMode](ATAS.Indicators.Technical.ActiveVolume.CalcMode.md)

## ATAS.Indicators.Technical.ADR

- [Enum ADR.ControlPoint](ATAS.Indicators.Technical.ADR.ControlPoint.md)

## ATAS.Indicators.Technical.AverageDelta

- [Enum AverageDelta.CalculationType](ATAS.Indicators.Technical.AverageDelta.CalculationType.md)

## ATAS.Indicators.Technical.AveragePriceBar

- [Enum AveragePriceBar.Mode](ATAS.Indicators.Technical.AveragePriceBar.Mode.md)

## ATAS.Indicators.Technical.BandsEnvelope

- [Enum BandsEnvelope.Mode](ATAS.Indicators.Technical.BandsEnvelope.Mode.md)

## ATAS.Indicators.Technical.BarsPattern

- [Enum BarsPattern.Direction](ATAS.Indicators.Technical.BarsPattern.Direction.md)
- [Enum BarsPattern.MaxVolumeLocation](ATAS.Indicators.Technical.BarsPattern.MaxVolumeLocation.md)

## ATAS.Indicators.Technical.BarTimer

- [Enum BarTimer.Format](ATAS.Indicators.Technical.BarTimer.Format.md)
- [Enum BarTimer.Location](ATAS.Indicators.Technical.BarTimer.Location.md)
- [Enum BarTimer.Mode](ATAS.Indicators.Technical.BarTimer.Mode.md)

## ATAS.Indicators.Technical.BarVolumeFilter

- [Enum BarVolumeFilter.VolumeType](ATAS.Indicators.Technical.BarVolumeFilter.VolumeType.md)

## ATAS.Indicators.Technical.BidAskVR

- [Enum BidAskVR.Mode](ATAS.Indicators.Technical.BidAskVR.Mode.md)
- [Enum BidAskVR.MovingType](ATAS.Indicators.Technical.BidAskVR.MovingType.md)

## ATAS.Indicators.Technical.BollingerBandsPercent

- [Enum BollingerBandsPercent.Mode](ATAS.Indicators.Technical.BollingerBandsPercent.Mode.md)

## ATAS.Indicators.Technical.CandleStatistics

- [Enum CandleStatistics.LabelLocations](ATAS.Indicators.Technical.CandleStatistics.LabelLocations.md)

## ATAS.Indicators.Technical.ClusterSearch

- [Enum ClusterSearch.CalcMode](ATAS.Indicators.Technical.ClusterSearch.CalcMode.md)
- [Enum ClusterSearch.CandleDirection](ATAS.Indicators.Technical.ClusterSearch.CandleDirection.md)
- [Enum ClusterSearch.PriceLocation](ATAS.Indicators.Technical.ClusterSearch.PriceLocation.md)

## ATAS.Indicators.Technical.ClusterStatistic

- [Enum ClusterStatistic.DataType](ATAS.Indicators.Technical.ClusterStatistic.DataType.md)
- [Class ClusterStatistic.RenderInfo](ATAS.Indicators.Technical.ClusterStatistic.RenderInfo.md)
- [Class ClusterStatistic.RenderOrder](ATAS.Indicators.Technical.ClusterStatistic.RenderOrder.md)
- [Enum ClusterStatistic.SessionMode](ATAS.Indicators.Technical.ClusterStatistic.SessionMode.md)
- [Class ClusterStatistic.SortedRows](ATAS.Indicators.Technical.ClusterStatistic.SortedRows.md)

## ATAS.Indicators.Technical.CotHigh

- [Enum CotHigh.CotMode](ATAS.Indicators.Technical.CotHigh.CotMode.md)

## ATAS.Indicators.Technical.CumulativeDelta

- [Enum CumulativeDelta.SessionDeltaVisualMode](ATAS.Indicators.Technical.CumulativeDelta.SessionDeltaVisualMode.md)
- [Enum CumulativeDelta.SessionMode](ATAS.Indicators.Technical.CumulativeDelta.SessionMode.md)

## ATAS.Indicators.Technical.DailyChange

- [Enum DailyChange.Align](ATAS.Indicators.Technical.DailyChange.Align.md)
- [Enum DailyChange.CalculationType](ATAS.Indicators.Technical.DailyChange.CalculationType.md)
- [Enum DailyChange.ValueType](ATAS.Indicators.Technical.DailyChange.ValueType.md)

## ATAS.Indicators.Technical.DailyLines

- [Enum DailyLines.PeriodType](ATAS.Indicators.Technical.DailyLines.PeriodType.md)

## ATAS.Indicators.Technical.Delta

- [Enum Delta.BarDirection](ATAS.Indicators.Technical.Delta.BarDirection.md)
- [Enum Delta.DeltaType](ATAS.Indicators.Technical.Delta.DeltaType.md)
- [Enum Delta.DeltaVisualMode](ATAS.Indicators.Technical.Delta.DeltaVisualMode.md)
- [Enum Delta.Location](ATAS.Indicators.Technical.Delta.Location.md)

## ATAS.Indicators.Technical.DeltaStrength

- [Enum DeltaStrength.FilterType](ATAS.Indicators.Technical.DeltaStrength.FilterType.md)

## ATAS.Indicators.Technical.DOM

- [Enum DOM.DepthChangesMode](ATAS.Indicators.Technical.DOM.DepthChangesMode.md)
- [Enum DOM.Mode](ATAS.Indicators.Technical.DOM.Mode.md)
- [Class DOM.VolumeInfo](ATAS.Indicators.Technical.DOM.VolumeInfo.md)

## ATAS.Indicators.Technical.DynamicLevels

- [Class DynamicLevels.DynamicCandle](ATAS.Indicators.Technical.DynamicLevels.DynamicCandle.md)
- [Enum DynamicLevels.MiddleClusterType](ATAS.Indicators.Technical.DynamicLevels.MiddleClusterType.md)
- [Enum DynamicLevels.Period](ATAS.Indicators.Technical.DynamicLevels.Period.md)
- [Enum DynamicLevels.VolumeVizualizationType](ATAS.Indicators.Technical.DynamicLevels.VolumeVizualizationType.md)

## ATAS.Indicators.Technical.DynamicLevelsChannel

- [Enum DynamicLevelsChannel.CalculationMode](ATAS.Indicators.Technical.DynamicLevelsChannel.CalculationMode.md)

## ATAS.Indicators.Technical.EMV

- [Enum EMV.MovingType](ATAS.Indicators.Technical.EMV.MovingType.md)

## ATAS.Indicators.Technical.Exhaustion

- [Enum Exhaustion.CalcModes](ATAS.Indicators.Technical.Exhaustion.CalcModes.md)

## ATAS.Indicators.Technical.ExternalCharts

- [Class ExternalCharts.RectangleInfo](ATAS.Indicators.Technical.ExternalCharts.RectangleInfo.md)
- [Enum ExternalCharts.TimeFrameScale](ATAS.Indicators.Technical.ExternalCharts.TimeFrameScale.md)

## ATAS.Indicators.Technical.FairValueGap

- [Enum FairValueGap.TimeFrameScale](ATAS.Indicators.Technical.FairValueGap.TimeFrameScale.md)

## ATAS.Indicators.Technical.Fractals

- [Enum Fractals.ShowMode](ATAS.Indicators.Technical.Fractals.ShowMode.md)

## ATAS.Indicators.Technical.HRanges

- [Enum HRanges.Direction](ATAS.Indicators.Technical.HRanges.Direction.md)

## ATAS.Indicators.Technical.HurstExponent

- [Enum HurstExponent.Period](ATAS.Indicators.Technical.HurstExponent.Period.md)

## ATAS.Indicators.Technical.InitialBalance

- [Enum InitialBalance.PeriodType](ATAS.Indicators.Technical.InitialBalance.PeriodType.md)

## ATAS.Indicators.Technical.InsideEqualsBar

- [Enum InsideEqualsBar.CandleAreaMode](ATAS.Indicators.Technical.InsideEqualsBar.CandleAreaMode.md)
- [Enum InsideEqualsBar.ToleranceMode](ATAS.Indicators.Technical.InsideEqualsBar.ToleranceMode.md)

## ATAS.Indicators.Technical.LinRegChannel

- [Enum LinRegChannel.InputType](ATAS.Indicators.Technical.LinRegChannel.InputType.md)

## ATAS.Indicators.Technical.Logo

- [Enum Logo.Location](ATAS.Indicators.Technical.Logo.Location.md)

## ATAS.Indicators.Technical.MaEnvelope

- [Enum MaEnvelope.Mode](ATAS.Indicators.Technical.MaEnvelope.Mode.md)

## ATAS.Indicators.Technical.MarginZones

- [Enum MarginZones.ZoneDirection](ATAS.Indicators.Technical.MarginZones.ZoneDirection.md)

## ATAS.Indicators.Technical.MaxLevels

- [Enum MaxLevels.MaxLevelType](ATAS.Indicators.Technical.MaxLevels.MaxLevelType.md)

## ATAS.Indicators.Technical.MovingAverage

- [Enum MovingAverage.MovingType](ATAS.Indicators.Technical.MovingAverage.MovingType.md)

## ATAS.Indicators.Technical.MurrayMath

- [Enum MurrayMath.FrameMultiplierEnum](ATAS.Indicators.Technical.MurrayMath.FrameMultiplierEnum.md)
- [Enum MurrayMath.FrameSizeEnum](ATAS.Indicators.Technical.MurrayMath.FrameSizeEnum.md)

## ATAS.Indicators.Technical.OIAnalyzer

- [Enum OIAnalyzer.CalcMode](ATAS.Indicators.Technical.OIAnalyzer.CalcMode.md)
- [Enum OIAnalyzer.Mode](ATAS.Indicators.Technical.OIAnalyzer.Mode.md)
- [Class OIAnalyzer.Range](ATAS.Indicators.Technical.OIAnalyzer.Range.md)

## ATAS.Indicators.Technical.OpenInterest

- [Enum OpenInterest.OpenInterestMode](ATAS.Indicators.Technical.OpenInterest.OpenInterestMode.md)

## ATAS.Indicators.Technical.OpenLine

- [Class OpenLine.Session](ATAS.Indicators.Technical.OpenLine.Session.md)

## ATAS.Indicators.Technical.OrderBookAlerts

- [Enum OrderBookAlerts.PriceOffsetMode](ATAS.Indicators.Technical.OrderBookAlerts.PriceOffsetMode.md)

## ATAS.Indicators.Technical.OrderFlow

- [Enum OrderFlow.TradesType](ATAS.Indicators.Technical.OrderFlow.TradesType.md)
- [Enum OrderFlow.VisualType](ATAS.Indicators.Technical.OrderFlow.VisualType.md)

## ATAS.Indicators.Technical.Pivots

- [Enum Pivots.Formula](ATAS.Indicators.Technical.Pivots.Formula.md)
- [Enum Pivots.Period](ATAS.Indicators.Technical.Pivots.Period.md)
- [Enum Pivots.TextLocation](ATAS.Indicators.Technical.Pivots.TextLocation.md)

## ATAS.Indicators.Technical.ROC

- [Enum ROC.Mode](ATAS.Indicators.Technical.ROC.Mode.md)

## ATAS.Indicators.Technical.SampleProperties

- [Class SampleProperties.Entity](ATAS.Indicators.Technical.SampleProperties.Entity.md)
- [Enum SampleProperties.FilterTypes](ATAS.Indicators.Technical.SampleProperties.FilterTypes.md)
- [Class SampleProperties.Range](ATAS.Indicators.Technical.SampleProperties.Range.md)

## ATAS.Indicators.Technical.SessionColor

- [Class SessionColor.SessionSettings](ATAS.Indicators.Technical.SessionColor.SessionSettings.md)

## ATAS.Indicators.Technical.SpeedOfTape

- [Enum SpeedOfTape.SpeedOfTapeType](ATAS.Indicators.Technical.SpeedOfTape.SpeedOfTapeType.md)

## ATAS.Indicators.Technical.TapePattern

- [Enum TapePattern.TicksType](ATAS.Indicators.Technical.TapePattern.TicksType.md)

## ATAS.Indicators.Technical.TradesOnChart

- [Enum TradesOnChart.LabelDisplayMode](ATAS.Indicators.Technical.TradesOnChart.LabelDisplayMode.md)

## ATAS.Indicators.Technical.UpDownVolumeRatio

- [Enum UpDownVolumeRatio.CalculationMode](ATAS.Indicators.Technical.UpDownVolumeRatio.CalculationMode.md)
- [Enum UpDownVolumeRatio.MovingType](ATAS.Indicators.Technical.UpDownVolumeRatio.MovingType.md)

## ATAS.Indicators.Technical.VerticalGrid

- [Enum VerticalGrid.PeriodMode](ATAS.Indicators.Technical.VerticalGrid.PeriodMode.md)

## ATAS.Indicators.Technical.VerticalHorizontalFilter

- [Enum VerticalHorizontalFilter.InputType](ATAS.Indicators.Technical.VerticalHorizontalFilter.InputType.md)

## ATAS.Indicators.Technical.Volume

- [Enum Volume.InputType](ATAS.Indicators.Technical.Volume.InputType.md)
- [Enum Volume.Location](ATAS.Indicators.Technical.Volume.Location.md)

## ATAS.Indicators.Technical.VolumeIndex

- [Enum VolumeIndex.Mode](ATAS.Indicators.Technical.VolumeIndex.Mode.md)

## ATAS.Indicators.Technical.VolumeSupResZones

- [Enum VolumeSupResZones.DisplayMode](ATAS.Indicators.Technical.VolumeSupResZones.DisplayMode.md)
- [Enum VolumeSupResZones.LabelLocations](ATAS.Indicators.Technical.VolumeSupResZones.LabelLocations.md)
- [Enum VolumeSupResZones.TimeFrameScale](ATAS.Indicators.Technical.VolumeSupResZones.TimeFrameScale.md)

## ATAS.Indicators.Technical.VWAP

- [Enum VWAP.VolumeType](ATAS.Indicators.Technical.VWAP.VolumeType.md)
- [Enum VWAP.VWAPMode](ATAS.Indicators.Technical.VWAP.VWAPMode.md)
- [Enum VWAP.VWAPPeriodType](ATAS.Indicators.Technical.VWAP.VWAPPeriodType.md)

## ATAS.Indicators.Technical.Watermark

- [Enum Watermark.Location](ATAS.Indicators.Technical.Watermark.Location.md)

## ATAS.Indicators.Technical.Zigzag

- [Enum Zigzag.Mode](ATAS.Indicators.Technical.Zigzag.Mode.md)
- [Enum Zigzag.TimeFormat](ATAS.Indicators.Technical.Zigzag.TimeFormat.md)

## ATAS.Indicators.ValueDataSeries

- [Class ValueDataSeries.BarColors](ATAS.Indicators.ValueDataSeries.BarColors.md)

## ATAS.Indicators.Watchlist

- [Class WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md)
- [Class WatchlistColumn](ATAS.Indicators.Watchlist.WatchlistColumn.md)
- [Class WatchlistColumnAttribute](ATAS.Indicators.Watchlist.WatchlistColumnAttribute.md)

## ATAS.Strategies

- [Namespace ATAS.Strategies.Chart](ATAS.Strategies.Chart.md)
- [Interface IStrategy](ATAS.Strategies.IStrategy.md)
- [Enum StrategyErrorTypes](ATAS.Strategies.StrategyErrorTypes.md)
- [Class StrategyNotificationEventArgs](ATAS.Strategies.StrategyNotificationEventArgs.md)
- [Class StrategyStateChangedEventArgs](ATAS.Strategies.StrategyStateChangedEventArgs.md)
- [Class StrategyStateDescription](ATAS.Strategies.StrategyStateDescription.md)
- [Enum StrategyStates](ATAS.Strategies.StrategyStates.md)

## ATAS.Strategies.Chart

- [Class ChartStrategy](ATAS.Strategies.Chart.ChartStrategy.md)
- [Interface IChartStrategy](ATAS.Strategies.Chart.IChartStrategy.md)

## index

- [API reference](index.md)

## OFT

- [Namespace OFT.Attributes](OFT.Attributes.md)
- [Namespace OFT.Core](OFT.Core.md)
- [Namespace OFT.Rendering](OFT.Rendering.md)

## OFT.Attributes

- [Enum DataSeriesTypes](OFT.Attributes.DataSeriesTypes.md)
- [Namespace OFT.Attributes.Editors](OFT.Attributes.Editors.md)
- [Class EnabledWhenAttribute](OFT.Attributes.EnabledWhenAttribute.md)
- [Class Extensions](OFT.Attributes.Extensions.md)
- [Class FeatureIdAttribute](OFT.Attributes.FeatureIdAttribute.md)
- [Class HelpLinkAttribute](OFT.Attributes.HelpLinkAttribute.md)
- [Class IgnoreCloneAttribute](OFT.Attributes.IgnoreCloneAttribute.md)
- [Class LogoAttribute](OFT.Attributes.LogoAttribute.md)
- [Class MappingAttribute](OFT.Attributes.MappingAttribute.md)
- [Class ModuleHelpLinkAttribute](OFT.Attributes.ModuleHelpLinkAttribute.md)
- [Class ParameterAttribute](OFT.Attributes.ParameterAttribute.md)
- [Class ReferralLinkAttribute](OFT.Attributes.ReferralLinkAttribute.md)
- [Class RegisterLinkAttribute](OFT.Attributes.RegisterLinkAttribute.md)
- [Class RequiredWhenAttribute](OFT.Attributes.RequiredWhenAttribute.md)
- [Class SupportedExchangesAttribute](OFT.Attributes.SupportedExchangesAttribute.md)
- [Class TabAttribute](OFT.Attributes.TabAttribute.md)
- [Class VisibleWhenAttribute](OFT.Attributes.VisibleWhenAttribute.md)

## OFT.Attributes.Editors

- [Class CheckEditorAttribute](OFT.Attributes.Editors.CheckEditorAttribute.md)
- [Class ComboBoxEditorAttribute](OFT.Attributes.Editors.ComboBoxEditorAttribute.md)
- [Class ContextActionAttribute](OFT.Attributes.Editors.ContextActionAttribute.md)
- [Class DataSeriesEditorAttribute](OFT.Attributes.Editors.DataSeriesEditorAttribute.md)
- [Class IsExpandedAttribute](OFT.Attributes.Editors.IsExpandedAttribute.md)
- [Class MaskAttribute](OFT.Attributes.Editors.MaskAttribute.md)
- [Enum MaskTypes](OFT.Attributes.Editors.MaskTypes.md)
- [Class NumericEditorAttribute](OFT.Attributes.Editors.NumericEditorAttribute.md)
- [Enum NumericEditorTypes](OFT.Attributes.Editors.NumericEditorTypes.md)
- [Class PostValueModeAttribute](OFT.Attributes.Editors.PostValueModeAttribute.md)
- [Enum PostValueModes](OFT.Attributes.Editors.PostValueModes.md)
- [Enum SelectAllOnModes](OFT.Attributes.Editors.SelectAllOnModes.md)
- [Class SelectDirectoryEditorAttribute](OFT.Attributes.Editors.SelectDirectoryEditorAttribute.md)
- [Class SelectFileEditorAttribute](OFT.Attributes.Editors.SelectFileEditorAttribute.md)
- [Enum SelectFileTypes](OFT.Attributes.Editors.SelectFileTypes.md)
- [Class SoundComboBoxEditorAttribute](OFT.Attributes.Editors.SoundComboBoxEditorAttribute.md)
- [Class TextEditorAttribute](OFT.Attributes.Editors.TextEditorAttribute.md)

## OFT.Core

- [Class BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md)
- [Class BaseConnectorSettings<T, TSelf>](OFT.Core.BaseConnectorSettings-2.md)
- [Enum ConnectorFeatures](OFT.Core.ConnectorFeatures.md)
- [Enum ConnectorSettingsTypes](OFT.Core.ConnectorSettingsTypes.md)
- [Interface IConnectorSettings](OFT.Core.IConnectorSettings.md)
- [Interface IConnectorSettingsSupportInitialization](OFT.Core.IConnectorSettingsSupportInitialization.md)
- [Interface ILoginPasswordConnectorSettings](OFT.Core.ILoginPasswordConnectorSettings.md)

## OFT.Rendering

- [Namespace OFT.Rendering.Context](OFT.Rendering.Context.md)
- [Namespace OFT.Rendering.Control](OFT.Rendering.Control.md)
- [Class DrawingLayout](OFT.Rendering.DrawingLayout.md)
- [Class Extensions](OFT.Rendering.Extensions.md)
- [Namespace OFT.Rendering.Heatmap](OFT.Rendering.Heatmap.md)
- [Namespace OFT.Rendering.Helpers](OFT.Rendering.Helpers.md)
- [Interface IBitmapImage](OFT.Rendering.IBitmapImage.md)
- [Class RenderException](OFT.Rendering.RenderException.md)
- [Namespace OFT.Rendering.Settings](OFT.Rendering.Settings.md)
- [Enum StdCursor](OFT.Rendering.StdCursor.md)
- [Namespace OFT.Rendering.Tools](OFT.Rendering.Tools.md)

## OFT.Rendering.Context

- [Namespace OFT.Rendering.Context.GDIPlus](OFT.Rendering.Context.GDIPlus.md)
- [Interface IRenderContextSettings](OFT.Rendering.Context.IRenderContextSettings.md)
- [Interface IStringMeasure](OFT.Rendering.Context.IStringMeasure.md)
- [Class RenderContext](OFT.Rendering.Context.RenderContext.md)
- [Class RenderContextExtensions](OFT.Rendering.Context.RenderContextExtensions.md)
- [Enum RenderInterpolationModes](OFT.Rendering.Context.RenderInterpolationModes.md)
- [Enum RenderSmoothingModes](OFT.Rendering.Context.RenderSmoothingModes.md)
- [Enum RenderTextRenderingHint](OFT.Rendering.Context.RenderTextRenderingHint.md)
- [Struct TooltipInfo](OFT.Rendering.Context.TooltipInfo.md)

## OFT.Rendering.Context.GDIPlus

- [Class GDIPlusExtensions](OFT.Rendering.Context.GDIPlus.GDIPlusExtensions.md)

## OFT.Rendering.Control

- [Interface IRenderControl](OFT.Rendering.Control.IRenderControl.md)
- [Enum RenderControlDragDropEffects](OFT.Rendering.Control.RenderControlDragDropEffects.md)
- [Class RenderControlDragEventArgs](OFT.Rendering.Control.RenderControlDragEventArgs.md)
- [Delegate RenderControlDragEventHandler](OFT.Rendering.Control.RenderControlDragEventHandler.md)
- [Enum RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)
- [Enum RenderControlMouseButtons](OFT.Rendering.Control.RenderControlMouseButtons.md)
- [Class RenderControlMouseCaptureEventArgs](OFT.Rendering.Control.RenderControlMouseCaptureEventArgs.md)
- [Class RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)
- [Delegate RenderControlMouseEventHandler](OFT.Rendering.Control.RenderControlMouseEventHandler.md)

## OFT.Rendering.Heatmap

- [Struct AggregatedTrade](OFT.Rendering.Heatmap.AggregatedTrade.md)
- [Struct HeatmapBarData](OFT.Rendering.Heatmap.HeatmapBarData.md)
- [Class HeatmapControl](OFT.Rendering.Heatmap.HeatmapControl.md)
- [Class HeatmapExtensions](OFT.Rendering.Heatmap.HeatmapExtensions.md)
- [Class HeatmapIndicatorColorScheme](OFT.Rendering.Heatmap.HeatmapIndicatorColorScheme.md)
- [Class HeatmapIndicatorDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptor.md)
- [Struct HeatmapIndicatorDescriptorIdentity](OFT.Rendering.Heatmap.HeatmapIndicatorDescriptorIdentity.md)
- [Enum HeatmapIndicatorPanelRenderMode](OFT.Rendering.Heatmap.HeatmapIndicatorPanelRenderMode.md)
- [Struct HeatmapIndicatorProfileRangeRequest](OFT.Rendering.Heatmap.HeatmapIndicatorProfileRangeRequest.md)
- [Struct HeatmapIndicatorSample<TValue>](OFT.Rendering.Heatmap.HeatmapIndicatorSample-1.md)
- [Enum HeatmapIndicatorScalarScaleMode](OFT.Rendering.Heatmap.HeatmapIndicatorScalarScaleMode.md)
- [Class HeatmapIndicatorSeriesDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesDescriptor.md)
- [Enum HeatmapIndicatorSeriesRole](OFT.Rendering.Heatmap.HeatmapIndicatorSeriesRole.md)
- [Class HeatmapIndicatorTimerTick](OFT.Rendering.Heatmap.HeatmapIndicatorTimerTick.md)
- [Enum HeatmapIndicatorValueKind](OFT.Rendering.Heatmap.HeatmapIndicatorValueKind.md)
- [Class HeatmapIndicatorVisualDescriptor](OFT.Rendering.Heatmap.HeatmapIndicatorVisualDescriptor.md)
- [Enum HeatmapIndicatorVisualKind](OFT.Rendering.Heatmap.HeatmapIndicatorVisualKind.md)
- [Class HeatmapIndicatorVisualPresentation](OFT.Rendering.Heatmap.HeatmapIndicatorVisualPresentation.md)
- [Struct HeatmapIndicatorVisualSample](OFT.Rendering.Heatmap.HeatmapIndicatorVisualSample.md)
- [Class HeatmapIndicatorVisualStyle](OFT.Rendering.Heatmap.HeatmapIndicatorVisualStyle.md)
- [Class HeatmapIndicatorWarmupBundle](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupBundle.md)
- [Class HeatmapIndicatorWarmupRequest](OFT.Rendering.Heatmap.HeatmapIndicatorWarmupRequest.md)
- [Struct HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)
- [Class HeatmapMarketProfileSnapshot](OFT.Rendering.Heatmap.HeatmapMarketProfileSnapshot.md)
- [Enum HeatmapMergeMode](OFT.Rendering.Heatmap.HeatmapMergeMode.md)
- [Enum HeatmapProfilePeriod](OFT.Rendering.Heatmap.HeatmapProfilePeriod.md)
- [Struct HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)
- [Class HeatmapRegionContainer](OFT.Rendering.Heatmap.HeatmapRegionContainer.md)
- [Struct HeatmapTickBatch](OFT.Rendering.Heatmap.HeatmapTickBatch.md)
- [Enum HeatmapTradeDirection](OFT.Rendering.Heatmap.HeatmapTradeDirection.md)
- [Struct HeatmapTradeTick](OFT.Rendering.Heatmap.HeatmapTradeTick.md)
- [Enum HeatmapTypes](OFT.Rendering.Heatmap.HeatmapTypes.md)
- [Interface IHeatmapIndicatorDataSources](OFT.Rendering.Heatmap.IHeatmapIndicatorDataSources.md)
- [Interface IHeatmapIndicatorProfileRangeSource](OFT.Rendering.Heatmap.IHeatmapIndicatorProfileRangeSource.md)
- [Interface IHeatmapIndicatorTradeRangeSource](OFT.Rendering.Heatmap.IHeatmapIndicatorTradeRangeSource.md)
- [Interface IHeatmapIndicatorWarmupHost](OFT.Rendering.Heatmap.IHeatmapIndicatorWarmupHost.md)
- [Namespace OFT.Rendering.Heatmap.Mbo](OFT.Rendering.Heatmap.Mbo.md)

## OFT.Rendering.Heatmap.HeatmapTickBatch

- [Struct HeatmapTickBatch.Enumerator](OFT.Rendering.Heatmap.HeatmapTickBatch.Enumerator.md)

## OFT.Rendering.Heatmap.Mbo

- [Struct HeatmapMboStatus](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatus.md)
- [Enum HeatmapMboStatusKind](OFT.Rendering.Heatmap.Mbo.HeatmapMboStatusKind.md)

## OFT.Rendering.Helpers

- [Class HistogramRender](OFT.Rendering.Helpers.HistogramRender.md)
- [Class MultiColorsHistogramRender](OFT.Rendering.Helpers.MultiColorsHistogramRender.md)

## OFT.Rendering.Settings

- [Class BrushSettings](OFT.Rendering.Settings.BrushSettings.md)
- [Class FontSetting](OFT.Rendering.Settings.FontSetting.md)
- [Enum LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)
- [Class PenSettings](OFT.Rendering.Settings.PenSettings.md)
- [Class RenderSettingsBase<TRender>](OFT.Rendering.Settings.RenderSettingsBase-1.md)

## OFT.Rendering.Tools

- [Class RenderAdjustableArrowCap](OFT.Rendering.Tools.RenderAdjustableArrowCap.md)
- [Class RenderBrush](OFT.Rendering.Tools.RenderBrush.md)
- [Class RenderFont](OFT.Rendering.Tools.RenderFont.md)
- [Class RenderPen](OFT.Rendering.Tools.RenderPen.md)
- [Class RenderPens](OFT.Rendering.Tools.RenderPens.md)
- [Class RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)

## Utils

- [Namespace Utils.Common](Utils.Common.md)

## Utils.Common

- [Namespace Utils.Common.Collections](Utils.Common.Collections.md)
- [Interface IIdGenerator](Utils.Common.IIdGenerator.md)
- [Namespace Utils.Common.Logging](Utils.Common.Logging.md)
- [Namespace Utils.Common.Network](Utils.Common.Network.md)
- [Struct PerfCounter](Utils.Common.PerfCounter.md)
- [Class PerformanceDiagnoser](Utils.Common.PerformanceDiagnoser.md)
- [Class UniversalFont](Utils.Common.UniversalFont.md)
- [Class UniversalFontFamily](Utils.Common.UniversalFontFamily.md)
- [Class UniversalPen](Utils.Common.UniversalPen.md)

## Utils.Common.Collections

- [Interface IMutableEnumerable<T>](Utils.Common.Collections.IMutableEnumerable-1.md)
- [Namespace Utils.Common.Collections.Synchronized](Utils.Common.Collections.Synchronized.md)

## Utils.Common.Collections.Synchronized

- [Interface ICachedCollection<T>](Utils.Common.Collections.Synchronized.ICachedCollection-1.md)
- [Class SyncDictionary<TKey, TValue>](Utils.Common.Collections.Synchronized.SyncDictionary-2.md)
- [Class SyncList<T>](Utils.Common.Collections.Synchronized.SyncList-1.md)

## Utils.Common.Logging

- [Interface ILoggerSource](Utils.Common.Logging.ILoggerSource.md)
- [Class LoggerHelper](Utils.Common.Logging.LoggerHelper.md)
- [Enum LoggingLevel](Utils.Common.Logging.LoggingLevel.md)

## Utils.Common.Network

- [Namespace Utils.Common.Network.Client](Utils.Common.Network.Client.md)
- [Interface ITimeSyncManager](Utils.Common.Network.ITimeSyncManager.md)
- [Class MovingAverage](Utils.Common.Network.MovingAverage.md)
- [Class ReconnectionTimer](Utils.Common.Network.ReconnectionTimer.md)

## Utils.Common.Network.Client

- [Enum ConnectionStates](Utils.Common.Network.Client.ConnectionStates.md)
