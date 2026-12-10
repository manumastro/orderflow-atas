<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.PriceSelectionValue.html, scaricata il 2026-11-12 -->

# Class PriceSelectionValue

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a class for defining price level selection in clusters and bars. Using in [PriceSelectionDataSeries](ATAS.Indicators.PriceSelectionDataSeries.md).

```
public class PriceSelectionValue
```

**Inheritance**

 object

 PriceSelectionValue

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

### PriceSelectionValue(decimal)

 Constructor for creating a price selection with a given price.

```
public PriceSelectionValue(decimal price)
```

#### Parameters

**`price` decimal**

 The price to set as both minimum and maximum.

## Properties

### BarLocation

 Horizontal location of the graphic object within the bar, in percent from left to right.
A [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) value keeps the object centered in the bar.

Not in ATAS 8.0.15 yet: available from the next version.

```
public decimal? BarLocation { get; set; }
```

#### Property Value

**decimal?**

### Context

 Context object associated with the price selection.

```
public object Context { get; set; }
```

#### Property Value

**object**

### DrawValue

 Draw value inside object

```
public bool DrawValue { get; set; }
```

#### Property Value

**bool**

### HeightFactor

 Height Factor (obsolete).

```
[Obsolete]
public decimal HeightFactor { get; set; }
```

#### Property Value

**decimal**

### MaximumPrice

 Maximum price of the selection.

```
public decimal MaximumPrice { get; set; }
```

#### Property Value

**decimal**

### MinimumPrice

 Minimum price of the selection.

```
public decimal MinimumPrice { get; set; }
```

#### Property Value

**decimal**

### ObjectColor

 Color of the graphic objects.

```
public Color ObjectColor { get; set; }
```

#### Property Value

**Color**

### ObjectsTransparency

 Transparency of objects filling.

```
public int ObjectsTransparency { get; set; }
```

#### Property Value

**int**

### PriceSelectionColor

 Color of the price selection. Use alpha channel for transparency.

```
public Color PriceSelectionColor { get; set; }
```

#### Property Value

**Color**

### RenderCurrency

 Currency code of [RenderMoney](ATAS.Indicators.PriceSelectionValue.md#ATAS_Indicators_PriceSelectionValue_RenderMoney) (USD, EUR, USDT...).

Not in ATAS 8.0.15 yet: available from the next version.

```
public string? RenderCurrency { get; set; }
```

#### Property Value

**string**

### RenderMoney

 Money value drawn inside the object instead of [RenderValue](ATAS.Indicators.PriceSelectionValue.md#ATAS_Indicators_PriceSelectionValue_RenderValue), with the sign of [RenderCurrency](ATAS.Indicators.PriceSelectionValue.md#ATAS_Indicators_PriceSelectionValue_RenderCurrency).
[RenderValue](ATAS.Indicators.PriceSelectionValue.md#ATAS_Indicators_PriceSelectionValue_RenderValue) stays the traded volume the object stands for.

Not in ATAS 8.0.15 yet: available from the next version.

```
public decimal? RenderMoney { get; set; }
```

#### Property Value

**decimal?**

### RenderValue

 Render value inside object

```
public decimal? RenderValue { get; set; }
```

#### Property Value

**decimal?**

### SelectionSide

 Selection type.

```
public SelectionType SelectionSide { get; set; }
```

#### Property Value

**[SelectionType](ATAS.Indicators.SelectionType.md)**

### Size

 Graphic objects size.

```
public int Size { get; set; }
```

#### Property Value

**int**

### TextColor

 Color of the value text drawn inside the object. If not set, a contrasting color
(black or white) is derived from the effective objects color.

Not in ATAS 8.0.15 yet: available from the next version.

```
public Color? TextColor { get; set; }
```

#### Property Value

**Color?**

### Tooltip

 Tooltip associated with the selection.

```
public string Tooltip { get; set; }
```

#### Property Value

**string**

### VisualObject

 Visual object type.

```
public ObjectType VisualObject { get; set; }
```

#### Property Value

**[ObjectType](ATAS.Indicators.ObjectType.md)**

## Methods

### GetBorderPen()

 Gets the render pen for the border of the graphic objects.

```
public RenderPen GetBorderPen()
```

#### Returns

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

 The render pen for the border of the graphic objects.

### GetObjectsColor()

 Gets the current graphic objects color.

```
public Color GetObjectsColor()
```

#### Returns

**Color**

 The current graphic objects color.

### GetPriceSelectionColor()

 Gets the current price selection color.

```
public Color GetPriceSelectionColor()
```

#### Returns

**Color**

 The current price selection color.

### GetTextColor(Color)

 Gets the color of the value text drawn inside the object: the explicitly set [TextColor](ATAS.Indicators.PriceSelectionValue.md#ATAS_Indicators_PriceSelectionValue_TextColor),
or a contrasting color (black or white) derived from the effective objects color over the given chart background.

Not in ATAS 8.0.15 yet: available from the next version.

```
public Color GetTextColor(Color chartBackground)
```

#### Parameters

**`chartBackground` Color**

 Chart background color the object is drawn over.

#### Returns

**Color**

 The color of the value text.
