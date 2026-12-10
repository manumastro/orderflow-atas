<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.MaskAttribute.html, scaricata il 2026-11-12 -->

# Class MaskAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Restricts the input of a text or numeric setting to a mask.

```
[AttributeUsage(AttributeTargets.Property)]
public class MaskAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 MaskAttribute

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

### MaskAttribute()

 Initializes a numeric mask; set [Mask](OFT.Attributes.Editors.MaskAttribute.md#OFT_Attributes_Editors_MaskAttribute_Mask) or [MethodName](OFT.Attributes.Editors.MaskAttribute.md#OFT_Attributes_Editors_MaskAttribute_MethodName).

```
public MaskAttribute()
```

### MaskAttribute(MaskTypes, string)

 Initializes a mask of the given kind.

Added in ATAS 8.0.15.

```
public MaskAttribute(MaskTypes type, string mask)
```

#### Parameters

**`type` [MaskTypes](OFT.Attributes.Editors.MaskTypes.md)**

 The kind of the mask.

**`mask` string**

 The mask, in the syntax of `type`.

## Properties

### Culture

 Gets or sets the name of the culture the mask is applied with (for example `en-US`); the current culture when
empty. Applied by ATAS X.

```
public string Culture { get; set; }
```

#### Property Value

**string**

### Mask

 Gets or sets the mask, in the syntax of [MaskType](OFT.Attributes.Editors.MaskAttribute.md#OFT_Attributes_Editors_MaskAttribute_MaskType).

```
public string Mask { get; set; }
```

#### Property Value

**string**

### MaskAsDisplayFormat

 Gets or sets a value indicating whether the value is also displayed with the mask when it is not being edited;
[true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

```
public bool MaskAsDisplayFormat { get; set; }
```

#### Property Value

**bool**

### MaskType

 Gets or sets the kind of the mask; [Numeric](OFT.Attributes.Editors.MaskTypes.md#OFT_Attributes_Editors_MaskTypes_Numeric) by default.

```
public MaskTypes MaskType { get; set; }
```

#### Property Value

**[MaskTypes](OFT.Attributes.Editors.MaskTypes.md)**

### MethodName

 Gets or sets the name of a parameterless method of the object that returns the mask; when it returns a non-empty
string, that string is used instead of [Mask](OFT.Attributes.Editors.MaskAttribute.md#OFT_Attributes_Editors_MaskAttribute_Mask).

```
public string MethodName { get; set; }
```

#### Property Value

**string**
