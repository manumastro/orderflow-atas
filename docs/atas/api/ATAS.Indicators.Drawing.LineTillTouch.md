<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Drawing.LineTillTouch.html, scaricata il 2026-11-12 -->

# Class LineTillTouch

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Drawing](ATAS.Indicators.Drawing.md)

**Assembly**
ATAS.Indicators.dll

 Represents a trend line that extends until it is touched by the price.

```
public class LineTillTouch : TrendLine
```

**Inheritance**

 object

 [TrendLine](ATAS.Indicators.Drawing.TrendLine.md)

 LineTillTouch

**Inherited Members**

 [TrendLine.Pen](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_Pen)

 [TrendLine.FirstBar](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_FirstBar)

 [TrendLine.SecondBar](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_SecondBar)

 [TrendLine.FirstPrice](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_FirstPrice)

 [TrendLine.SecondPrice](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_SecondPrice)

 [TrendLine.IsRay](ATAS.Indicators.Drawing.TrendLine.md#ATAS_Indicators_Drawing_TrendLine_IsRay)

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

### LineTillTouch(int, decimal, Pen)

 Initializes a new instance of the [LineTillTouch](ATAS.Indicators.Drawing.LineTillTouch.md) class with a single point.

```
public LineTillTouch(int bar, decimal price, Pen pen)
```

#### Parameters

**`bar` int**

 The index of the bar.

**`price` decimal**

 The price value of the point.

**`pen` Pen**

 The pen used to draw the trend line.

### LineTillTouch(int, decimal, Pen, int)

 Initializes a new instance of the [LineTillTouch](ATAS.Indicators.Drawing.LineTillTouch.md) class with a fixed number of bars.

```
public LineTillTouch(int bar, decimal price, Pen pen, int fixedBarsCount)
```

#### Parameters

**`bar` int**

 The index of the bar.

**`price` decimal**

 The price value of the starting point.

**`pen` Pen**

 The pen used to draw the trend line.

**`fixedBarsCount` int**

 The fixed number of bars for the line.

## Properties

### Context

 Custom object context

```
public object Context { get; set; }
```

#### Property Value

**object**

### Finished

 Gets a value indicating whether the trend line has been finished (touched).

```
public bool Finished { get; }
```

#### Property Value

**bool**

## Methods

### CheckIfTouched(decimal, decimal, int, int)

 Checks if the trend line has been touched by the price within the specified high and low values.

```
public void CheckIfTouched(decimal high, decimal low, int bar, int lastBar)
```

#### Parameters

**`high` decimal**

 The highest price within the range to check.

**`low` decimal**

 The lowest price within the range to check.

**`bar` int**

 The current index of the bar.

**`lastBar` int**

 The index of the last bar.
