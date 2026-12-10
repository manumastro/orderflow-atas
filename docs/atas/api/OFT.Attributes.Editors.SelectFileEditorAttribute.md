<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.SelectFileEditorAttribute.html, scaricata il 2026-11-12 -->

# Class SelectFileEditorAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Edits a string setting as a file path with a button that opens a file dialog.

```
[AttributeUsage(AttributeTargets.Property)]
public class SelectFileEditorAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 SelectFileEditorAttribute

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

### SelectFileEditorAttribute()

 Initializes an editor for opening any file.

```
public SelectFileEditorAttribute()
```

### SelectFileEditorAttribute(SpecialFolder)

 Initializes an editor whose dialog opens in a system folder.

```
public SelectFileEditorAttribute(Environment.SpecialFolder initialSpecialFolder)
```

#### Parameters

**`initialSpecialFolder` Environment.SpecialFolder**

 The system folder the dialog opens in.

## Properties

### Filter

 Gets or sets the file type filter of the dialog, for example `Text files|.txt|All files|.*`; all files by
default.

```
public string Filter { get; set; }
```

#### Property Value

**string**

### InitialFolder

 Gets or sets the folder the dialog opens in.

```
public string InitialFolder { get; set; }
```

#### Property Value

**string**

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

### Multiselect

 Gets or sets a value indicating whether several files can be selected in the dialog.

```
public bool Multiselect { get; set; }
```

#### Property Value

**bool**

### SelectFileType

 Gets or sets the dialog: open a file (default) or save a file.

```
public SelectFileTypes SelectFileType { get; set; }
```

#### Property Value

**[SelectFileTypes](OFT.Attributes.Editors.SelectFileTypes.md)**
