<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.RedrawArg.html, scaricata il 2026-11-12 -->

# Class RedrawArg

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents the arguments for requesting a redraw of a chart.

```
public class RedrawArg
```

**Inheritance**

 object

 RedrawArg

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

### RedrawArg(Rectangle)

 Initializes a new instance of the [RedrawArg](ATAS.Indicators.RedrawArg.md) class with the specified redraw region.

```
public RedrawArg(Rectangle redrawRegion)
```

#### Parameters

**`redrawRegion` Rectangle**

 The region to redraw on the chart.

## Properties

### ForceRedraw

 Gets or sets a value indicating whether the chart should be redrawn with user-interacted settings of frames per second (FPS).
Should be used only if it is really needed, otherwise it could lead to performance issues.

```
public bool ForceRedraw { get; set; }
```

#### Property Value

**bool**

### RedrawRegion

 Gets or sets the region to redraw on the chart.

```
public Rectangle RedrawRegion { get; set; }
```

#### Property Value

**Rectangle**
