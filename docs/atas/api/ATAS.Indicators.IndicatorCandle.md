<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IndicatorCandle.html, scaricata il 2026-11-12 -->

# Class IndicatorCandle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an Indicator Candle.

```
public class IndicatorCandle : ISupportedPriceInfo
```

**Inheritance**

 object

 IndicatorCandle

**Implements**

 [ISupportedPriceInfo](ATAS.Indicators.ISupportedPriceInfo.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### IndicatorCandle(ISupportedPriceInfo, IIntCandle, decimal)

 Constructor for the IndicatorCandle class.

```
public IndicatorCandle(ISupportedPriceInfo dataprovider, IIntCandle parentCandle, decimal tickSize)
```

#### Parameters

**`dataprovider` [ISupportedPriceInfo](ATAS.Indicators.ISupportedPriceInfo.md)**

 An object that provides price information.

**`parentCandle` [IIntCandle](ATAS.Indicators.IIntCandle.md)**

 An object that provides information about candle data.

**`tickSize` decimal**

 Minimum minimum price step.

## Properties

### Ask

 The number of traded lots at the best offer price in the candle.

```
public decimal Ask { get; }
```

#### Property Value

**decimal**

### Betweens

 The number of traded lots at the price between bids and asks in the candle.

```
public decimal Betweens { get; }
```

#### Property Value

**decimal**

### Bid

 The number of traded lots at the best bid price in the candle.

```
public decimal Bid { get; }
```

#### Property Value

**decimal**

### Close

 The closing price of the candle.

```
public decimal Close { get; }
```

#### Property Value

**decimal**

### Delta

 The difference between the number of buys and the number of sales in the candle.

```
public decimal Delta { get; }
```

#### Property Value

**decimal**

### High

 The highest price in the candle

```
public decimal High { get; }
```

#### Property Value

**decimal**

### LastTime

 The time when the last trade in the candle occurred.

```
public DateTime LastTime { get; }
```

#### Property Value

**DateTime**

### Low

 The lowest price in the candle

```
public decimal Low { get; }
```

#### Property Value

**decimal**

### MaxAskPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum ask price.

```
public PriceVolumeInfo MaxAskPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxBidPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum bid price.

```
public PriceVolumeInfo MaxBidPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxDelta

 The maximum value of the delta that was during the period of the candle.

```
public decimal MaxDelta { get; }
```

#### Property Value

**decimal**

### MaxNegativeDeltaPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum negative delta.

```
public PriceVolumeInfo MaxNegativeDeltaPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxOI

 The maximum value of open positions that was during the period of the candle.

```
public decimal MaxOI { get; }
```

#### Property Value

**decimal**

### MaxPositiveDeltaPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum positive delta.

```
public PriceVolumeInfo MaxPositiveDeltaPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxTickPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum tick count.

```
public PriceVolumeInfo MaxTickPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxTimePriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum time.

```
[Obsolete]
public PriceVolumeInfo MaxTimePriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxVolumePriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum volume.

```
public PriceVolumeInfo MaxVolumePriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MinDelta

 The minimum value of the delta that was during the period of the candle.

```
public decimal MinDelta { get; }
```

#### Property Value

**decimal**

### MinOI

 The minimum value of open positions that was during the period of the candle.

```
public decimal MinOI { get; }
```

#### Property Value

**decimal**

### OI

 The number of open positions in the candle.

```
public decimal OI { get; }
```

#### Property Value

**decimal**

### Open

 The opening price of the candle.

```
public decimal Open { get; }
```

#### Property Value

**decimal**

### Ticks

 The number of price changes in the candle.

```
public decimal Ticks { get; }
```

#### Property Value

**decimal**

### Time

 Candle opening time.

```
public DateTime Time { get; }
```

#### Property Value

**DateTime**

### VWAP

 Volume-weighted average price of the candle.

Added in ATAS 8.0.15.

```
public decimal VWAP { get; }
```

#### Property Value

**decimal**

### ValueArea

 Gets the [ValueArea](ATAS.Indicators.ISupportedPriceInfo.md#ATAS_Indicators_ISupportedPriceInfo_ValueArea) object which represents value are of candle

```
public ValueArea ValueArea { get; }
```

#### Property Value

**[ValueArea](ATAS.Indicators.ValueArea.md)**

### Volume

 The total number of traded lots in the candle.

```
public decimal Volume { get; }
```

#### Property Value

**decimal**

## Methods

### GetAllPriceLevels()

 Gets all available price levels with associated volume information.

```
public IEnumerable GetAllPriceLevels()
```

#### Returns

**IEnumerable**

 An enumerable collection of [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) objects representing all price levels.

### GetAllPriceLevels(PriceVolumeInfo)

 Gets all available price levels with associated volume information and caches the data of the last element in the specified cacheItem.

```
public IEnumerable GetAllPriceLevels(PriceVolumeInfo cacheItem)
```

#### Parameters

**`cacheItem` [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 A [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object to caching.

#### Returns

**IEnumerable**

 An enumerable collection of [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) objects representing all price levels.

### GetPriceVolumeInfo(decimal)

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object associated with the specified price.

```
public PriceVolumeInfo GetPriceVolumeInfo(decimal price)
```

#### Parameters

**`price` decimal**

 The price for which the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object is to be retrieved.

#### Returns

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 The [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object representing the specified price.

### GetPriceVolumeInfo(decimal, PriceVolumeInfo)

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object associated with the specified price.

```
public PriceVolumeInfo GetPriceVolumeInfo(decimal price, PriceVolumeInfo cacheItem)
```

#### Parameters

**`price` decimal**

 The price for which the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object is to be retrieved.

**`cacheItem` [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 A [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object to caching.

#### Returns

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 The [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object representing the specified price.
