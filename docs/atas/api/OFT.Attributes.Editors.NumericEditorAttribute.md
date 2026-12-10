<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.NumericEditorAttribute.html, scaricata il 2026-11-12 -->

# Class NumericEditorAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Edits a numeric setting with a spin editor or a track bar, optionally limited to a range.

```
[AttributeUsage(AttributeTargets.Property)]
public class NumericEditorAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 NumericEditorAttribute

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

### NumericEditorAttribute()

 Initializes a spin editor without limits and with step 1.

```
public NumericEditorAttribute()
```

### NumericEditorAttribute(NumericEditorTypes, double)

 Initializes an editor of the given kind with a lower limit.

```
public NumericEditorAttribute(NumericEditorTypes editorType, double minValue)
```

#### Parameters

**`editorType` [NumericEditorTypes](OFT.Attributes.Editors.NumericEditorTypes.md)**

 The editor: a spin editor or a track bar.

**`minValue` double**

 The smallest value the editor accepts.

### NumericEditorAttribute(NumericEditorTypes, double, double)

 Initializes an editor of the given kind limited to a range.

```
public NumericEditorAttribute(NumericEditorTypes editorType, double minValue, double maxValue)
```

#### Parameters

**`editorType` [NumericEditorTypes](OFT.Attributes.Editors.NumericEditorTypes.md)**

 The editor: a spin editor or a track bar.

**`minValue` double**

 The smallest value the editor accepts.

**`maxValue` double**

 The largest value the editor accepts.

### NumericEditorAttribute(double)

 Initializes a spin editor with a lower limit.

```
public NumericEditorAttribute(double minValue)
```

#### Parameters

**`minValue` double**

 The smallest value the editor accepts.

### NumericEditorAttribute(double, double)

 Initializes a spin editor limited to a range.

```
public NumericEditorAttribute(double minValue, double maxValue)
```

#### Parameters

**`minValue` double**

 The smallest value the editor accepts.

**`maxValue` double**

 The largest value the editor accepts.

## Properties

### DisplayFormat

 Gets or sets the numeric mask the value is entered and shown with (for example `n2`); none by default.

```
public string DisplayFormat { get; set; }
```

#### Property Value

**string**

### EditorType

 Gets or sets the editor: a spin editor (default) or a track bar.

```
public NumericEditorTypes EditorType { get; set; }
```

#### Property Value

**[NumericEditorTypes](OFT.Attributes.Editors.NumericEditorTypes.md)**

### MaxValue

 Gets the largest value the editor accepts; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for no upper limit.

```
public double? MaxValue { get; }
```

#### Property Value

**double?**

### MinValue

 Gets the smallest value the editor accepts; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for no lower limit.

```
public double? MinValue { get; }
```

#### Property Value

**double?**

### Step

 Gets or sets the increment of the spin buttons and of the track bar; 1 by default.

```
public double Step { get; set; }
```

#### Property Value

**double**
