<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IFilterValue.html, scaricata il 2026-11-12 -->

# Interface IFilterValue

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a filter with a flexible value that can hold data of any type.
Inherits the properties of [IFilter](ATAS.Indicators.IFilter.md).

```
public interface IFilterValue : IFilter
```

**Inherited Members**

 [IFilter.Enabled](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_Enabled)

 [IFilter.EnabledVisible](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_EnabledVisible)

 [IFilter.AsScalar](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_AsScalar)

**Extension Methods**

 [FilterExtensions.SetEnabled(IFilter?, bool)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_SetEnabled_ATAS_Indicators_IFilter_System_Boolean_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [FilterExtensions.Apply(TFilter, TFilter?)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_Apply__1___0___0_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### Value

 Gets or sets the value of the filter.
The value can hold data of any type.

```
object Value { get; set; }
```

#### Property Value

**object**

## Methods

### GetStringValue()

 Gets the string representation of value of the filter.

Added in ATAS 8.0.15.

```
string GetStringValue()
```

#### Returns

**string**

 The string representation of the value.
