<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IMouseLocationInfo.html, scaricata il 2026-11-12 -->

# Interface IMouseLocationInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for providing information about the mouse location within the chart.

```
public interface IMouseLocationInfo
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### BarBelowMouse

 Gets the bar number below the mouse cursor in the chart.

```
int BarBelowMouse { get; }
```

#### Property Value

**int**

### IsMouseLeave

 Gets or sets a value indicating whether the mouse has left the chart area.

```
bool IsMouseLeave { get; set; }
```

#### Property Value

**bool**

### IsMovingChartUsingMouse

 Gets or sets a value indicating whether the chart is being moved using the mouse.

```
bool IsMovingChartUsingMouse { get; set; }
```

#### Property Value

**bool**

### LastPosition

 Gets the last position of the mouse cursor within the chart.

```
Point LastPosition { get; }
```

#### Property Value

**Point**

### PriceBelowMouse

 Gets the price value below the mouse cursor in the chart.

```
decimal PriceBelowMouse { get; }
```

#### Property Value

**decimal**
