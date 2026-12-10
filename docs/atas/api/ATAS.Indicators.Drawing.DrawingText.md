<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.DrawingText.html, scaricata il 2026-11-12 -->

# Class DrawingText

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a class for drawing text on a chart with additional alignment options.

```
public class DrawingText : BaseDrawingText
```

**Inheritance**

 object

 [BaseDrawingText](ATAS.Indicators.Drawing.BaseDrawingText.md)

 DrawingText

**Inherited Members**

 [BaseDrawingText.ToString()](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_ToString)

 [BaseDrawingText.XOffset](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_XOffset)

 [BaseDrawingText.Tag](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_Tag)

 [BaseDrawingText.Text](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_Text)

 [BaseDrawingText.Bar](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_Bar)

 [BaseDrawingText.YOffset](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_YOffset)

 [BaseDrawingText.IsAbovePrice](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_IsAbovePrice)

 [BaseDrawingText.Textcolor](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_Textcolor)

 [BaseDrawingText.Outlinecolor](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_Outlinecolor)

 [BaseDrawingText.FillColor](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_FillColor)

 [BaseDrawingText.AutoSize](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_AutoSize)

 [BaseDrawingText.FontSize](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_FontSize)

 [BaseDrawingText.TextFont](ATAS.Indicators.Drawing.BaseDrawingText.md#ATAS_Indicators_Drawing_BaseDrawingText_TextFont)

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

### DrawingText(decimal)

 Initializes a new instance of the [DrawingText](ATAS.Indicators.Drawing.DrawingText.md) class with the specified tick size.

```
public DrawingText(decimal tickSize)
```

#### Parameters

**`tickSize` decimal**

 The tick size used for calculations.

## Properties

### Align

 Gets or sets the text alignment.

```
public DrawingText.TextAlign Align { get; set; }
```

#### Property Value

**[DrawingText](ATAS.Indicators.Drawing.DrawingText.md).[TextAlign](ATAS.Indicators.Drawing.DrawingText.TextAlign.md)**

### Price

 Gets or sets the price value associated with the text.

```
[Obsolete]
public int Price { get; set; }
```

#### Property Value

**int**

### TextPrice

 Gets or sets the price value associated with the text (in decimal).

```
public decimal TextPrice { get; set; }
```

#### Property Value

**decimal**

### TickSize

 Gets the tick size value used for calculations.

```
public decimal TickSize { get; }
```

#### Property Value

**decimal**
