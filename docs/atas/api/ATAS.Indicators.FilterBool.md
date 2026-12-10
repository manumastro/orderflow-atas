<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FilterBool.html, scaricata il 2026-11-12 -->

# Class FilterBool

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a filter with a boolean value type.
Inherits from [Filter](ATAS.Indicators.Filter-2.md) where `TValue` is set to bool and `TFilter` is set to [FilterBool](ATAS.Indicators.FilterBool.md).

```
public sealed class FilterBool : Filter, IFilterValue, IFilter
```

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [Filter](ATAS.Indicators.Filter-2.md)<bool, [FilterBool](ATAS.Indicators.FilterBool.md)>

 FilterBool

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilter](ATAS.Indicators.IFilter.md)

**Inherited Members**

 [FilterBase.Clone()](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Clone)

 [FilterBase.Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled)

 [FilterBase.EnabledVisible](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_EnabledVisible)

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

### FilterBool()

 Initializes a new instance of the [FilterBool](ATAS.Indicators.FilterBool.md) class with default visibility settings.

```
public FilterBool()
```

### FilterBool(bool, bool)

 Initializes a new instance of the [FilterBool](ATAS.Indicators.FilterBool.md) class with the specified visibility of the [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) property and scalar value.

```
public FilterBool(bool enableVisible, bool asScalar = false)
```

#### Parameters

**`enableVisible` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the [Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled) property should be visible; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

**`asScalar` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the filter holds a scalar value; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
