<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Filters.TrackedPropertyBase.html, scaricata il 2026-11-12 -->

# Class TrackedPropertyBase

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Filters](ATAS.Indicators.Filters.md)

**Assembly**
ATAS.Indicators.dll

 A base class for tracking property changes and notifying subscribers when a property value is modified.

```
public class TrackedPropertyBase
```

**Inheritance**

 object

 TrackedPropertyBase

**Derived**

 [ChartObject](ATAS.Indicators.ChartObject.md)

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

### TrackedPropertyBase()

```
public TrackedPropertyBase()
```

## Methods

### OnChangeProperty(string)

 Notifies subscribers when a property value changes.

```
protected virtual void OnChangeProperty(string propertyName = "")
```

#### Parameters

**`propertyName` string**

 The name of the property whose value has changed.

### SetProperty(ref TProperty, TProperty, Action?, Func?, string)

 Sets the value of a property and notifies subscribers if the value has changed.

Added in ATAS 8.0.15.

```
protected void SetProperty(ref TProperty store, TProperty value, Action? onChanged = null, Func? onChanging = null, string propertyName = "")
```

#### Parameters

**`store` TProperty**

 Reference to the backing field of the property.

**`value` TProperty**

 The new value to set.

**`onChanged` Action**

 Optional action to be executed after the property value has changed.

**`onChanging` Func**

 Optional function to be executed before the property value changes to determine if the value can be changed.

**`propertyName` string**

 The name of the property.

#### Type Parameters

**`TProperty`**

 The type of the property.

### SetTrackedProperty(ref TProperty, TProperty, Action?, string)

 Sets the value of a property that implements the System.ComponentModel.INotifyPropertyChanged interface and notifies subscribers if the value has changed.

Added in ATAS 8.0.15.

```
protected void SetTrackedProperty(ref TProperty store, TProperty value, Action? onChanged = null, string propertyName = "") where TProperty : class, INotifyPropertyChanged
```

#### Parameters

**`store` TProperty**

 Reference to the backing field of the property.

**`value` TProperty**

 The new value to set.

**`onChanged` Action**

 Optional action to be executed after the property value has changed.

**`propertyName` string**

 The name of the property.

#### Type Parameters

**`TProperty`**

 The type of the property that implements the System.ComponentModel.INotifyPropertyChanged interface.

## Events

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
