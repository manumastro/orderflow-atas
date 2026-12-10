<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.PostValueModeAttribute.html, scaricata il 2026-11-12 -->

# Class PostValueModeAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Sets when the value typed into the editor of a setting is applied, and how the text is selected on entry.

```
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class PostValueModeAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 PostValueModeAttribute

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

### PostValueModeAttribute()

 Initializes the attribute with [OnChanged](OFT.Attributes.Editors.PostValueModes.md#OFT_Attributes_Editors_PostValueModes_OnChanged).

```
public PostValueModeAttribute()
```

### PostValueModeAttribute(PostValueModes)

 Initializes the attribute with the given mode.

```
public PostValueModeAttribute(PostValueModes mode)
```

#### Parameters

**`mode` [PostValueModes](OFT.Attributes.Editors.PostValueModes.md)**

 When the value is applied.

## Properties

### DelayMilliseconds

 Gets or sets the pause after the last keystroke, in milliseconds, before the value is applied in
[Delayed](OFT.Attributes.Editors.PostValueModes.md#OFT_Attributes_Editors_PostValueModes_Delayed) mode.

```
public int DelayMilliseconds { get; set; }
```

#### Property Value

**int**

### Mode

 Gets when the value is applied.

```
public PostValueModes Mode { get; }
```

#### Property Value

**[PostValueModes](OFT.Attributes.Editors.PostValueModes.md)**

### SelectAllOnMode

 Gets or sets when the whole text of the editor is selected; on mouse up by default.

```
public SelectAllOnModes SelectAllOnMode { get; set; }
```

#### Property Value

**[SelectAllOnModes](OFT.Attributes.Editors.SelectAllOnModes.md)**
