<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.NotifyPropertyChangedBase.html, scaricata il 2026-11-12 -->

# Class NotifyPropertyChangedBase

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base class for implementing the System.ComponentModel.INotifyPropertyChanged interface.

```
public class NotifyPropertyChangedBase
```

**Inheritance**

 object

 NotifyPropertyChangedBase

**Derived**

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [FilterRangeValue](ATAS.Indicators.FilterRangeValue-1.md)

 [OIAnalyzer.Range](ATAS.Indicators.Technical.OIAnalyzer.Range.md)

 [SampleProperties.Range](ATAS.Indicators.Technical.SampleProperties.Range.md)

 [SessionColor.SessionSettings](ATAS.Indicators.Technical.SessionColor.SessionSettings.md)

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

### NotifyPropertyChangedBase()

```
public NotifyPropertyChangedBase()
```

## Methods

### RaisePropertyChanged(string?)

 Raises the PropertyChanged event for the specified property name.

```
protected void RaisePropertyChanged(string? propertyName = null)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### SetProperty(ref TProperty, TProperty, string?, Action?)

 Assigns a new value to the backing field and, if the value changed, raises [PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged) and invokes `onChanged`.
Does nothing when the new value equals the current one.

```
protected void SetProperty(ref TProperty store, TProperty value, string? propertyName = null, Action? onChanged = null)
```

#### Parameters

**`store` TProperty**

 The backing field of the property.

**`value` TProperty**

 The new value.

**`propertyName` string**

 The name of the property; filled in automatically by the compiler when omitted.

**`onChanged` Action**

 An optional action invoked after the value has changed and the event has been raised.

#### Type Parameters

**`TProperty`**

 The type of the property.

## Events

### PropertyChanged

 Event that is raised when a property value changes.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
