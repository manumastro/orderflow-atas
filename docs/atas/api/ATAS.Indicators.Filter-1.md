<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Filter-1.html, scaricata il 2026-11-12 -->

# Class Filter

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a filter with a specific value type `TValue`.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TFilter` is set to [Filter](ATAS.Indicators.Filter-1.md).

```
public class Filter : Filter>, IFilterValue, IFilter
```

#### Type Parameters

**`TValue`**

 The type of value held by the filter.

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [Filter](ATAS.Indicators.Filter-2.md)<TValue, [Filter](ATAS.Indicators.Filter-1.md)<TValue>>

 Filter<TValue>

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilter](ATAS.Indicators.IFilter.md)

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

### Filter()

 Initializes a new instance of the [Filter](ATAS.Indicators.Filter-1.md) class with default visibility settings.

```
public Filter()
```

### Filter(bool, bool)

 Initializes a new instance of the [Filter](ATAS.Indicators.Filter-1.md) class with the specified visibility of the Enabled property and scalar value.

```
public Filter(bool enabledVisible, bool asScalar = false)
```

#### Parameters

**`enabledVisible` bool**

 True if the Enabled property should be visible; otherwise, false.

**`asScalar` bool**

 True if the filter holds a scalar value; otherwise, false.
