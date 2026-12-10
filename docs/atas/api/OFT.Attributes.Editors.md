<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.html, scaricata il 2026-11-12 -->

# Namespace OFT.Attributes.Editors

### Classes

**[CheckEditorAttribute](OFT.Attributes.Editors.CheckEditorAttribute.md)**

 Check box editor for object

**[ComboBoxEditorAttribute](OFT.Attributes.Editors.ComboBoxEditorAttribute.md)**

 Edits a setting with a drop-down list. The items are given in the attribute or come from a collection type.

**[ContextActionAttribute](OFT.Attributes.Editors.ContextActionAttribute.md)**

 Adds a context menu item to the editor of a setting; choosing it calls a parameterless method of the object.

Not in ATAS 8.0.15 yet: available from the next version.

**[DataSeriesEditorAttribute](OFT.Attributes.Editors.DataSeriesEditorAttribute.md)**

 Selects the editor the settings window shows for a data series type: the platform's series classes
(value, candle, band, line) are marked with it.

**[IsExpandedAttribute](OFT.Attributes.Editors.IsExpandedAttribute.md)**

 Shows a setting that has nested settings expanded when the settings window opens.

**[MaskAttribute](OFT.Attributes.Editors.MaskAttribute.md)**

 Restricts the input of a text or numeric setting to a mask.

**[NumericEditorAttribute](OFT.Attributes.Editors.NumericEditorAttribute.md)**

 Edits a numeric setting with a spin editor or a track bar, optionally limited to a range.

**[PostValueModeAttribute](OFT.Attributes.Editors.PostValueModeAttribute.md)**

 Sets when the value typed into the editor of a setting is applied, and how the text is selected on entry.

**[SelectDirectoryEditorAttribute](OFT.Attributes.Editors.SelectDirectoryEditorAttribute.md)**

 Edits a string setting as a folder path with a button that opens a folder dialog.

**[SelectFileEditorAttribute](OFT.Attributes.Editors.SelectFileEditorAttribute.md)**

 Edits a string setting as a file path with a button that opens a file dialog.

**[SoundComboBoxEditorAttribute](OFT.Attributes.Editors.SoundComboBoxEditorAttribute.md)**

 Specialized ComboBox editor for internal application sounds.
Renders non-editable list with a Play button in item template.

**[TextEditorAttribute](OFT.Attributes.Editors.TextEditorAttribute.md)**

 Represents an attribute that provides additional metadata for controlling text editors.

### Enums

**[MaskTypes](OFT.Attributes.Editors.MaskTypes.md)**

 The kind of the input mask of [MaskAttribute](OFT.Attributes.Editors.MaskAttribute.md). ATAS X applies only the numeric and the date-time
kinds; with the others its editor has no mask.

**[NumericEditorTypes](OFT.Attributes.Editors.NumericEditorTypes.md)**

 The editor of a numeric setting ([NumericEditorAttribute](OFT.Attributes.Editors.NumericEditorAttribute.md)).

**[PostValueModes](OFT.Attributes.Editors.PostValueModes.md)**

 When the value typed into the editor of a setting is applied ([PostValueModeAttribute](OFT.Attributes.Editors.PostValueModeAttribute.md)).

**[SelectAllOnModes](OFT.Attributes.Editors.SelectAllOnModes.md)**

 When the whole text of the editor of a setting is selected ([SelectAllOnMode](OFT.Attributes.Editors.PostValueModeAttribute.md#OFT_Attributes_Editors_PostValueModeAttribute_SelectAllOnMode)).

**[SelectFileTypes](OFT.Attributes.Editors.SelectFileTypes.md)**

 The file dialog of [SelectFileEditorAttribute](OFT.Attributes.Editors.SelectFileEditorAttribute.md).
