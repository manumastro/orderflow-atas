<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Filter-2.html, scaricata il 2026-11-12 -->

# Class Filter

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Generic filter class that implements the [IFilterValue](ATAS.Indicators.IFilterValue.md) interface.

```
public class Filter : FilterBase, IFilterValue, IFilter where TFilter : FilterBase, IFilterValue
```

#### Type Parameters

**`TValue`**

 The type of the filter value.

**`TFilter`**

 The type of the derived filter.

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 Filter<TValue, TFilter>

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilter](ATAS.Indicators.IFilter.md)

**Derived**

 [Filter](ATAS.Indicators.Filter.md)

 [FilterBool](ATAS.Indicators.FilterBool.md)

 [FilterColor](ATAS.Indicators.FilterColor.md)

 [FilterEnum](ATAS.Indicators.FilterEnum-1.md)

 [FilterHeatmapTypes](ATAS.Indicators.FilterHeatmapTypes.md)

 [FilterInt](ATAS.Indicators.FilterInt.md)

 [FilterKey](ATAS.Indicators.FilterKey.md)

 [FilterRangeBase](ATAS.Indicators.FilterRangeBase-2.md)

 [FilterRenderPen](ATAS.Indicators.FilterRenderPen.md)

 [FilterString](ATAS.Indicators.FilterString.md)

 [FilterTimeSpan](ATAS.Indicators.FilterTimeSpan.md)

 [Filter](ATAS.Indicators.Filter-1.md)

 [VolumeFilter](ATAS.Indicators.VolumeFilter.md)

**Inherited Members**

 [FilterBase._asScalar](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase__asScalar)

 [FilterBase.Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled)

 [FilterBase.EnabledVisible](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_EnabledVisible)

 [NotifyPropertyChangedBase.RaisePropertyChanged(string)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_RaisePropertyChanged_System_String_)

 [NotifyPropertyChangedBase.SetProperty(ref TProperty, TProperty, string, Action)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_SetProperty__1___0____0_System_String_System_Action_)

 [NotifyPropertyChangedBase.PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [FilterExtensions.Apply(TFilter, TFilter?)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_Apply__1___0___0_)

 [FilterExtensions.SetEnabled(IFilter?, bool)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_SetEnabled_ATAS_Indicators_IFilter_System_Boolean_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### Filter()

 Initializes a new instance of the [Filter](ATAS.Indicators.Filter-2.md) class with default parameters.

```
public Filter()
```

### Filter(bool, bool)

 Initializes a new instance of the [Filter](ATAS.Indicators.Filter-2.md) class with the specified parameters.

```
public Filter(bool enabledVisible, bool asScale = false)
```

#### Parameters

**`enabledVisible` bool**

 Specifies whether the "Enabled" property is visible to users.

**`asScale` bool**

 Specifies whether the filter operates in scalar mode.

## Properties

### Value

 Gets or sets the value of the filter.

```
[Display(ResourceType = typeof(Strings), Name = "Filter", Order = 2)]
public TValue Value { get; set; }
```

#### Property Value

**TValue**

## Methods

### Clone()

```
public override object Clone()
```

#### Returns

**object**

### CreateNew()

 Creates a new instance of the derived filter type.

```
protected virtual TFilter CreateNew()
```

#### Returns

**TFilter**

 The new instance of the derived filter type.

### Equals(Filter)

 Determines whether this filter has the same [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) and [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) state as another filter.

```
protected bool Equals(Filter other)
```

#### Parameters

**`other` [Filter](ATAS.Indicators.Filter-2.md)**

 The filter to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if both the values and the enabled states are equal; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### Equals(object?)

 Determines whether the specified object is a filter of the same type with the same [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) and [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) state.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 The object to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the object is the same instance or an equal filter; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### GetHashCode()

 Returns a hash code computed from [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) and [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled).

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code of the filter.

### GetRealValue(TValue?)

 Normalizes a value before it is assigned to [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value); the result is then passed to [ValueOnChanging(TValue?, TValue?)](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_ValueOnChanging__0__0_).
The base implementation returns the value unchanged.

```
protected virtual TValue? GetRealValue(TValue? value)
```

#### Parameters

**`value` TValue**

 The value being assigned.

#### Returns

**TValue**

 The value to store.

### GetStringValue()

 Added in ATAS 8.0.15.

```
public virtual string GetStringValue()
```

#### Returns

**string**

 The string representation of the value.

### RaiseValueOnChanged()

 Raises the [PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged) event for the [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) property and invokes the value changed action.

```
protected void RaiseValueOnChanged()
```

### RefreshValue()

 Asks bindings to reread [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) without changing it or invoking the
value-changed action. This also restores an editor whose uncommitted input is invalid.

Not in ATAS 8.0.15 yet: available from the next version.

```
public void RefreshValue()
```

### SetValueSilently(TValue)

 Sets value of Value property. Returns false when new value equals new value

```
public bool SetValueSilently(TValue value)
```

#### Parameters

**`value` TValue**

#### Returns

**bool**

### ToString()

 Converts the filter to its string representation.

```
public override string ToString()
```

#### Returns

**string**

 A string that represents the filter.

### ValueOnChanged(Action)

 Sets an action to be invoked when the value of the filter has changed.

```
public TFilter ValueOnChanged(Action onChanged)
```

#### Parameters

**`onChanged` Action**

 The action to be invoked.

#### Returns

**TFilter**

 The current filter instance.

### ValueOnChanging(Func, TValue>)

 Sets a function to be invoked when the value of the filter is changing.

```
public TFilter ValueOnChanging(Func, TValue> onChanging)
```

#### Parameters

**`onChanging` Func, TValue>**

 The function to be invoked.

#### Returns

**TFilter**

 The current filter instance.

### ValueOnChanging(TValue?, TValue?)

 Invoked when the value of the filter is changing.

```
protected virtual TValue ValueOnChanging(TValue? oldValue, TValue? newValue)
```

#### Parameters

**`oldValue` TValue**

 The old value of the filter.

**`newValue` TValue**

 The new value of the filter.

#### Returns

**TValue**

 The new value to be set for the filter.

## Operators

### operator ==(Filter?, Filter?)

 Determines whether two filters are equal by [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) and [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) state.

```
public static bool operator ==(Filter? left, Filter? right)
```

#### Parameters

**`left` [Filter](ATAS.Indicators.Filter-2.md)**

 The first filter.

**`right` [Filter](ATAS.Indicators.Filter-2.md)**

 The second filter.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the filters are equal or both are [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null); otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### explicit operator TValue(Filter)

 Converts the [Filter](ATAS.Indicators.Filter-2.md) to its value of type `TValue`.

```
public static explicit operator TValue(Filter other)
```

#### Parameters

**`other` [Filter](ATAS.Indicators.Filter-2.md)**

 The filter to convert.

#### Returns

**TValue**

### operator !=(Filter?, Filter?)

 Determines whether two filters differ by [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) or [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) state.

```
public static bool operator !=(Filter? left, Filter? right)
```

#### Parameters

**`left` [Filter](ATAS.Indicators.Filter-2.md)**

 The first filter.

**`right` [Filter](ATAS.Indicators.Filter-2.md)**

 The second filter.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the filters are not equal; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
