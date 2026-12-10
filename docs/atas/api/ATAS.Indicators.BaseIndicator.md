<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.BaseIndicator.html, scaricata il 2026-11-12 -->

# Class BaseIndicator

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base class for custom indicators in a chart.

```
[DataContract]
public abstract class BaseIndicator : ChartObject, INotifyPanelPropertyChanged, IPropertiesEditorOwner
```

**Inheritance**

 object

 [TrackedPropertyBase](ATAS.Indicators.Filters.TrackedPropertyBase.md)

 [ChartObject](ATAS.Indicators.ChartObject.md)

 BaseIndicator

**Implements**

 [INotifyPanelPropertyChanged](ATAS.Indicators.INotifyPanelPropertyChanged.md)

 [IPropertiesEditorOwner](ATAS.Indicators.IPropertiesEditorOwner.md)

**Derived**

 [ExtendedIndicator](ATAS.Indicators.ExtendedIndicator.md)

**Inherited Members**

 [ChartObject.ProcessMouseClick(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseClick_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseWheel(int)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseWheel_System_Int32_)

 [ChartObject.ProcessMouseDown(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseDown_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseUp(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseUp_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseMove(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseMove_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessMouseDoubleClick(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessMouseDoubleClick_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.GetCursor(RenderControlMouseEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_GetCursor_OFT_Rendering_Control_RenderControlMouseEventArgs_)

 [ChartObject.ProcessKeyDown(KeyEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessKeyDown_System_Windows_Input_KeyEventArgs_)

 [ChartObject.ProcessKeyUp(KeyEventArgs)](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_ProcessKeyUp_System_Windows_Input_KeyEventArgs_)

 [ChartObject.LockedOnChanged()](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_LockedOnChanged)

 [ChartObject.Visible](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Visible)

 [ChartObject.Locked](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Locked)

 [ChartObject.AllowedInteraction](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_AllowedInteraction)

 [TrackedPropertyBase.SetProperty(ref TProperty, TProperty, Action, Func, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetProperty__1___0____0_System_Action_System_Func___0_System_Boolean__System_String_)

 [TrackedPropertyBase.SetTrackedProperty(ref TProperty, TProperty, Action, string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_SetTrackedProperty__1___0____0_System_Action_System_String__System_String_)

 [TrackedPropertyBase.OnChangeProperty(string)](ATAS.Indicators.Filters.TrackedPropertyBase.md#ATAS_Indicators_Filters_TrackedPropertyBase_OnChangeProperty_System_String_)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.GetDescription(BaseIndicator, bool, bool, bool, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetDescription_ATAS_Indicators_BaseIndicator_System_Boolean_System_Boolean_System_Boolean_System_Boolean_)

 [Extensions.GetDescription(BaseIndicator, string, bool, bool, bool, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetDescription_ATAS_Indicators_BaseIndicator_System_String_System_Boolean_System_Boolean_System_Boolean_System_Boolean_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### BaseIndicator(bool)

 Initializes the indicator with one value series, named after the indicator and drawn as a line.

```
protected BaseIndicator(bool useCandles = false)
```

#### Parameters

**`useCandles` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to take the candles of the chart as the default source; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to take a
price series (Close by default).

## Fields

### MaxCustomNameLength

 Maximum allowed length of the user-defined [CustomName](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_CustomName).

Added in ATAS 8.0.15.

```
public const int MaxCustomNameLength = 50
```

#### Field Value

**int**

### UsedIndicators

 The list of indicators that are being used by this indicator.

```
protected readonly List UsedIndicators
```

#### Field Value

**List**

## Properties

### CurrentBar

 Bars number. All bars and the values of the corresponding data series have a serial number. The earliest bar of the chart is assigned the number 0; the next bar is assigned the number 1, and so on.

```
[Browsable(false)]
[IgnoreDataMember]
public int CurrentBar { get; }
```

#### Property Value

**int**

### CustomName

 User-defined display name of this indicator instance. It is independent from other
instances of the same indicator type and is used purely as a label. When [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null)
or empty, the auto-generated name (see [ToString()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ToString)) is shown instead.

Added in ATAS 8.0.15.

```
[DataMember]
[Browsable(false)]
public string? CustomName { get; set; }
```

#### Property Value

**string**

### DataSeries

 List of data series used by the indicator.

```
[Display(ResourceType = typeof(Strings), GroupName = "Drawing")]
[Tab(TabName = "Visualization", ResourceType = typeof(Strings))]
[IgnoreDataMember]
public List DataSeries { get; }
```

#### Property Value

**List**

### ExternalCalculation

 When [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) the indicator's own [OnCalculate(int, decimal)](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnCalculate_System_Int32_System_Decimal_) pipeline is
suppressed and its data series are filled by an external calculation service (the
platform's multi-timeframe projection host, PLAT-4527). The host listens to
[ExternalCalculateBarRequested](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalCalculateBarRequested) / [ExternalRecalculateRequested](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalRecalculateRequested)
to keep the series in sync. Not persisted; set by the host only.

Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
public bool ExternalCalculation { get; set; }
```

#### Property Value

**bool**

### IsDisposed

 Gets or sets a value indicating whether the indicator object has been disposed of.

```
[Browsable(false)]
[IgnoreDataMember]
public bool IsDisposed { get; set; }
```

#### Property Value

**bool**

### IsVerticalIndicator

 Gets or sets a value indicating whether the indicator is intended to be displayed as a vertical indicator.

```
[Browsable(false)]
public bool IsVerticalIndicator { get; set; }
```

#### Property Value

**bool**

### this[int]

 Gets or sets the value of the first data series of the indicator at the specified index.

```
public decimal this[int index] { get; protected set; }
```

#### Parameters

**`index` int**

 The index of the value to get or set.

#### Property Value

**decimal**

 The value of the indicator at the specified index.

### LineSeries

 List of line series used by the indicator.

```
[Display(ResourceType = typeof(Strings), GroupName = "Lines")]
[Tab(TabName = "Visualization", ResourceType = typeof(Strings))]
[IgnoreDataMember]
public List LineSeries { get; }
```

#### Property Value

**List**

### Name

 Name of the indicator.

```
[Browsable(false)]
public string Name { get; set; }
```

#### Property Value

**string**

### Panel

 The name of the panel where the indicator is placed.

```
[DataMember]
[Tab(TabName = "Visualization", ResourceType = typeof(Strings))]
[Display(ResourceType = typeof(Strings), Name = "Panel", GroupName = "Drawing", Description = "PanelDescription", Order = 0)]
public string Panel { get; set; }
```

#### Property Value

**string**

### PerformanceDiagnoser

 Indicator performance tracker.

```
protected static PerformanceDiagnoser? PerformanceDiagnoser { get; }
```

#### Property Value

**[PerformanceDiagnoser](Utils.Common.PerformanceDiagnoser.md)**

### PropertiesEditor

 Added in ATAS 8.0.15.

```
[Browsable(false)]
[IgnoreDataMember]
public IPropertiesEditor? PropertiesEditor { get; set; }
```

#### Property Value

**[IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

### SourceDataSeries

 Gets or sets the data series used as the source for the indicator's calculations.

```
[IgnoreDataMember]
[Tab(TabName = "Data", ResourceType = typeof(Strings))]
[Display(ResourceType = typeof(Strings), Name = "SourceDataSeries", GroupName = "Common", Description = "SourceDescription", Order = 10)]
public IDataSeries? SourceDataSeries { get; set; }
```

#### Property Value

**[IDataSeries](ATAS.Indicators.IDataSeries-1.md)**

#### Remarks

 The source data series provides the input data for the indicator's calculations.
When this property is set, the indicator will automatically recalculate its values based on the new source data series.

### SupportsExtendedSeries

 Gets value indicating whether the data series can be drawn out of chart bars

```
[Browsable(false)]
[IgnoreDataMember]
public bool SupportsExtendedSeries { get; init; }
```

#### Property Value

**bool**

### UseCandles

 Gets a value indicating whether the indicator uses candle data series.

```
[Browsable(false)]
[IgnoreDataMember]
public bool UseCandles { get; }
```

#### Property Value

**bool**

### UseProfiling

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to measure the performance of all indicators.

```
protected static bool UseProfiling { get; set; }
```

#### Property Value

**bool**

## Methods

### Add(Indicator)

 Adds an indicator to the list of used indicators by this indicator.

```
protected void Add(Indicator indicator)
```

#### Parameters

**`indicator` [Indicator](ATAS.Indicators.Indicator.md)**

 The indicator to be added to the list of used indicators.

### Calculate(int, decimal)

 Performs the calculation for the indicator at the specified bar and value.

```
protected virtual void Calculate(int bar, decimal value)
```

#### Parameters

**`bar` int**

 The bar number for which the calculation is performed.

**`value` decimal**

 The input value from the data series at the specified bar.

### Clear()

 Clear all data series.

```
protected void Clear()
```

### Dispose()

 Releases the indicator: calls [OnDispose()](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_OnDispose), clears its values and series, detaches the source and
disposes the indicators it uses. A second call does nothing.

```
public virtual void Dispose()
```

### MeasurePerformance(string)

 Measures the performance of a specific operation with the given name.
If a performance diagnoser is available, it will be used to measure the performance; otherwise, a default performance counter will be returned.

```
protected static PerfCounter MeasurePerformance(string name)
```

#### Parameters

**`name` string**

 The name of the operation to measure performance for.

#### Returns

**[PerfCounter](Utils.Common.PerfCounter.md)**

 A performance counter representing the measured performance. If no performance diagnoser is available, a default performance counter will be returned.

### OnCalculate(int, decimal)

 The main indicator calculation method is called for each bar on the history, then it is called on each tick.

```
protected abstract void OnCalculate(int bar, decimal value)
```

#### Parameters

**`bar` int**

 Bar number.

**`value` decimal**

 Input data series value.

### OnDispose()

 Called when the indicator is being disposed.

```
protected virtual void OnDispose()
```

### OnFinishRecalculate()

 The method is executed after the end of the calculation.

```
protected virtual void OnFinishRecalculate()
```

### OnInitialize()

 The method is executed before the first calculation.

```
protected virtual void OnInitialize()
```

### OnPropertiesEditorChanged(IPropertiesEditor?, IPropertiesEditor?)

 Called when the [PropertiesEditor](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertiesEditor) property changes.

Added in ATAS 8.0.15.

```
protected virtual void OnPropertiesEditorChanged(IPropertiesEditor? oldValue, IPropertiesEditor? newValue)
```

#### Parameters

**`oldValue` [IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

 The previous properties editor instance.

**`newValue` [IPropertiesEditor](ATAS.Indicators.IPropertiesEditor.md)**

 The new properties editor instance.

### OnRecalculate()

 The method is executed before a new calculation.

```
protected virtual void OnRecalculate()
```

### OnSourceChanged()

 This method is called when the [SourceDataSeries](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_SourceDataSeries) property is changed.

```
protected virtual void OnSourceChanged()
```

### OnVisibleChanged()

 Called when the [Visible](ATAS.Indicators.ChartObject.md#ATAS_Indicators_ChartObject_Visible) property changes.

```
protected override void OnVisibleChanged()
```

### RaiseBarValueChanged(int)

 Raises the [BarValueChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_BarValueChanged) event with the specified bar value.

```
protected void RaiseBarValueChanged(int bar)
```

#### Parameters

**`bar` int**

 The bar value to pass to the event handlers.

### RaisePanelPropertyChanged(string)

 Raises the [PanelPropertyChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PanelPropertyChanged) event with the specified property name.

```
protected void RaisePanelPropertyChanged(string name)
```

#### Parameters

**`name` string**

 The name of the property that changed.

### RaisePropertyChanged(object?, PropertyChangedEventArgs)

 Raises the [PropertyChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertyChanged) event with the specified event arguments.

Added in ATAS 8.0.15.

```
protected void RaisePropertyChanged(object? sender, PropertyChangedEventArgs e)
```

#### Parameters

**`sender` object**

 The sender of the event.

**`e` PropertyChangedEventArgs**

 The event arguments.

### RaisePropertyChanged(string)

 Raises the [PropertyChanged](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_PropertyChanged) event for the specified property name.

```
protected void RaisePropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### RecalculateValues()

 Recalculate the indicator values on each bar.

```
protected virtual void RecalculateValues()
```

### ToString()

 Converts the current instance of the indicator to its string representation.

```
public override string ToString()
```

#### Returns

**string**

 A string representation of the indicator.

## Events

### BarValueChanged

 Event that is raised when the value of a bar in the indicator changes.

Added in ATAS 8.0.15.

```
public event Action? BarValueChanged
```

#### Event Type

**Action**

### ExternalCalculateBarRequested

 Raised instead of a single-bar calculation when [ExternalCalculation](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalCalculation) is on
(a source data series tick arrived for the given bar).

Added in ATAS 8.0.15.

```
public event Action? ExternalCalculateBarRequested
```

#### Event Type

**Action**

### ExternalRecalculateRequested

 Raised instead of a full recalculation when [ExternalCalculation](ATAS.Indicators.BaseIndicator.md#ATAS_Indicators_BaseIndicator_ExternalCalculation) is on
(the data series were cleared and must be re-projected in full).

Added in ATAS 8.0.15.

```
public event Action? ExternalRecalculateRequested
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

 Occurs when a property of the indicator changes.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
