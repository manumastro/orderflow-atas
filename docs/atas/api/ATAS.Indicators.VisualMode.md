<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.VisualMode.html, scaricata il 2026-11-12 -->

# Enum VisualMode

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents the visual modes available for displaying data series on a chart.

```
public enum VisualMode
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeLine", Description = "VisualModeLineDescription")]
Line = 0`**

 Data series is displayed as a line connecting data points.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeHistogram", Description = "VisualModeHistogramDescription")]
Histogram = 1`**

 Data series is displayed as a vertical column on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeHash", Description = "VisualModeHashDescription")]
Hash = 2`**

 Data series is displayed as a horizontal line on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeBlock", Description = "VisualModeBlockDescription")]
Block = 3`**

 Data series is displayed as a square block on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeCross", Description = "VisualModeCrossDescription")]
Cross = 4`**

 Data series is displayed as a cross on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeSquare", Description = "VisualModeSquareDescription")]
Square = 5`**

 The data series is displayed as a 90 degree polyline connecting the data points.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeDots", Description = "VisualModeDotsDescription")]
Dots = 6`**

 Data series is displayed as a circle on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeUpArrow", Description = "VisualModeUpArrowDescription")]
UpArrow = 7`**

 Data series is displayed as a up arrow on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeDownArrow", Description = "VisualModeDownArrowDescription")]
DownArrow = 8`**

 Data series is displayed as a down arrow on each bar.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeOnlyValueOnAxis", Description = "VisualModeOnlyValueOnAxisDescription")]
OnlyValueOnAxis = 9`**

 Data series is displayed as values only on the axis without connecting lines or shapes.

**`[Display(ResourceType = typeof(Strings), Name = "VisualModeHide", Description = "VisualModeHideDescription")]
Hide = 10`**

 Data series is hidden and not displayed on the chart.
