<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.HorizontalLine.html, scaricata il 2026-11-12 -->

# Class HorizontalLine

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a horizontal line on a chart.

```
public class HorizontalLine
```

**Inheritance**

 object

 HorizontalLine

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

### HorizontalLine()

```
public HorizontalLine()
```

## Properties

### Color

 Gets or sets the color of the horizontal line.

```
public Color Color { get; set; }
```

#### Property Value

**Color**

### Price

 Gets or sets the price level of the horizontal line.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Style

 Gets or sets the dash style of the horizontal line.

```
public DashStyle Style { get; set; }
```

#### Property Value

**DashStyle**

### Width

 Gets or sets the width of the horizontal line.

```
public int Width { get; set; }
```

#### Property Value

**int**
