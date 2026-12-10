<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.HorizontalChannel.html, scaricata il 2026-11-12 -->

# Class HorizontalChannel

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a horizontal line on a chart.

```
public class HorizontalChannel
```

**Inheritance**

 object

 HorizontalChannel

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

### HorizontalChannel()

```
public HorizontalChannel()
```

## Properties

### Background

 Gets or sets the color of background.

```
public Color Background { get; set; }
```

#### Property Value

**Color**

### EnableMiddleLine

 Gets or sets drawing of middle horizontal line.

```
public bool EnableMiddleLine { get; set; }
```

#### Property Value

**bool**

### FirstPrice

 Gets or sets the top price level of the horizontal channel.

```
public required decimal FirstPrice { get; set; }
```

#### Property Value

**decimal**

### MiddlePen

 Gets or sets the style of middle horizontal line.

```
public RenderPen MiddlePen { get; set; }
```

#### Property Value

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

### Pen

 Gets or sets the style of the borderlines.

```
public required RenderPen Pen { get; set; }
```

#### Property Value

**[RenderPen](OFT.Rendering.Tools.RenderPen.md)**

### SecondPrice

 Gets or sets the bottom price level of the horizontal channel.

```
public required decimal SecondPrice { get; set; }
```

#### Property Value

**decimal**
