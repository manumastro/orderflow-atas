<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IndicatorSeries.html, scaricata il 2026-11-12 -->

# Class IndicatorSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a custom data series for an indicator, derived from BaseDataSeries<decimal>.

```
public class IndicatorSeries : BaseDataSeries, IDataSeries, INotifyPanelPropertyChanged
```

**Inheritance**

 object

 [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md)<decimal>

 IndicatorSeries

**Implements**

 [IDataSeries](ATAS.Indicators.IDataSeries.md)

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

**Extension Methods**

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Decimal__System_Int32_System_Int32_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### IndicatorSeries(Indicator, int)

 Constructor to create an [IndicatorSeries](ATAS.Indicators.IndicatorSeries.md) object for the specified indicator and series ID.

```
public IndicatorSeries(Indicator indicator, int seriesId)
```

#### Parameters

**`indicator` [Indicator](ATAS.Indicators.Indicator.md)**

 The associated indicator.

**`seriesId` int**

 The ID of the series within the indicator.

#### Exceptions

**ArgumentNullException**

 Thrown if the 'indicator' parameter is null. An [IndicatorSeries](ATAS.Indicators.IndicatorSeries.md) must be associated with a valid indicator.

**IndexOutOfRangeException**

 Thrown if the specified 'seriesId' is not a valid index in the parent indicator's DataSeries collection.

## Properties

### Count

 Gets the count of data points in the series.

```
[IgnoreDataMember]
[Browsable(false)]
public override int Count { get; }
```

#### Property Value

**int**

### Indicator

 Gets the associated indicator.

```
[IgnoreDataMember]
public Indicator Indicator { get; }
```

#### Property Value

**[Indicator](ATAS.Indicators.Indicator.md)**

### this[int]

 Gets the data value at the specified index in the [IndicatorSeries](ATAS.Indicators.IndicatorSeries.md).

```
public override decimal this[int index] { get; set; }
```

#### Parameters

**`index` int**

 The index of the data value to retrieve.

#### Property Value

**decimal**

 The data value at the specified index.

#### Remarks

 [IndicatorSeries](ATAS.Indicators.IndicatorSeries.md) does not support modifying data values. It is read-only.

#### Exceptions

**IndexOutOfRangeException**

 Thrown if the specified index is outside the valid range of the data series.

### SeriesId

 Gets the ID of the series within the indicator.

```
[IgnoreDataMember]
public int SeriesId { get; }
```

#### Property Value

**int**
