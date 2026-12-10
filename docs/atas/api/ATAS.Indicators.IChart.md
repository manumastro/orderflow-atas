<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IChart.html, scaricata il 2026-11-12 -->

# Interface IChart

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface for a chart containing various chart-related information and methods.

```
public interface IChart : IContainer
```

**Inherited Members**

 [IContainer.Region](ATAS.Indicators.IContainer.md#ATAS_Indicators_IContainer_Region)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.GetTimeFrameTypeChartPeriod(IChart)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetTimeFrameTypeChartPeriod_ATAS_Indicators_IChart_)

 [Extensions.GetXByBar(IChart, int, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetXByBar_ATAS_Indicators_IChart_System_Int32_System_Boolean_)

 [Extensions.GetYByPrice(IChart, decimal, bool)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_GetYByPrice_ATAS_Indicators_IChart_System_Decimal_System_Boolean_)

 [Extensions.IsKeyPressed(IChart, Key)](ATAS.Indicators.Extensions.md#ATAS_Indicators_Extensions_IsKeyPressed_ATAS_Indicators_IChart_System_Windows_Input_Key_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### ChartContainer

 Gets the container representing the full area of the chart.

```
IContainer ChartContainer { get; }
```

#### Property Value

**[IContainer](ATAS.Indicators.IContainer.md)**

### ChartType

 Gets the type of the chart.

```
string ChartType { get; }
```

#### Property Value

**string**

### ChartVisualMode

 Gets or sets the visual mode of the chart.

```
ChartVisualModes ChartVisualMode { get; set; }
```

#### Property Value

**[ChartVisualModes](ATAS.Indicators.ChartVisualModes.md)**

### ColorsStore

 Gets the chart colors store providing various chart-related colors.

```
IChartColorsStore ColorsStore { get; }
```

#### Property Value

**[IChartColorsStore](ATAS.Indicators.IChartColorsStore.md)**

### CoordinatesManager

 Gets the chart coordinates manager responsible for managing chart coordinates and scaling.

```
IChartCoordinatesManager CoordinatesManager { get; }
```

#### Property Value

**[IChartCoordinatesManager](ATAS.Indicators.IChartCoordinatesManager.md)**

### DpiX

 Gets the X-coordinate dots per inch (DPI) value of the chart.

```
decimal DpiX { get; }
```

#### Property Value

**decimal**

### DpiY

 Gets the Y-coordinate dots per inch (DPI) value of the chart.

```
decimal DpiY { get; }
```

#### Property Value

**decimal**

### DrawingObjectsListInfo

 Gets the list of drawing objects present in the chart.

```
IDrawingObjectsListInfo DrawingObjectsListInfo { get; }
```

#### Property Value

**[IDrawingObjectsListInfo](ATAS.Indicators.IDrawingObjectsListInfo.md)**

### FootprintColorScheme

 Gets or sets footprint color scheme.

```
FootprintColorSchemes FootprintColorScheme { get; set; }
```

#### Property Value

**[FootprintColorSchemes](ATAS.Indicators.FootprintColorSchemes.md)**

### FootprintContentMode

 Gets or sets footprint content mode.

```
FootprintContentModes FootprintContentMode { get; set; }
```

#### Property Value

**[FootprintContentModes](ATAS.Indicators.FootprintContentModes.md)**

### FootprintVisualMode

 Gets or sets footprint visual mode.

```
FootprintVisualModes FootprintVisualMode { get; set; }
```

#### Property Value

**[FootprintVisualModes](ATAS.Indicators.FootprintVisualModes.md)**

### HidePriceAxis

 Shows or hides price axis of the chart

```
bool HidePriceAxis { get; set; }
```

#### Property Value

**bool**

### IndicatorsListHorizontalOffset

 Gets or sets horizontal offset of indicators list

```
int IndicatorsListHorizontalOffset { get; set; }
```

#### Property Value

**int**

### IndicatorsListVerticalOffset

 Gets or sets vertical offset of indicators list

```
int IndicatorsListVerticalOffset { get; set; }
```

#### Property Value

**int**

### KeyboardInfo

 Gets the information about the keyboard within the chart.

```
IKeyboardInfo KeyboardInfo { get; }
```

#### Property Value

**[IKeyboardInfo](ATAS.Indicators.IKeyboardInfo.md)**

### MouseLocationInfo

 Gets the information about the mouse location within the chart.

```
IMouseLocationInfo MouseLocationInfo { get; }
```

#### Property Value

**[IMouseLocationInfo](ATAS.Indicators.IMouseLocationInfo.md)**

### PriceAxisFont

 Gets the font of the chart price axis.

```
RenderFont PriceAxisFont { get; }
```

#### Property Value

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

### PriceChartContainer

 Gets the container representing the area of the chart without the axis.

```
IChartContainer PriceChartContainer { get; }
```

#### Property Value

**[IChartContainer](ATAS.Indicators.IChartContainer.md)**

### StatusLineHorizontalOffset

 Gets or sets status line horizontal offset

```
int StatusLineHorizontalOffset { get; set; }
```

#### Property Value

**int**

### StringFormat

 Gets the string format used within the chart.

```
string StringFormat { get; }
```

#### Property Value

**string**

### TimeFrame

 Gets the time frame of the chart. If a time-frame has several parameters, they are separated by a slash (/).

```
string TimeFrame { get; }
```

#### Property Value

**string**

### TradingSessionDescriptions

 Get the available trading sessions.

```
IEnumerable TradingSessionDescriptions { get; }
```

#### Property Value

**IEnumerable**

## Methods

### GetPriceString(decimal)

 Gets the string representation of specified price

```
string GetPriceString(decimal value)
```

#### Parameters

**`value` decimal**

#### Returns

**string**

### TryGetMinimizedVolumeString(decimal)

 Tries to get the string representation of the minimized volume for the specified value.

```
string TryGetMinimizedVolumeString(decimal value)
```

#### Parameters

**`value` decimal**

 The volume value to get the minimized string representation for.

#### Returns

**string**

 The minimized string representation of the volume.

### TryGetMinimizedVolumeString(decimal, decimal)

 Tries to get the string representation of the minimized volume for the specified value. If instrument is in USD, price is used to convert volume to USD.

```
string TryGetMinimizedVolumeString(decimal value, decimal price)
```

#### Parameters

**`value` decimal**

 The volume value to get the minimized string representation for.

**`price` decimal**

 The price used to convert the volume to USD.

#### Returns

**string**

 The minimized string representation of the volume.
