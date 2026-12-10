<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FootprintContentModes.html, scaricata il 2026-11-12 -->

# Enum FootprintContentModes

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Footprint (cluster) content modes: which values are printed as text in each price level of a footprint candle.
Used by [FootprintContentMode](ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintContentMode).

```
public enum FootprintContentModes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[Display(ResourceType = typeof(Strings), Name = "Volume")]
Volume = 0`**

 The level's volume.

**`[Display(ResourceType = typeof(Strings), Name = "Trades")]
Trades = 10`**

 The level's number of trades.

**`[Display(ResourceType = typeof(Strings), Name = "VolumeAndTrades")]
VolumeTrades = 30`**

 The level's volume and number of trades, as two values side by side.

**`[Display(ResourceType = typeof(Strings), Name = "VolumeAndDelta")]
VolumeDelta = 40`**

 The level's volume and delta, as two values side by side.

**`[Display(ResourceType = typeof(Strings), Name = "Delta")]
Delta = 50`**

 The level's delta (ask volume minus bid volume).

**`[Display(ResourceType = typeof(Strings), Name = "DeltaCentered")]
DeltaCentered = 51`**

 The level's delta, drawn left of the level center in the bid color when negative and right of it
in the ask color when positive; a zero delta is not shown.

**`[Display(ResourceType = typeof(Strings), Name = "BidxAsk")]
BidXAsk = 60`**

 The level's bid and ask volumes on either side of an "x" separator in the level center.
In [BidAskLadder](ATAS.Indicators.FootprintVisualModes.md#ATAS_Indicators_FootprintVisualModes_BidAskLadder) it is drawn as [BidAsk](ATAS.Indicators.FootprintContentModes.md#ATAS_Indicators_FootprintContentModes_BidAsk) with the values aligned toward the center.

**`[Display(ResourceType = typeof(Strings), Name = "BidAskCentered")]
BidAskCentered = 70`**

 The level's bid and ask volumes on either side of the level center, without a separator.
In [BidAskLadder](ATAS.Indicators.FootprintVisualModes.md#ATAS_Indicators_FootprintVisualModes_BidAskLadder) it is drawn as [BidAsk](ATAS.Indicators.FootprintContentModes.md#ATAS_Indicators_FootprintContentModes_BidAsk) with each value centered in its cell.

**`[Display(ResourceType = typeof(Strings), Name = "BidAsk")]
BidAsk = 80`**

 The level's bid and ask volumes in two separate cells (bid on the left, ask on the right).

**`[Display(ResourceType = typeof(Strings), Name = "None")]
None = 100`**

 No text in the levels.
