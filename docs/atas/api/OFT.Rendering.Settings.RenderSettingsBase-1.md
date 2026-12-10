<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Settings.RenderSettingsBase-1.html, scaricata il 2026-11-12 -->

# Class RenderSettingsBase

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Settings](OFT.Rendering.Settings.md)

**Assembly**
OFT.Rendering.dll

 Base class for rendering settings.

```
public abstract class RenderSettingsBase where TRender : class
```

#### Type Parameters

**`TRender`**

 The type of the render object.

**Inheritance**

 object

 RenderSettingsBase<TRender>

**Derived**

 [BrushSettings](OFT.Rendering.Settings.BrushSettings.md)

 [FontSetting](OFT.Rendering.Settings.FontSetting.md)

 [PenSettings](OFT.Rendering.Settings.PenSettings.md)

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

### RenderSettingsBase()

 Initializes a new instance of the [RenderSettingsBase](OFT.Rendering.Settings.RenderSettingsBase-1.md) class.

```
protected RenderSettingsBase()
```

## Properties

### RenderObject

 Gets the render object associated with the settings.

```
[Browsable(false)]
public TRender RenderObject { get; }
```

#### Property Value

**TRender**

## Methods

### Clone()

 Creates a new settings object with the same property values. The copy builds its own render object.

```
public abstract object Clone()
```

#### Returns

**object**

 The copy.

### CreateDefaultRenderObject()

 Creates the default render object.

```
protected abstract TRender CreateDefaultRenderObject()
```

#### Returns

**TRender**

 The default render object.

### GenerateRenderObject()

 Generates the render object based on the current settings.

```
protected abstract TRender GenerateRenderObject()
```

#### Returns

**TRender**

 The generated render object.

### RaisePropertyChanged(string?)

 Raises the [PropertyChanged](OFT.Rendering.Settings.RenderSettingsBase-1.md#OFT_Rendering_Settings_RenderSettingsBase_1_PropertyChanged) event for a specific property.

Added in ATAS 8.0.15.

```
protected virtual void RaisePropertyChanged(string? propertyName = null)
```

#### Parameters

**`propertyName` string**

 The name of the property that changed.

### SetProperty(ref TProperty, TProperty, string?, Action?)

 Sets a property value and raises the [PropertyChanged](OFT.Rendering.Settings.RenderSettingsBase-1.md#OFT_Rendering_Settings_RenderSettingsBase_1_PropertyChanged) event if the value changes.

Added in ATAS 8.0.15.

```
protected void SetProperty(ref TProperty store, TProperty value, string? propertyName = null, Action? onChanged = null)
```

#### Parameters

**`store` TProperty**

 Reference to the storage field for the property.

**`value` TProperty**

 The new value of the property.

**`propertyName` string**

 The name of the property.

**`onChanged` Action**

 Optional action to be executed when the property value changes.

#### Type Parameters

**`TProperty`**

 The type of the property.

## Events

### PropertyChanged

 Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
