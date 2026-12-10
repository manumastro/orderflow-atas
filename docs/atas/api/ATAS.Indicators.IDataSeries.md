<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IDataSeries.html, scaricata il 2026-11-12 -->

# Interface IDataSeries

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for data series, providing essential properties and methods.

```
public interface IDataSeries : INotifyPanelPropertyChanged
```

**Inherited Members**

 [INotifyPanelPropertyChanged.PanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md#ATAS_Indicators_INotifyPanelPropertyChanged_PanelPropertyChanged)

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

## Properties

### Count

 Gets the number of elements in the data series.

```
int Count { get; }
```

#### Property Value

**int**

### DescriptionKey

 Get or sets the description of the data series.

```
string DescriptionKey { get; set; }
```

#### Property Value

**string**

### DrawAbovePrice

 Gets or sets whether the data series should be drawn above candles of chart.

```
bool DrawAbovePrice { get; set; }
```

#### Property Value

**bool**

### Id

 Gets the unique and constant data series ID for data serialization.

```
string Id { get; }
```

#### Property Value

**string**

### IgnoredByAlerts

 Gets or sets a value indicating whether the data series should be ignored by alerts.

```
bool IgnoredByAlerts { get; set; }
```

#### Property Value

**bool**

### IsHidden

 Gets or sets a value indicating whether the data series properties should be hidden from the settings window.

```
bool IsHidden { get; set; }
```

#### Property Value

**bool**

### IsVisible

 Gets a value is should series drawn.

```
bool IsVisible { get; }
```

#### Property Value

**bool**

### this[int]

 Gets or sets the value of the data series at the specified bar as an untyped object.

```
object this[int index] { get; set; }
```

#### Parameters

**`index` int**

 The bar index.

#### Property Value

**object**

### Name

 Gets or sets the name of the data series.

```
string Name { get; set; }
```

#### Property Value

**string**

### RenderId

 Unique series id for all panels and indicators

```
string RenderId { get; init; }
```

#### Property Value

**string**

### ResetAlertsOnNewBar

 Gets or sets a value indicating whether alerts should be reset on a new bar.

```
bool ResetAlertsOnNewBar { get; set; }
```

#### Property Value

**bool**

### ShowNameOnMouseOver

 Gets or sets a value indicating whether the name of the data series should be shown on mouseover.

```
bool ShowNameOnMouseOver { get; set; }
```

#### Property Value

**bool**

### ShowTooltip

 Gets or sets a value indicating whether the data series tooltip should be shown.

```
bool ShowTooltip { get; set; }
```

#### Property Value

**bool**

### Type

 Gets the type of the data series from the enumeration.

```
DataSeriesType Type { get; }
```

#### Property Value

**[DataSeriesType](ATAS.Indicators.DataSeriesType.md)**

### UseMinimizedModeIfEnabled

 Gets or sets a value indicating whether the minimized mode should be used if enabled.

```
bool UseMinimizedModeIfEnabled { get; set; }
```

#### Property Value

**bool**

### ValueCurrency

 Gets or sets the currency code of the values (PLAT-5080). When set, the platform labels the values
as money with the currency sign ("€13.9K") on the axis and in tooltips. Null - plain numbers.

Not in ATAS 8.0.15 yet: available from the next version.

```
string? ValueCurrency { get; set; }
```

#### Property Value

**string**

## Methods

### Clear()

 Clears all elements from the data series.

```
void Clear()
```

## Events

### Changed

 Event raised when the data series is changed at a specific bar.

```
event Action Changed
```

#### Event Type

**Action**
