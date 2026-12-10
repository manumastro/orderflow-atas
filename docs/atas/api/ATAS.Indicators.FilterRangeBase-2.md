<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FilterRangeBase-2.html, scaricata il 2026-11-12 -->

# Class FilterRangeBase

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an abstract base class for filters that represent a range of values with custom JSON serialization/deserialization.

```
public abstract class FilterRangeBase : Filter, TFilter>, IFilterValue, IFilter where TFilter : FilterBase, IFilterValue
```

#### Type Parameters

**`TValue`**

 The type of values in the range.

**`TFilter`**

 The derived filter class that implements the [IFilterValue](ATAS.Indicators.IFilterValue.md) interface.

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [Filter](ATAS.Indicators.Filter-2.md)<[FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)<TValue>, TFilter>

 FilterRangeBase<TValue, TFilter>

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilter](ATAS.Indicators.IFilter.md)

**Derived**

 [FilterRangeInt](ATAS.Indicators.FilterRangeInt.md)

**Inherited Members**

 [FilterBase._asScalar](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase__asScalar)

 [FilterBase.Clone()](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Clone)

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

### FilterRangeBase()

 Initializes a new instance of the [FilterRangeBase](ATAS.Indicators.FilterRangeBase-2.md) class with default settings.

```
protected FilterRangeBase()
```

### FilterRangeBase(bool, bool)

 Initializes a new instance of the [FilterRangeBase](ATAS.Indicators.FilterRangeBase-2.md) class with the specified settings.

```
protected FilterRangeBase(bool enabledVisible, bool asScale = false)
```

#### Parameters

**`enabledVisible` bool**

 A value indicating whether the filter's Enabled property is visible.

**`asScale` bool**

 A value indicating whether the filter represents a scalar value.

## Methods

### ValueOnChanging(FilterRangeValue?, FilterRangeValue?)

 Invoked when the value of the filter is changing.

```
protected override FilterRangeValue ValueOnChanging(FilterRangeValue? oldValue, FilterRangeValue? newValue)
```

#### Parameters

**`oldValue` [FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)**

 The old value of the filter.

**`newValue` [FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)**

 The new value of the filter.

#### Returns

**[FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)**

 The new value to be set for the filter.
