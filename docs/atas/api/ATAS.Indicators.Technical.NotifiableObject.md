<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.NotifiableObject.html, scaricata il 2026-11-12 -->

# Class NotifiableObject

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

 Added in ATAS 8.0.15.

```
public abstract class NotifiableObject
```

**Inheritance**

 object

 NotifiableObject

**Derived**

 [LevelSettings](ATAS.Indicators.Technical.LevelSettings.md)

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

### NotifiableObject()

```
protected NotifiableObject()
```

## Methods

### OnPropertyChanged(string)

```
protected void OnPropertyChanged(string propertyName = "")
```

#### Parameters

**`propertyName` string**

### SetField(ref T, T, string)

```
protected bool SetField(ref T field, T value, string propertyName = "")
```

#### Parameters

**`field` T**

**`value` T**

**`propertyName` string**

#### Returns

**bool**

#### Type Parameters

**`T`**

## Events

### PropertyChanged

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
