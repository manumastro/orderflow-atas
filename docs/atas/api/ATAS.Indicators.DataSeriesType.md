<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.DataSeriesType.html, scaricata il 2026-11-12 -->

# Enum DataSeriesType

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Enum representing different types of data series available.

```
public enum DataSeriesType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Bars = 0`**

 Represents a data series based on bars.

**`Open = 1`**

 Represents a data series containing open prices.

**`High = 2`**

 Represents a data series containing high prices.

**`Low = 3`**

 Represents a data series containing low prices.

**`Close = 4`**

 Represents a data series containing closing prices.

**`Volume = 5`**

 Represents a data series containing volume data.

**`HL2 = 6`**

 Represents a data series containing the average of high and low prices.

**`HLC3 = 7`**

 Represents a data series containing the average of high, low, and closing prices.

**`OHLC4 = 8`**

 Represents a data series containing the open, high, low, and closing prices.

**`HLCC4 = 9`**

 Represents a data series containing the average of high, low and double closing prices.

**`Indicator = 10`**

 Represents a data series sourced from an indicator.

**`Line = 11`**

 Represents a line-based data series.

**`Band = 12`**

 Represents a band-based data series.

**`Value = 13`**

 Represents a value-based data series.

**`Candle = 14`**

 Represents a data series containing candle information.

**`PriceSelection = 15`**

 Represents a data series used for selecting prices.

**`PaintBars = 16`**

 Represents a data series used for painting bars.

**`CustomValue = 17`**

 Represents a custom value-based data series.

**`Object = 18`**

 Represents a data series containing objects.
