<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.DrawingLayouts.html, scaricata il 2026-11-12 -->

# Enum DrawingLayouts

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Enumerates the different drawing layouts available for chart drawings.

```
[Flags]
public enum DrawingLayouts
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 1`**

 No specific layout is applied.

**`Historical = 2`**

 Redrawing will be called on each new candle, when compressing, moving the chart.

**`LatestBar = 4`**

 Redraw is called when the most recent bar changes. As a rule, this happens on every new tick.

**`Final = 8`**

 The final layout that is drawn every time the chart is drawn. For example, when moving the mouse.
