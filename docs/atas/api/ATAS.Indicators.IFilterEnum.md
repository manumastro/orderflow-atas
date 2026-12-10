<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IFilterEnum.html, scaricata il 2026-11-12 -->

# Interface IFilterEnum

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a filter whose value is an enumeration member.

```
public interface IFilterEnum : IFilter
```

**Inherited Members**

 [IFilter.Enabled](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_Enabled)

 [IFilter.EnabledVisible](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_EnabledVisible)

 [IFilter.AsScalar](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_AsScalar)

**Extension Methods**

 [FilterExtensions.SetEnabled(IFilter?, bool)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_SetEnabled_ATAS_Indicators_IFilter_System_Boolean_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### EnumType

 Gets the enumeration type of the filter value.

```
Type EnumType { get; }
```

#### Property Value

**Type**
