<!-- Fonte: https://docs.atas.net/md/en/chart-indicators/chart-managing.md, scaricata il 2026-11-12 -->

# Managing the chart

Besides the chart settings menu, the chart can be controlled from an indicator: a setting of the indicator changes the
spacing of the bars, the chart type or the footprint mode, or scrolls the chart. These methods and properties change
the chart the user works with, not only the indicator.

The chart is reached through [ChartInfo](../../api/ATAS.Indicators.Indicator.md#ATAS_Indicators_Indicator_ChartInfo):

* [ChartVisualMode](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_ChartVisualMode): the chart type, readable and writable.
* [FootprintContentMode](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintContentMode): the text content of the footprint cells.
* [FootprintVisualMode](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintVisualMode): the footprint visualization (histograms,
  bid and ask cells and so on).
* [FootprintColorScheme](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_FootprintColorScheme): the color scheme of the footprint.
* [PriceChartContainer](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_PriceChartContainer):
  * [SetCustomBarsSpacing(decimal? value)](../../api/ATAS.Indicators.IChartContainer.md#ATAS_Indicators_IChartContainer_SetCustomBarsSpacing_) sets the
    distance between the bars; `null` returns the automatic spacing.
  * [SetCustomBarsWidth(decimal value, bool freezeValue)](../../api/ATAS.Indicators.IChartContainer.md#ATAS_Indicators_IChartContainer_SetCustomBarsWidth_)
    sets the bar width. With `freezeValue = true` the width is fixed and the user cannot change it from the chart; with
    `false` the width is set once and the user can change it as usual, and a width fixed earlier is released. The bar
    width has no automatic mode, so to release a fixed width, pass the current width
    (`PriceChartContainer.BarsWidth`) with `false`.
* [CoordinatesManager](../../api/ATAS.Indicators.IChart.md#ATAS_Indicators_IChart_CoordinatesManager):
  * [MoveChartUpAndDown(int offset)](../../api/ATAS.Indicators.IChartCoordinatesManager.md#ATAS_Indicators_IChartCoordinatesManager_MoveChartUpAndDown_) shifts the
    chart vertically by the given number of pixels, as if the user dragged it: a positive offset moves the chart down,
    a negative one up.
  * [EnableAutoScale()](../../api/ATAS.Indicators.IChartCoordinatesManager.md#ATAS_Indicators_IChartCoordinatesManager_EnableAutoScale_) enables the automatic
    scaling.
  * [ScrollPrice(int ticksCount)](../../api/ATAS.Indicators.IChartCoordinatesManager.md#ATAS_Indicators_IChartCoordinatesManager_ScrollPrice_) scrolls the chart
    along the price axis by the given number of price levels and disables the automatic scaling. A positive value
    shifts the visible price range up, so the chart moves down; a negative value moves the chart up.
  * `ChangeRowsHeight` is obsolete and has no effect.

## Example

Every setting of the indicator below applies its value to the chart at once. `OnDispose` returns the automatic bar
spacing and releases the bar width when the indicator is removed.

```csharp
using System.ComponentModel.DataAnnotations;

using ATAS.Indicators;

namespace ATAS.Docs.Samples.ChartIndicators;

public class ChartManagingIndicator : Indicator
{
    private decimal _barsSpacing = 1;
    private decimal _barsWidth = 1;
    private ChartVisualModes _modes;
    private FootprintVisualModes _visualMode;
    private FootprintContentModes _contentMode;
    private FootprintColorSchemes _colorScheme;
    private int _moveChartUpAndDown;
    private int _scrollPrice;

    [Range(1, 1000)]
    public decimal BarsSpacing
    {
        get => _barsSpacing;
        set
        {
            _barsSpacing = value;
            ChartInfo?.PriceChartContainer?.SetCustomBarsSpacing(_barsSpacing);
            RedrawChart();
        }
    }

    [Range(1, 1000)]
    public decimal BarsWidth
    {
        get => _barsWidth;
        set
        {
            _barsWidth = value;
            ChartInfo?.PriceChartContainer?.SetCustomBarsWidth(_barsWidth, false);
            RedrawChart();
        }
    }

    public ChartVisualModes ChartMode
    {
        get => _modes;
        set
        {
            _modes = value;

            if (ChartInfo != null)
                ChartInfo.ChartVisualMode = value;

            RedrawChart();
        }
    }

    public FootprintContentModes FootprintContentMode
    {
        get => _contentMode;
        set
        {
            _contentMode = value;

            if (ChartInfo != null)
                ChartInfo.FootprintContentMode = value;
        }
    }

    public FootprintVisualModes FootprintVisualMode
    {
        get => _visualMode;
        set
        {
            _visualMode = value;

            if (ChartInfo != null)
                ChartInfo.FootprintVisualMode = value;
        }
    }

    public FootprintColorSchemes FootprintColorScheme
    {
        get => _colorScheme;
        set
        {
            _colorScheme = value;

            if (ChartInfo != null)
                ChartInfo.FootprintColorScheme = value;
        }
    }

    public int MoveChartUpAndDown
    {
        get => _moveChartUpAndDown;
        set
        {
            // A positive offset moves the chart down, so the sign is inverted:
            // increasing this property moves the chart up.
            var diff = _moveChartUpAndDown - value;
            ChartInfo?.CoordinatesManager?.MoveChartUpAndDown(diff);
            _moveChartUpAndDown = value;
        }
    }

    public int ScrollPrice
    {
        get => _scrollPrice;
        set
        {
            // A positive ticks count moves the chart down, so the sign is inverted:
            // increasing this property moves the chart up.
            var diff = _scrollPrice - value;
            ChartInfo?.CoordinatesManager?.ScrollPrice(diff);
            _scrollPrice = value;
        }
    }

    protected override void OnCalculate(int bar, decimal value)
    {
    }

    protected override void OnDispose()
    {
        // Return the automatic bar spacing
        ChartInfo?.PriceChartContainer?.SetCustomBarsSpacing(null);

        // Bar width has no automatic mode: keep the current width and let the user change it again
        ChartInfo?.PriceChartContainer?.SetCustomBarsWidth(ChartInfo.PriceChartContainer.BarsWidth, false);
    }
}
```
![The chart managed from the indicator settings](../../images/sample-chart-managing.gif)
