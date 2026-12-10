<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Statistics.html, scaricata il 2026-11-12 -->

# Namespace ATAS.DataFeedsCore.Statistics

### Classes

**[StatisticsParameter](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md)**

 Base class of the trading metrics: keeps [Value](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_Value) and raises [PropertyChanged](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_PropertyChanged) when it changes.
Derived classes calculate the value in [OnProcess(HistoryMyTrade)](ATAS.DataFeedsCore.Statistics.StatisticsParameter.md#ATAS_DataFeedsCore_Statistics_StatisticsParameter_OnProcess_ATAS_DataFeedsCore_HistoryMyTrade_); the round trips are expected in close time order.

### Structs

**[EquityValue](ATAS.DataFeedsCore.Statistics.EquityValue.md)**

 A point of the cumulative closed-trade PnL curve ([Equity](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md#ATAS_DataFeedsCore_Statistics_ITradingStatistics_Equity)).
One point is added for every completed round trip in the order the trades are processed.

### Interfaces

**[IStatisticsParameter](ATAS.DataFeedsCore.Statistics.IStatisticsParameter.md)**

 A trading metric calculated incrementally from round trips.

Added in ATAS 8.0.15.

**[IStatisticsParameterGroup](ATAS.DataFeedsCore.Statistics.IStatisticsParameterGroup.md)**

 One metric calculated over all round trips, over the long ones and over the short ones.

**[ITradingStatistics](ATAS.DataFeedsCore.Statistics.ITradingStatistics.md)**

 Trading data of a statistics source: orders, own trades, matched round trips, daily notes,
the equity curve and the calculated statistics parameters.

**[ITradingStatisticsProvider](ATAS.DataFeedsCore.Statistics.ITradingStatisticsProvider.md)**

 Source of the trading statistics shown by the Statistics module: the round trips, trades, orders and metrics
of the user's accounts, filtered by period, accounts, securities and playbooks.
