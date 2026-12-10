<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.ContextActionAttribute.html, scaricata il 2026-11-12 -->

# Class ContextActionAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Adds a context menu item to the editor of a setting; choosing it calls a parameterless method of the object.

Not in ATAS 8.0.15 yet: available from the next version.

```
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class ContextActionAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 ContextActionAttribute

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

### ContextActionAttribute(string, string, Type)

 Initializes the attribute.

```
public ContextActionAttribute(string methodName, string name, Type resourceType)
```

#### Parameters

**`methodName` string**

 The name of the parameterless method of the object the item calls.

**`name` string**

 The name of the static string property of `resourceType` with the text of the item.

**`resourceType` Type**

 The resource class with the text of the item.

## Properties

### MethodName

 Gets the name of the parameterless method of the object the item calls; the item is not shown when the method
is not found.

```
public string MethodName { get; }
```

#### Property Value

**string**

### Name

 Gets the name of the static string property of [ResourceType](OFT.Attributes.Editors.ContextActionAttribute.md#OFT_Attributes_Editors_ContextActionAttribute_ResourceType) with the text of the item.

```
public string Name { get; }
```

#### Property Value

**string**

### ResourceType

 Gets the resource class with the text of the item.

```
public Type ResourceType { get; }
```

#### Property Value

**Type**

## Methods

### GetDisplayName()

 Gets the text of the item: the value of the [Name](OFT.Attributes.Editors.ContextActionAttribute.md#OFT_Attributes_Editors_ContextActionAttribute_Name) property of [ResourceType](OFT.Attributes.Editors.ContextActionAttribute.md#OFT_Attributes_Editors_ContextActionAttribute_ResourceType), or
[Name](OFT.Attributes.Editors.ContextActionAttribute.md#OFT_Attributes_Editors_ContextActionAttribute_Name) itself when there is no such property.

```
public string GetDisplayName()
```

#### Returns

**string**

 The text of the item.
