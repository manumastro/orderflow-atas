<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.LevelSettings.html, scaricata il 2026-11-12 -->

# Class LevelSettings

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

 Added in ATAS 8.0.15.

```
public class LevelSettings : NotifiableObject
```

**Inheritance**

 object

 [NotifiableObject](ATAS.Indicators.Technical.NotifiableObject.md)

 LevelSettings

**Inherited Members**

 [NotifiableObject.SetField(ref T, T, string)](ATAS.Indicators.Technical.NotifiableObject.md#ATAS_Indicators_Technical_NotifiableObject_SetField__1___0____0_System_String_)

 [NotifiableObject.OnPropertyChanged(string)](ATAS.Indicators.Technical.NotifiableObject.md#ATAS_Indicators_Technical_NotifiableObject_OnPropertyChanged_System_String_)

 [NotifiableObject.PropertyChanged](ATAS.Indicators.Technical.NotifiableObject.md#ATAS_Indicators_Technical_NotifiableObject_PropertyChanged)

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

### LevelSettings(bool, Color, int, LineDashStyle, bool, LabelPosition, LineType, Color?)

```
public LevelSettings(bool enabled = false, Color color = default, int width = 1, LineDashStyle lineStyle = LineDashStyle.Solid, bool showPrice = true, LabelPosition labelPosition = LabelPosition.Bar, LineType lineType = LineType.Bar, Color? textColor = null)
```

#### Parameters

**`enabled` bool**

**`color` Color**

**`width` int**

**`lineStyle` [LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

**`showPrice` bool**

**`labelPosition` [LabelPosition](ATAS.Indicators.Technical.LabelPosition.md)**

**`lineType` [LineType](ATAS.Indicators.Technical.LineType.md)**

**`textColor` Color?**

## Properties

### Color

```
[Display(ResourceType = typeof(Strings), Name = "Color")]
public Color Color { get; set; }
```

#### Property Value

**Color**

### Enabled

```
[Display(ResourceType = typeof(Strings), Name = "Enabled")]
public bool Enabled { get; set; }
```

#### Property Value

**bool**

### LabelPosition

```
[Display(ResourceType = typeof(Strings), Name = "Label")]
public LabelPosition LabelPosition { get; set; }
```

#### Property Value

**[LabelPosition](ATAS.Indicators.Technical.LabelPosition.md)**

### LineStyle

```
[Display(ResourceType = typeof(Strings), Name = "LineStyle")]
public LineDashStyle LineStyle { get; set; }
```

#### Property Value

**[LineDashStyle](OFT.Rendering.Settings.LineDashStyle.md)**

### LineType

```
[Display(ResourceType = typeof(Strings), Name = "Line")]
public LineType LineType { get; set; }
```

#### Property Value

**[LineType](ATAS.Indicators.Technical.LineType.md)**

### RenderPen

```
[Browsable(false)]
public RenderPen RenderPen { get; }
```

#### Property Value

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

### ShowPrice

```
[Display(ResourceType = typeof(Strings), Name = "ShowPrice")]
public bool ShowPrice { get; set; }
```

#### Property Value

**bool**

### TextColor

 Color of the level label on the chart (`dOpen`, `dHigh`, ...) and of the level badge
in the heatmap. [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) means "Auto": the label contrasts with the chart
background, the badge with the level color. The price on the price scale ignores it and
always contrasts with the level color. Templates and workspaces saved before the setting
existed carry no value, so they read as Auto.

Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(ResourceType = typeof(Strings), Name = "TextColor", Description = "OhlcPlusTextColorDescription")]
public Color? TextColor { get; set; }
```

#### Property Value

**Color?**

### Width

```
[Display(ResourceType = typeof(Strings), Name = "Width")]
[Range(1, 10)]
public int Width { get; set; }
```

#### Property Value

**int**
