<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.TabAttribute.html, scaricata il 2026-11-12 -->

# Class TabAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 Attribute that assigns a property or all properties of a class to a named tab
in the settings UI. Use alongside System.ComponentModel.DataAnnotations.DisplayAttribute
for property display metadata (Name, GroupName, Description, Order).

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Class|AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class TabAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 TabAttribute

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

### TabAttribute()

 Initializes the attribute; set [TabName](OFT.Attributes.TabAttribute.md#OFT_Attributes_TabAttribute_TabName).

```
public TabAttribute()
```

## Properties

### ResourceType

 Resource type for localization of [TabName](OFT.Attributes.TabAttribute.md#OFT_Attributes_TabAttribute_TabName).

```
public Type? ResourceType { get; set; }
```

#### Property Value

**Type**

### TabName

 Tab name. If [ResourceType](OFT.Attributes.TabAttribute.md#OFT_Attributes_TabAttribute_ResourceType) is set, this is treated as a resource key.

```
public string? TabName { get; set; }
```

#### Property Value

**string**

### TabOrder

 Tab display order. Lower values appear first. Tabs with equal order
are sorted by the order their first property appears in the class.
When not set, the tab is sorted purely by its source declaration order.

```
public int TabOrder { get; set; }
```

#### Property Value

**int**

## Methods

### GetLocalizedTab()

 Gets the localized tab name. Returns `null` if [TabName](OFT.Attributes.TabAttribute.md#OFT_Attributes_TabAttribute_TabName) is not set.

```
public string? GetLocalizedTab()
```

#### Returns

**string**

### GetTabOrder()

 Returns the explicitly assigned [TabOrder](OFT.Attributes.TabAttribute.md#OFT_Attributes_TabAttribute_TabOrder), or `null` if not set.

```
public int? GetTabOrder()
```

#### Returns

**int?**
