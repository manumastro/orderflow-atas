<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.LineSeries.html, scaricata il 2026-11-12 -->

# Class LineSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a horizontal line with a single value.

```
[DataContract]
[DataSeriesEditor(DataSeriesTypes.Line)]
[TypeConverter(typeof(ExpandableObjectConverter))]
public sealed class LineSeries : BaseDataSeries, IDataSeries, INotifyPanelPropertyChanged
```

**Inheritance**

 object

 [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md)<decimal>

 LineSeries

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

### LineSeries(string)

 Initializes a new instance of the [LineSeries](ATAS.Indicators.LineSeries.md) class
with the specified unique and constant data series ID for data serialization.

```
public LineSeries(string id)
```

#### Parameters

**`id` string**

 The unique and constant data series ID for data serialization.

### LineSeries(string, string)

 Initializes a new instance of the [LineSeries](ATAS.Indicators.LineSeries.md) class
with the specified unique and constant data series ID for data serialization and unique name.

```
public LineSeries(string id, string name)
```

#### Parameters

**`id` string**

 The unique and constant data series ID for data serialization.

**`name` string**

 The unique data series name.

## Properties

### Color

 Color of the line.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "Common", Description = "LineColorDescription", Order = 20)]
public Color Color { get; set; }
```

#### Property Value

**Color**

### Count

 Gets the number of elements in the series (always int.MaxValue).

```
public override int Count { get; }
```

#### Property Value

**int**

### this[int]

 Gets or sets the value at the specified index (always returns the current [Value](ATAS.Indicators.LineSeries.md#ATAS_Indicators_LineSeries_Value) and throws System.NotSupportedException for setting).

```
public override decimal this[int index] { get; set; }
```

#### Parameters

**`index` int**

#### Property Value

**decimal**

### LineDashStyle

 Style of the line.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "LineDashStyle", GroupName = "Common", Description = "LineDashStyleDescription", Order = 30)]
public LineDashStyle LineDashStyle { get; set; }
```

#### Property Value

**[LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

### Text

 Text associated with the line.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Text", GroupName = "Common", Description = "LabelTextDescription", Order = 60)]
public string Text { get; set; }
```

#### Property Value

**string**

### UseScale

 Indicates whether to use scale.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "ScaleIt", GroupName = "Common", Description = "UseScaleDescription", Order = 10)]
public bool UseScale { get; set; }
```

#### Property Value

**bool**

### Value

 Value of the line.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Value", GroupName = "Common", Description = "LineValueDescription", Order = 50)]
[Range(-2000000000, 2000000000)]
public decimal Value { get; set; }
```

#### Property Value

**decimal**

### Width

 Width of the line.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "Width", GroupName = "Common", Description = "LineWidthDescription", Order = 40)]
public int Width { get; set; }
```

#### Property Value

**int**
