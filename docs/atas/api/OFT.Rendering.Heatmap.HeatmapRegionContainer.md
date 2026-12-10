<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Heatmap.HeatmapRegionContainer.html, scaricata il 2026-11-12 -->

# Class HeatmapRegionContainer

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Heatmap](OFT.Rendering.Heatmap.md)

**Assembly**
OFT.Rendering.dll

 Levels of a rectangular area of a bar-indexed heatmap: read from a heatmap by [GetVolumes(HeatmapRectangle)](OFT.Rendering.Heatmap.HeatmapControl.md#OFT_Rendering_Heatmap_HeatmapControl_GetVolumes_OFT_Rendering_Heatmap_HeatmapRectangle_)
or written to one by [AddRegion(HeatmapRegionContainer)](OFT.Rendering.Heatmap.HeatmapControl.md#OFT_Rendering_Heatmap_HeatmapControl_AddRegion_OFT_Rendering_Heatmap_HeatmapRegionContainer_).

```
public class HeatmapRegionContainer
```

**Inheritance**

 object

 HeatmapRegionContainer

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

### HeatmapRegionContainer(HeatmapRectangle, HeatmapLevel[,], decimal)

 Creates a container over existing levels.

```
public HeatmapRegionContainer(HeatmapRectangle coordinates, HeatmapLevel[,] levels, decimal priceLevel)
```

#### Parameters

**`coordinates` [HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

 Bars and prices of the area.

**`levels` [HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)[,]**

 The levels, laid out as described for [Array](OFT.Rendering.Heatmap.HeatmapRegionContainer.md#OFT_Rendering_Heatmap_HeatmapRegionContainer_Array); the array is used as is.

**`priceLevel` decimal**

 Price step between adjacent rows.

#### Exceptions

**ArgumentNullException**

 `levels` is null.

**ArgumentOutOfRangeException**

 `priceLevel` is not positive.

## Properties

### Array

 The levels, indexed as `[bar - Coordinates.StartBar, row]`; row 0 is the highest price and the last row
is [LowPrice](OFT.Rendering.Heatmap.HeatmapRectangle.md#OFT_Rendering_Heatmap_HeatmapRectangle_LowPrice). The array is not copied.

```
public HeatmapLevel[,] Array { get; }
```

#### Property Value

**[HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)[,]**

### Coordinates

 Bars and prices of the area.

```
public HeatmapRectangle Coordinates { get; }
```

#### Property Value

**[HeatmapRectangle](OFT.Rendering.Heatmap.HeatmapRectangle.md)**

### this[int, decimal]

 Gets the level of a bar at a price.

```
public HeatmapLevel this[int bar, decimal price] { get; }
```

#### Parameters

**`bar` int**

 Bar index.

**`price` decimal**

 Price; it is mapped to a row by its distance from [LowPrice](OFT.Rendering.Heatmap.HeatmapRectangle.md#OFT_Rendering_Heatmap_HeatmapRectangle_LowPrice), truncated to whole price steps.

#### Property Value

**[HeatmapLevel](OFT.Rendering.Heatmap.HeatmapLevel.md)**

#### Exceptions

**IndexOutOfRangeException**

 The bar or the price is outside the area.
