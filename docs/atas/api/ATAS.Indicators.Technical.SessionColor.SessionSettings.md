<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.SessionColor.SessionSettings.html, scaricata il 2026-11-12 -->

# Class SessionColor.SessionSettings

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

 Added in ATAS 8.0.15.

```
public sealed class SessionColor.SessionSettings : NotifyPropertyChangedBase
```

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 SessionColor.SessionSettings

**Inherited Members**

 [NotifyPropertyChangedBase.PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged)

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

### SessionSettings()

```
public SessionSettings()
```

## Properties

### AreaColor

```
[Display(ResourceType = typeof(Strings), Name = "AreaColor", GroupName = "Settings", Description = "AreaColorDescription", Order = 30)]
public Color AreaColor { get; set; }
```

#### Property Value

**Color**

### CloseAlertFilter

```
[Display(ResourceType = typeof(Strings), Name = "ClosingSession", GroupName = "Alerts", Description = "CloseSessionAlertFilterDescription", Order = 20)]
[SoundComboBoxEditor]
public FilterString CloseAlertFilter { get; set; }
```

#### Property Value

**[FilterString](ATAS.Indicators.FilterString.md)**

### EndTime

```
[Display(ResourceType = typeof(Strings), Name = "EndTime", GroupName = "Settings", Description = "EndTimeDescription", Order = 50)]
public TimeSpan EndTime { get; set; }
```

#### Property Value

**TimeSpan**

### FitToPriceRange

```
[Display(ResourceType = typeof(Strings), Name = "FitToPriceRange", GroupName = "Settings", Description = "FitToPriceRangeDescription", Order = 25)]
public bool FitToPriceRange { get; set; }
```

#### Property Value

**bool**

### LabelColor

```
[Display(ResourceType = typeof(Strings), Name = "Color", GroupName = "TextSettings", Description = "LabelTextColorDescription", Order = 28)]
public Color LabelColor { get; set; }
```

#### Property Value

**Color**

### LabelFont

```
[Display(ResourceType = typeof(Strings), Name = "Font", GroupName = "TextSettings", Description = "FontSettingDescription", Order = 27)]
public FontSetting LabelFont { get; set; }
```

#### Property Value

**[FontSetting](OFT.Rendering.Settings.FontSetting.md)**

### LabelText

```
[Display(ResourceType = typeof(Strings), Name = "Text", GroupName = "TextSettings", Description = "LabelTextDescription", Order = 26)]
public string LabelText { get; set; }
```

#### Property Value

**string**

### OpenAlertFilter

```
[Display(ResourceType = typeof(Strings), Name = "OpenSession", GroupName = "Alerts", Description = "OpenSessionAlertFilterDescription", Order = 10)]
[SoundComboBoxEditor]
public FilterString OpenAlertFilter { get; set; }
```

#### Property Value

**[FilterString](ATAS.Indicators.FilterString.md)**

### ShowArea

```
[Display(ResourceType = typeof(Strings), Name = "ShowArea", GroupName = "Settings", Description = "FillAreaDescription", Order = 20)]
public bool ShowArea { get; set; }
```

#### Property Value

**bool**

### StartTime

```
[Display(ResourceType = typeof(Strings), Name = "StartTime", GroupName = "Settings", Description = "StartTimeDescription", Order = 40)]
public TimeSpan StartTime { get; set; }
```

#### Property Value

**TimeSpan**

## Methods

### ToString()

```
public override string ToString()
```

#### Returns

**string**
