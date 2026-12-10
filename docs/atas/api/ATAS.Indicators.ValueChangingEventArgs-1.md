<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ValueChangingEventArgs-1.html, scaricata il 2026-11-12 -->

# Class ValueChangingEventArgs

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Provides event arguments for a value changing event.

```
public class ValueChangingEventArgs
```

#### Type Parameters

**`TValue`**

 The type of the value.

**Inheritance**

 object

 ValueChangingEventArgs<TValue>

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

### ValueChangingEventArgs(TValue, TValue)

 Initializes a new instance of the [ValueChangingEventArgs](ATAS.Indicators.ValueChangingEventArgs-1.md) class with the specified old and new values.

```
public ValueChangingEventArgs(TValue oldValue, TValue newValue)
```

#### Parameters

**`oldValue` TValue**

 The old value before the change.

**`newValue` TValue**

 The new value after the change.

## Properties

### NewValue

 Gets the new value after the change.

```
public TValue NewValue { get; }
```

#### Property Value

**TValue**

### OldValue

 Gets the old value before the change.

```
public TValue OldValue { get; }
```

#### Property Value

**TValue**
