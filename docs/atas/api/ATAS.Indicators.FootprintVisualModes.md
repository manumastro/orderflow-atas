<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FootprintVisualModes.html, scaricata il 2026-11-12 -->

# Enum FootprintVisualModes

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Footprint (cluster) visual modes: the shape drawn for each price level of a footprint candle.
Used by [FootprintVisualMode](ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintVisualMode). Histogram lengths scale against the maximum chosen by the
chart's footprint proportion setting (per candle, across the loaded data, or a custom value).

```
public enum FootprintVisualModes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[Display(ResourceType = typeof(Strings), Name = "FullRow")]
FullRow = 0`**

 Each level is a full-width row of the candle, filled according to the color scheme.

**`[Display(ResourceType = typeof(Strings), Name = "BidAskHistogram")]
BidAskHistogram = 1`**

 Two histograms from the candle center: bid volume to the left, ask volume to the right.

**`[Display(ResourceType = typeof(Strings), Name = "VolumeHistogram")]
VolumeHistogram = 2`**

 A histogram from the left edge of the candle with bar length proportional to the level's volume.

**`[Display(ResourceType = typeof(Strings), Name = "TradesHistogram")]
TradesHistogram = 3`**

 A histogram from the left edge of the candle with bar length proportional to the level's number of trades.

**`[Display(ResourceType = typeof(Strings), Name = "DeltaHistogram")]
DeltaHistogram = 4`**

 A histogram from the left edge of the candle with bar length proportional to the level's absolute delta.

**`[Display(ResourceType = typeof(Strings), Name = "BidAskLadder")]
BidAskLadder = 5`**

 Each level is split into a bid cell (left) and an ask cell (right); with the
[FootprintColorSchemes](ATAS.Indicators.FootprintColorSchemes.md) values, the color fill is drawn on the side with the larger volume (both sides when equal).

**`[Display(ResourceType = typeof(Strings), Name = "PositiveNegativeDeltaProfile")]
PositiveNegativeDeltaProfile = 6`**

 A delta profile from the candle center: negative delta to the left, positive delta to the right.
