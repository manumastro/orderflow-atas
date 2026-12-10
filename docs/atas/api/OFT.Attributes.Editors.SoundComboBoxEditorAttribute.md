<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.SoundComboBoxEditorAttribute.html, scaricata il 2026-11-12 -->

# Class SoundComboBoxEditorAttribute

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 Specialized ComboBox editor for internal application sounds.
Renders non-editable list with a Play button in item template.

```
[AttributeUsage(AttributeTargets.Property)]
public sealed class SoundComboBoxEditorAttribute : ComboBoxEditorAttribute
```

**Inheritance**

 object

 Attribute

 [ComboBoxEditorAttribute](OFT.Attributes.Editors.ComboBoxEditorAttribute.md)

 SoundComboBoxEditorAttribute

**Inherited Members**

 [ComboBoxEditorAttribute.GetItemsSource(object)](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_GetItemsSource_System_Object_)

 [ComboBoxEditorAttribute.DisplayMember](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_DisplayMember)

 [ComboBoxEditorAttribute.ValueMember](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_ValueMember)

 [ComboBoxEditorAttribute.ItemsSource](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_ItemsSource)

 [ComboBoxEditorAttribute.IsTextEditable](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_IsTextEditable)

 [ComboBoxEditorAttribute.AutoComplete](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_AutoComplete)

 [ComboBoxEditorAttribute.SelectItemWithNullValue](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_SelectItemWithNullValue)

 [ComboBoxEditorAttribute.ReloadItemsSourceOnConditionChange](OFT.Attributes.Editors.ComboBoxEditorAttribute.md#OFT_Attributes_Editors_ComboBoxEditorAttribute_ReloadItemsSourceOnConditionChange)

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

### SoundComboBoxEditorAttribute()

 Create sound combo editor. ItemsSource will be supplied by editor behavior.

```
public SoundComboBoxEditorAttribute()
```

### SoundComboBoxEditorAttribute(Type)

 Create sound combo editor with custom source type.

Added in ATAS 8.0.15.

```
public SoundComboBoxEditorAttribute(Type itemsSource)
```

#### Parameters

**`itemsSource` Type**
