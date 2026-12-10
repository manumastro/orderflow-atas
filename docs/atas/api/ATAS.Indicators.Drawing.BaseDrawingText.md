<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.BaseDrawingText.html, scaricata il 2026-11-12 -->

# Class BaseDrawingText

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a base class for drawing text on a chart.

```
public class BaseDrawingText
```

**Inheritance**

 object

 BaseDrawingText

**Derived**

 [DrawingText](ATAS.Indicators.Drawing.DrawingText.md)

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

### BaseDrawingText()

```
public BaseDrawingText()
```

## Properties

### AutoSize

 Gets or sets a value indicating whether the text size is automatically adjusted.

```
public bool AutoSize { get; set; }
```

#### Property Value

**bool**

### Bar

 Gets or sets the index of the bar where the text is displayed.

```
public int Bar { get; set; }
```

#### Property Value

**int**

### FillColor

 Gets or sets the fill color of the text.

```
public Color FillColor { get; set; }
```

#### Property Value

**Color**

### FontSize

 Gets or sets the font size of the text.

```
public float FontSize { get; set; }
```

#### Property Value

**float**

### IsAbovePrice

 Gets or sets a value indicating whether the text is displayed above the price.

```
public bool IsAbovePrice { get; set; }
```

#### Property Value

**bool**

### Outlinecolor

 Gets or sets the color of the outline of the text.

```
public Color Outlinecolor { get; set; }
```

#### Property Value

**Color**

### Tag

 Gets or sets a tag associated with the text.

```
public string Tag { get; set; }
```

#### Property Value

**string**

### Text

 Gets or sets the text to be displayed.

```
public string Text { get; set; }
```

#### Property Value

**string**

### TextFont

 Gets or sets the font used for the text.

```
public Font TextFont { get; set; }
```

#### Property Value

**Font**

### Textcolor

 Gets or sets the color of the text.

```
public Color Textcolor { get; set; }
```

#### Property Value

**Color**

### XOffset

 Gets or sets the X-axis offset of the text.

```
public int XOffset { get; set; }
```

#### Property Value

**int**

### YOffset

 Gets or sets the Y-axis offset of the text.

```
public int YOffset { get; set; }
```

#### Property Value

**int**

## Methods

### ToString()

 Returns a string representation of the object.

```
public override string ToString()
```

#### Returns

**string**

 A string representation of the object.
