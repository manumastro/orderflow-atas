<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ISupportedPriceInfo.html, scaricata il 2026-11-12 -->

# Interface ISupportedPriceInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an interface for supporting price information.

```
public interface ISupportedPriceInfo
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### MaxAskPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum ask price.

```
PriceVolumeInfo MaxAskPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxBidPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum bid price.

```
PriceVolumeInfo MaxBidPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxNegativeDeltaPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum negative delta.

```
PriceVolumeInfo MaxNegativeDeltaPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxPositiveDeltaPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum positive delta.

```
PriceVolumeInfo MaxPositiveDeltaPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxTickPriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum tick count.

```
PriceVolumeInfo MaxTickPriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxTimePriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum time.

```
PriceVolumeInfo MaxTimePriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### MaxVolumePriceInfo

 Gets the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object with the maximum volume.

```
PriceVolumeInfo MaxVolumePriceInfo { get; }
```

#### Property Value

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

### ValueArea

 Gets the [ValueArea](ATAS.Indicators.ISupportedPriceInfo.md#ATAS_Indicators_ISupportedPriceInfo_ValueArea) object which represents value are of candle

```
ValueArea ValueArea { get; }
```

#### Property Value

**[ValueArea](ATAS.Indicators.ValueArea.md)**

## Methods

### GetAllPriceLevels()

 Gets all available price levels with associated volume information.

```
IEnumerable GetAllPriceLevels()
```

#### Returns

**IEnumerable**

 An enumerable collection of [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) objects representing all price levels.

### GetAllPriceLevels(PriceVolumeInfo)

 Gets all available price levels with associated volume information and caches the data of the last element in the specified cacheItem.

```
IEnumerable GetAllPriceLevels(PriceVolumeInfo cacheItem)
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
PriceVolumeInfo GetPriceVolumeInfo(decimal price)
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
PriceVolumeInfo GetPriceVolumeInfo(decimal price, PriceVolumeInfo cacheItem)
```

#### Parameters

**`price` decimal**

 The price for which the [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object is to be retrieved.

**`cacheItem` [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 A [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object to caching.

#### Returns

**[PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md)**

 The [PriceVolumeInfo](ATAS.Indicators.PriceVolumeInfo.md) object representing the specified price.
