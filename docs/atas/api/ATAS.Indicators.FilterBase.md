<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FilterBase.html, scaricata il 2026-11-12 -->

# Class FilterBase

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Base class for filters implementing the [IFilter](ATAS.Indicators.IFilter.md) interface.

```
public abstract class FilterBase : NotifyPropertyChangedBase, IFilter
```

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 FilterBase

**Implements**

 [IFilter](ATAS.Indicators.IFilter.md)

**Derived**

 [Filter](ATAS.Indicators.Filter-2.md)

**Inherited Members**

 [NotifyPropertyChangedBase.RaisePropertyChanged(string)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_RaisePropertyChanged_System_String_)

 [NotifyPropertyChangedBase.SetProperty(ref TProperty, TProperty, string, Action)](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_SetProperty__1___0____0_System_String_System_Action_)

 [NotifyPropertyChangedBase.PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [FilterExtensions.SetEnabled(IFilter?, bool)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_SetEnabled_ATAS_Indicators_IFilter_System_Boolean_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### FilterBase()

 Initializes a new instance of the [FilterBase](ATAS.Indicators.FilterBase.md) class with default parameters.

```
protected FilterBase()
```

### FilterBase(bool, bool)

 Initializes a new instance of the [FilterBase](ATAS.Indicators.FilterBase.md) class with the specified parameters.

```
protected FilterBase(bool enabledVisible, bool asScalar)
```

#### Parameters

**`enabledVisible` bool**

 Specifies whether the "Enabled" property is visible to users.

**`asScalar` bool**

 Specifies whether the filter operates in scalar mode.

## Fields

### _asScalar

 A value indicating whether the filter operates in scalar mode; set by the constructor and exposed as [AsScalar](ATAS.Indicators.IFilter.md#ATAS_Indicators_IFilter_AsScalar).

```
protected readonly bool _asScalar
```

#### Field Value

**bool**

## Properties

### Enabled

 Gets or sets a value indicating whether the filter is enabled.

```
[Display(ResourceType = typeof(Strings), Name = "Enabled", Order = 1)]
public bool Enabled { get; set; }
```

#### Property Value

**bool**

### EnabledVisible

 Gets a value indicating whether the visibility of the "Enabled" property is visible to users.

```
[Browsable(false)]
[JsonInclude]
public bool EnabledVisible { get; }
```

#### Property Value

**bool**

## Methods

### Clone()

```
public abstract object Clone()
```

#### Returns

**object**
