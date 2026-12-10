<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandleSeriesPeriodType.html, scaricata il 2026-11-12 -->

# Enum CandleSeriesPeriodType

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Candle aggregation period types supported by [ICandlesDataProvider](ATAS.Indicators.ICandlesDataProvider.md).

Added in ATAS 8.0.15.

```
public enum CandleSeriesPeriodType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Minutes = 0`**

 Time-based candles of [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value) minutes.

**`Seconds = 1`**

 Time-based candles of [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value) seconds.

**`Ticks = 2`**

 Candles of [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value) trades (ticks) each.

**`Volume = 3`**

 Candles that close once their traded volume reaches [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value).

**`Delta = 4`**

 Candles that close once the absolute delta (ask volume minus bid volume) reaches [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value).

**`Range = 5`**

 Range candles: a candle closes when its high-low range would exceed [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value) ticks.

**`Renko = 6`**

 Renko candles; [Value](ATAS.Indicators.CandleSeriesTimeFrame.md#ATAS_Indicators_CandleSeriesTimeFrame_Value) is the Renko period in ticks, as in the chart's Renko timeframe.

**`Daily = 7`**

 Daily candles.

**`Weekly = 8`**

 Weekly candles.
