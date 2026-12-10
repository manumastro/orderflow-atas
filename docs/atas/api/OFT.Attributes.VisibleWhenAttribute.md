<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.VisibleWhenAttribute.html, scaricata il 2026-11-12 -->

# Class VisibleWhenAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 Makes the property visible only when the specified source property's value
matches one of the provided values. Used for dynamic property visibility
in the settings UI (e.g., showing/hiding properties based on a mode enum).

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class VisibleWhenAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 VisibleWhenAttribute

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

### VisibleWhenAttribute(string, params object[])

 Initializes the attribute.

```
public VisibleWhenAttribute(string propertyName, params object[] values)
```

#### Parameters

**`propertyName` string**

 Name of the source property whose value controls visibility.

**`values` object[]**

 Allowed values of the source property for this property to be visible.

## Properties

### PropertyName

 Name of the source property whose value determines visibility.

```
public string PropertyName { get; }
```

#### Property Value

**string**

### Values

 The set of values for which this property is visible.
If the source property's current value is in this set, the property is shown.

```
public object[] Values { get; }
```

#### Property Value

**object[]**
