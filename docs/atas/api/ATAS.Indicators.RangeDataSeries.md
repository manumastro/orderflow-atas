<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.RangeDataSeries.html, scaricata il 2026-11-12 -->

# Class RangeDataSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a data series of range values, each element is a [RangeValue](ATAS.Indicators.RangeValue.md).

```
[DataContract]
[DataSeriesEditor(DataSeriesTypes.Band)]
public sealed class RangeDataSeries : BaseDataSeries, IDataSeries, INotifyPanelPropertyChanged
```

**Inheritance**

 object

 [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md)<[RangeValue](ATAS.Indicators.RangeValue.md)>

 RangeDataSeries

**Implements**

 [IDataSeries](ATAS.Indicators.IDataSeries.md)

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

**Extension Methods**

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### RangeDataSeries(string)

 Initializes a new instance of the [RangeDataSeries](ATAS.Indicators.RangeDataSeries.md) class
with the specified unique and constant data series ID for data serialization.

```
public RangeDataSeries(string id)
```

#### Parameters

**`id` string**

 The unique and constant data series ID for data serialization.

### RangeDataSeries(string, string)

 Initializes a new instance of the [RangeDataSeries](ATAS.Indicators.RangeDataSeries.md) class
with the specified unique and constant data series ID for data serialization and unique name.

```
public RangeDataSeries(string id, string name)
```

#### Parameters

**`id` string**

 The unique and constant data series ID for data serialization.

**`name` string**

 The unique data series name.

## Properties

### Count

 Gets the number of elements in the data series.

```
[IgnoreDataMember]
public override int Count { get; }
```

#### Property Value

**int**

### IsVisible

 Gets a value indicating whether the data series is drawn on the chart; returns [Visible](ATAS.Indicators.RangeDataSeries.md#ATAS_Indicators_RangeDataSeries_Visible).

```
[Browsable(false)]
public override bool IsVisible { get; }
```

#### Property Value

**bool**

### this[int]

 Gets or sets the element at the specified index.

```
public override RangeValue this[int index] { get; set; }
```

#### Parameters

**`index` int**

 must be a non-negative integer.

#### Property Value

**[RangeValue](ATAS.Indicators.RangeValue.md)**

 An element of type T at the specified index.

### RangeColor

 Gets or sets the color of the range data series.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Common", Order = 30)]
public Color RangeColor { get; set; }
```

#### Property Value

**Color**

### RenderColor

 Gets or sets the fill color used to draw the range; it is updated from [RangeColor](ATAS.Indicators.RangeDataSeries.md#ATAS_Indicators_RangeDataSeries_RangeColor) when that property is set.

```
[Browsable(false)]
public Color RenderColor { get; set; }
```

#### Property Value

**Color**

### ScaleIt

 Gets or sets whether to scale the data series on the chart.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "ScaleIt", GroupName = "Common", Order = 20)]
public bool ScaleIt { get; set; }
```

#### Property Value

**bool**

### Visible

 Gets or sets the visibility of the range data series.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Visible", GroupName = "Common", Order = 10)]
public bool Visible { get; set; }
```

#### Property Value

**bool**

## Methods

### Clear()

 Clears all elements from the data series.

```
public override void Clear()
```
