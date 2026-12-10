<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.TrendLine.html, scaricata il 2026-11-12 -->

# Class TrendLine

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a trend line on a chart.

```
public class TrendLine
```

**Inheritance**

 object

 TrendLine

**Derived**

 [LineTillTouch](ATAS.Indicators.Drawing.LineTillTouch.md)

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

### TrendLine(int, decimal, int, decimal, Pen)

 Initializes a new instance of the [TrendLine](ATAS.Indicators.Drawing.TrendLine.md) class.

```
public TrendLine(int firstBar, decimal firstPrice, int secondBar, decimal secondPrice, Pen pen)
```

#### Parameters

**`firstBar` int**

 The index of the first bar.

**`firstPrice` decimal**

 The price value of the first point.

**`secondBar` int**

 The index of the second bar.

**`secondPrice` decimal**

 The price value of the second point.

**`pen` Pen**

 The pen used to draw the trend line.

## Properties

### FirstBar

 Gets or sets the index of the first bar.

```
public int FirstBar { get; set; }
```

#### Property Value

**int**

### FirstPrice

 Gets or sets the price value of the first point.

```
public decimal FirstPrice { get; set; }
```

#### Property Value

**decimal**

### IsRay

 Gets or sets a value indicating whether the trend line is displayed as a ray.

```
public bool IsRay { get; set; }
```

#### Property Value

**bool**

### Pen

 Gets or sets the pen used to draw the trend line.

```
public Pen Pen { get; set; }
```

#### Property Value

**Pen**

### SecondBar

 Gets or sets the index of the second bar.

```
public int SecondBar { get; set; }
```

#### Property Value

**int**

### SecondPrice

 Gets or sets the price value of the second point.

```
public decimal SecondPrice { get; set; }
```

#### Property Value

**decimal**
