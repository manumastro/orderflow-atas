<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IChartCoordinatesManager.html, scaricata il 2026-11-12 -->

# Interface IChartCoordinatesManager

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for managing chart coordinates and scaling.

```
public interface IChartCoordinatesManager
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

## Methods

### ChangeRowsHeight(decimal)

 Changes the height of the chart rows to a new specified height.

```
[Obsolete("Use UpdateChartYScaleOnMouseMove")]
void ChangeRowsHeight(decimal newHeight)
```

#### Parameters

**`newHeight` decimal**

 The new height to set for the chart rows.

### EnableAutoScale()

 Enables auto-scaling for the chart to fit the data within the view.

```
void EnableAutoScale()
```

### EndScaling()

 Ends the active Y-axis scaling gesture.

Added in ATAS 8.0.15.

```
void EndScaling()
```

### MoveChartUpAndDown(int)

 Moves the entire chart up or down by a specified offset.

```
void MoveChartUpAndDown(int offset)
```

#### Parameters

**`offset` int**

 The vertical offset to move the chart. Positive values move up; negative values move down.

### ScrollPrice(int)

 Scrolls the chart vertically by a specified number of ticks.

```
void ScrollPrice(int ticksCount)
```

#### Parameters

**`ticksCount` int**

 The number of ticks to scroll. Positive values scroll up; negative values scroll down.

### StartScaling(int)

 Starts a Y-axis scaling gesture and stores the initial range.

Added in ATAS 8.0.15.

```
void StartScaling(int mouseY)
```

#### Parameters

**`mouseY` int**

 The initial mouse Y-coordinate.

### UpdateChartYScaleOnMouseMove(int, int)

 Changes the Y-axis scale of the chart on mouse move

```
void UpdateChartYScaleOnMouseMove(int previousMouseY, int newMouseY)
```

#### Parameters

**`previousMouseY` int**

**`newMouseY` int**

### UpdateChartYScaleOnMouseWheel(int)

 Changes the Y-axis scale of the chart on mouse wheel

```
void UpdateChartYScaleOnMouseWheel(int delta)
```

#### Parameters

**`delta` int**
