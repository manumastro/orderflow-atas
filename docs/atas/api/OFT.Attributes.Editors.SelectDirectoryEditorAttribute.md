<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.SelectDirectoryEditorAttribute.html, scaricata il 2026-11-12 -->

# Class SelectDirectoryEditorAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Edits a string setting as a folder path with a button that opens a folder dialog.

```
[AttributeUsage(AttributeTargets.Property)]
public class SelectDirectoryEditorAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 SelectDirectoryEditorAttribute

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

### SelectDirectoryEditorAttribute()

 Initializes the editor.

```
public SelectDirectoryEditorAttribute()
```

### SelectDirectoryEditorAttribute(SpecialFolder)

 Initializes an editor whose dialog opens in a system folder.

```
public SelectDirectoryEditorAttribute(Environment.SpecialFolder initialSpecialFolder)
```

#### Parameters

**`initialSpecialFolder` Environment.SpecialFolder**

 The system folder the dialog opens in.

## Properties

### InitialSpecialFolder

 Gets the system folder the dialog opens in, when set through the constructor.

```
public Environment.SpecialFolder? InitialSpecialFolder { get; }
```

#### Property Value

**Environment.SpecialFolder?**

### IsTextEditable

 Gets or sets a value indicating whether the path can also be typed; [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

```
public bool IsTextEditable { get; set; }
```

#### Property Value

**bool**

### ShowNewFolderButton

 Gets or sets a value indicating whether the dialog offers to create a new folder.

```
public bool ShowNewFolderButton { get; set; }
```

#### Property Value

**bool**
