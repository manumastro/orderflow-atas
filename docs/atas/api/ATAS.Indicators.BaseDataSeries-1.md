<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.BaseDataSeries-1.html, scaricata il 2026-11-12 -->

# Class BaseDataSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base generic data series class providing common functionality.

```
[DataContract]
public abstract class BaseDataSeries : IDataSeries, INotifyPanelPropertyChanged
```

#### Type Parameters

**`T`**

 Type of the data series.

**Inheritance**

 object

 BaseDataSeries<T>

**Implements**

 [IDataSeries](ATAS.Indicators.IDataSeries.md)

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

**Derived**

 [CandleDataSeries](ATAS.Indicators.CandleDataSeries.md)

 [CandlePartSeries](ATAS.Indicators.CandlePartSeries.md)

 [IndicatorSeries](ATAS.Indicators.IndicatorSeries.md)

 [LineSeries](ATAS.Indicators.LineSeries.md)

 [ObjectDataSeries](ATAS.Indicators.ObjectDataSeries.md)

 [PaintbarsDataSeries](ATAS.Indicators.PaintbarsDataSeries.md)

 [PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md)

 [RangeDataSeries](ATAS.Indicators.RangeDataSeries.md)

 [ValueDataSeries](ATAS.Indicators.ValueDataSeries.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.CalcAverage(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcAverage_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.CalcSum(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_CalcSum_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MAX(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MAX_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [Extensions.MIN(IDataSeries, int, int)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_MIN_ATAS_Indicators_IDataSeries_System_Int32_System_Int32_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### BaseDataSeries(DataSeriesType)

 Initializes a new instance of the [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md) class of the specified type
without setting its ID, name or [RenderId](ATAS.Indicators.BaseDataSeries-1.md#ATAS_Indicators_BaseDataSeries_1_RenderId).

```
protected BaseDataSeries(DataSeriesType type)
```

#### Parameters

**`type` [DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 The type of the data series.

### BaseDataSeries(string, DataSeriesType)

 Initializes a new instance of the [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md) class whose name equals its ID.

```
protected BaseDataSeries(string id, DataSeriesType type)
```

#### Parameters

**`id` string**

 The unique and constant data series ID used for serialization; also used as the name.

**`type` [DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 The type of the data series.

#### Exceptions

**ArgumentNullException**

 `id` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### BaseDataSeries(string, string, DataSeriesType)

 Initializes a new instance of the [BaseDataSeries](ATAS.Indicators.BaseDataSeries-1.md) class with the specified ID and name.

```
protected BaseDataSeries(string id, string name, DataSeriesType type)
```

#### Parameters

**`id` string**

 The unique and constant data series ID used for serialization.

**`name` string**

 The name of the data series.

**`type` [DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

 The type of the data series.

#### Exceptions

**ArgumentNullException**

 `id` or `name` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

## Properties

### Count

 Gets the number of elements in the data series.

```
[Browsable(false)]
[IgnoreDataMember]
public abstract int Count { get; }
```

#### Property Value

**int**

### DescriptionKey

 Get or sets the description of the data series.

```
[Browsable(false)]
[DataMember]
public string DescriptionKey { get; set; }
```

#### Property Value

**string**

### DrawAbovePrice

 Gets or sets whether the data series should be drawn above candles of chart.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "DrawAbovePrice", Description = "DrawAbovePriceDescription", Order = 100)]
public bool DrawAbovePrice { get; set; }
```

#### Property Value

**bool**

### Id

 Gets or sets the unique and constant data series ID for data serialization.

```
[Browsable(false)]
[DataMember]
public string Id { get; set; }
```

#### Property Value

**string**

### IgnoredByAlerts

 Gets or sets a value indicating whether the data series should be ignored by alerts.

```
[DataMember]
[Display(ResourceType = typeof(Strings), Name = "IgnoredByAlerts", Description = "IgnoredByAlertsDescription", Order = 100)]
public bool IgnoredByAlerts { get; set; }
```

#### Property Value

**bool**

### IsHidden

 Gets or sets a value indicating whether the data series properties should be hidden from the settings window.

```
[Browsable(false)]
public bool IsHidden { get; set; }
```

#### Property Value

**bool**

### IsVisible

 Gets a value indicating whether the data series is drawn on the chart.
The base implementation returns [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool); derived series override it according to their visibility settings.

```
[Browsable(false)]
public virtual bool IsVisible { get; }
```

#### Property Value

**bool**

### this[int]

 Gets or sets the element at the specified index.

```
public abstract T this[int index] { get; set; }
```

#### Parameters

**`index` int**

 must be a non-negative integer.

#### Property Value

**T**

 An element of type T at the specified index.

### Name

 Gets or sets the name of the data series.

```
[Browsable(false)]
[DataMember]
public string Name { get; set; }
```

#### Property Value

**string**

### RenderId

 Gets the identifier the chart renderer uses to cache scaled data of this series instance.
A new GUID is assigned by the constructors that take an ID; it is not serialized.

```
[Browsable(false)]
public string RenderId { get; init; }
```

#### Property Value

**string**

### ResetAlertsOnNewBar

 Gets or sets a value indicating whether alerts should be reset on a new bar.

```
[Browsable(false)]
public bool ResetAlertsOnNewBar { get; set; }
```

#### Property Value

**bool**

### ShowNameOnMouseOver

 Gets or sets a value indicating whether the name of the data series should be shown on mouseover.

```
[Browsable(false)]
public bool ShowNameOnMouseOver { get; set; }
```

#### Property Value

**bool**

### ShowTooltip

 Gets or sets a value indicating whether the data series tooltip should be shown.

```
[Browsable(false)]
public bool ShowTooltip { get; set; }
```

#### Property Value

**bool**

### Type

 Gets the type of the data series from the enumeration.

```
[Browsable(false)]
[DataMember]
public DataSeriesType Type { get; }
```

#### Property Value

**[DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

### UseMinimizedModeIfEnabled

 Gets or sets a value indicating whether the minimized mode should be used if enabled.

```
[Browsable(false)]
public bool UseMinimizedModeIfEnabled { get; set; }
```

#### Property Value

**bool**

### ValueCurrency

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public string? ValueCurrency { get; set; }
```

#### Property Value

**string**

## Methods

### Clear()

 Clears all elements from the data series.

```
public virtual void Clear()
```

### RaiseChanged(int)

 Raises the [Changed](ATAS.Indicators.BaseDataSeries-1.md#ATAS_Indicators_BaseDataSeries_1_Changed) event for the specified bar.

```
protected void RaiseChanged(int bar)
```

#### Parameters

**`bar` int**

 The index of the bar whose value changed.

### RaisePanelPropertyChanged(string)

 Raises the [PanelPropertyChanged](ATAS.Indicators.BaseDataSeries-1.md#ATAS_Indicators_BaseDataSeries_1_PanelPropertyChanged) event for the specified property.

```
protected virtual void RaisePanelPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### RaisePropertyChanged(string)

 Raises the [PropertyChanged](ATAS.Indicators.BaseDataSeries-1.md#ATAS_Indicators_BaseDataSeries_1_PropertyChanged) event for the specified property.

```
protected virtual void RaisePropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### ToString()

 Returns an empty string.

```
public override string ToString()
```

#### Returns

**string**

 string.Empty.

## Events

### Changed

 Added in ATAS 8.0.15.

```
public event Action? Changed
```

#### Event Type

**Action**

### PanelPropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PanelPropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
