<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.OIAnalyzer.Range.html, scaricata il 2026-11-12 -->

# Class OIAnalyzer.Range

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class OIAnalyzer.Range : NotifyPropertyChangedBase
```

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 OIAnalyzer.Range

**Inherited Members**

 [NotifyPropertyChangedBase.RaisePropertyChanged(string)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_RaisePropertyChanged_System_String_)

 [NotifyPropertyChangedBase.SetProperty(ref TProperty, TProperty, string, Action)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_SetProperty__1___0____0_System_String_System_Action_)

 [NotifyPropertyChangedBase.PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### Range()

```
public Range()
```

## Properties

### From

```
[Display(ResourceType = typeof(Strings), Name = "Minimum", Order = 20)]
public int From { get; set; }
```

#### Property Value

**int**

### To

```
[Display(ResourceType = typeof(Strings), Name = "Maximum", Order = 10)]
public int To { get; set; }
```

#### Property Value

**int**
