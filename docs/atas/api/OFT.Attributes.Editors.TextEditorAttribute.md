<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.TextEditorAttribute.html, scaricata il 2026-11-12 -->

# Class TextEditorAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Represents an attribute that provides additional metadata for controlling text editors.

```
[AttributeUsage(AttributeTargets.Property|AttributeTargets.Field)]
public class TextEditorAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 TextEditorAttribute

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

### TextEditorAttribute(bool, int)

 Initializes a new instance of the [TextEditorAttribute](OFT.Attributes.Editors.TextEditorAttribute.md) class with the specified settings.

```
public TextEditorAttribute(bool isMultiline, int maxHeight = 50)
```

#### Parameters

**`isMultiline` bool**

 A value indicating whether the text editor allows multiline input.

**`maxHeight` int**

 The maximum height of the text editor, in lines. It must be at least 10 lines.

## Properties

### IsMultiline

 Gets a value indicating whether the text editor allows multiline input.

```
public bool IsMultiline { get; }
```

#### Property Value

**bool**

### MaxHeight

 Gets the maximum height of the text editor, in lines.

```
public int MaxHeight { get; }
```

#### Property Value

**int**
