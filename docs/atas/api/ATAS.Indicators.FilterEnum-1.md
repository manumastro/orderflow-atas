<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FilterEnum-1.html, scaricata il 2026-11-12 -->

# Class FilterEnum

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a filter whose value is a member of the enumeration `TEnum`.

```
public class FilterEnum : Filter>, IFilterValue, IFilterEnum, IFilter where TEnum : struct, Enum
```

#### Type Parameters

**`TEnum`**

 The enumeration type of the filter value.

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [Filter](ATAS.Indicators.Filter-2.md)<TEnum, [FilterEnum](ATAS.Indicators.FilterEnum-1.md)<TEnum>>

 FilterEnum<TEnum>

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilterEnum](ATAS.Indicators.IFilterEnum.md)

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

### FilterEnum()

 Initializes a new instance of the [FilterEnum](ATAS.Indicators.FilterEnum-1.md) class with default parameters.

```
public FilterEnum()
```

### FilterEnum(bool, bool)

 Initializes a new instance of the [FilterEnum](ATAS.Indicators.FilterEnum-1.md) class with the specified parameters.

```
public FilterEnum(bool enabledVisible, bool asScalar = false)
```

#### Parameters

**`enabledVisible` bool**

 Specifies whether the "Enabled" property is visible to users.

**`asScalar` bool**

 Specifies whether the filter operates in scalar mode.

## Properties

### EnumType

 Gets the enumeration type of the filter value, `TEnum`.

```
public Type EnumType { get; }
```

#### Property Value

**Type**

## Methods

### GetStringValue()

 Gets the display name of the current value: the name from its `Display`, `LocalizedDisplayName`
or `DisplayName` attribute, or the enumeration member name if it has none.

Added in ATAS 8.0.15.

```
public override string GetStringValue()
```

#### Returns

**string**

 The display name of [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value).
