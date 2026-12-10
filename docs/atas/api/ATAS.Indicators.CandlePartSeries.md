<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.CandlePartSeries.html, scaricata il 2026-11-12 -->

# Class CandlePartSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a data series of decimal values derived from specific parts of an IndicatorCandle created by an ICandleCreator.

```
public sealed class CandlePartSeries : BaseDataSeries, IDataSeries, INotifyPanelPropertyChanged
```

**Inheritance**

 object

 [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md)<decimal>

 CandlePartSeries

**Implements**

 [IDataSeries](ATAS.Indicators.IDataSeries.md)

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### CandlePartSeries(ICandleCreator, DataSeriesType)

 Initializes a new instance of the [CandlePartSeries](ATAS.Indicators.CandlePartSeries.md) class.

```
public CandlePartSeries(ICandleCreator candleCreator, DataSeriesType type)
```

#### Parameters

**`candleCreator` [ICandleCreator](ATAS.Indicators.ICandleCreator.md)**

 The ICandleCreator used to create IndicatorCandles.

**`type` [DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 The type of data series based on the specific part of the [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md).

## Properties

### Count

 Gets the number of elements in the data series.

```
[IgnoreDataMember]
[Browsable(false)]
public override int Count { get; }
```

#### Property Value

**int**

### this[int]

 Gets or sets the element at the specified index.

```
public override decimal this[int index] { get; set; }
```

#### Parameters

**`index` int**

 must be a non-negative integer.

#### Property Value

**decimal**

 An element of type T at the specified index.

## Methods

### GetCandle(int)

 Gets the [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) at the specified bar index.

```
public IndicatorCandle GetCandle(int bar)
```

#### Parameters

**`bar` int**

 The index of the bar to get the [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) for.

#### Returns

**[IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

 The [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md) at the specified bar index.
