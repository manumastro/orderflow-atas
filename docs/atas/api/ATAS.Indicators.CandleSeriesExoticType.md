<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleSeriesExoticType.html, scaricata il 2026-11-12 -->

# Enum CandleSeriesExoticType

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Parameter-heavy aggregation types served by [ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md) through
[ExoticTimeFrame](ATAS.Indicators.CandleSeriesRequest.md#ATAS_Indicators_CandleSeriesRequest_ExoticTimeFrame).

Added in ATAS 8.0.15.

```
public enum CandleSeriesExoticType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`RangeX = 0`**

 RangeX candles, the chart's RangeX timeframe; [Value](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Value) is the range in ticks.

**`RangeXV = 1`**

 RangeXV candles, the chart's RangeXV timeframe; [Value](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Value) is the range in ticks.

**`RangeZ = 2`**

 RangeZ candles, the chart's RangeZ timeframe: a candle closes once price moves more than
[Value](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Value) ticks away from its open.

**`RangeUS = 3`**

 RangeUS candles, the chart's RangeUS timeframe, with an open offset ([Value](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Value)),
[TickTrend](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_TickTrend) and [TickReversal](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_TickReversal).

**`ReversalX = 4`**

 Reversal candles, the chart's ReversalX timeframe, with a reversal value ([Value](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Value))
and a probe ([Probe](ATAS.Indicators.ExoticCandleSeriesTimeFrame.md#ATAS_Indicators_ExoticCandleSeriesTimeFrame_Probe)).
