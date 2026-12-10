<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.EnabledWhenAttribute.html, scaricata il 2026-11-12 -->

# Class EnabledWhenAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 Keeps the property editable only when the specified source property's value
matches one of the provided values; otherwise the editor is disabled (greyed out)
in the settings UI. Mirrors [VisibleWhenAttribute](OFT.Attributes.VisibleWhenAttribute.md) but disables the
editor instead of hiding the row — use this when the property should stay visible
so the user knows it exists, yet cannot be changed in the current mode.

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class EnabledWhenAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 EnabledWhenAttribute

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

### EnabledWhenAttribute(string, params object[])

 Initializes the attribute.

```
public EnabledWhenAttribute(string propertyName, params object[] values)
```

#### Parameters

**`propertyName` string**

 Name of the source property whose value controls the editable state.

**`values` object[]**

 Allowed values of the source property for this property to be editable.

## Properties

### PropertyName

 Name of the source property whose value determines the editable state.

```
public string PropertyName { get; }
```

#### Property Value

**string**

### Values

 The set of values for which this property is editable.
If the source property's current value is in this set, the property is editable;
otherwise its editor is disabled (greyed out).

```
public object[] Values { get; }
```

#### Property Value

**object[]**
