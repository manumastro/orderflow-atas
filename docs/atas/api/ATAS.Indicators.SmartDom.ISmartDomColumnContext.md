<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.SmartDom.ISmartDomColumnContext.html, scaricata il 2026-11-12 -->

# Interface ISmartDomColumnContext

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[SmartDom](ATAS.Indicators.SmartDom.md)

**Assembly**
ATAS.Indicators.dll

 Read-only view of the SmartDOM a [SmartDomColumn](ATAS.Indicators.SmartDom.SmartDomColumn.md) is shown in: the instrument, the order book,
the visible price range and the drawing resources. Available through [Context](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_Context)
from [OnInitialize()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnInitialize) on. The members may be read from any column callback.

Not in ATAS 8.0.15 yet: available from the next version.

```
public interface ISmartDomColumnContext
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

### BackgroundColor

 Background color of the SmartDOM.

```
Color BackgroundColor { get; }
```

#### Property Value

**Color**

### BestAsk

 Best ask (price and volume), or `null` while unknown.

```
MarketDataArg? BestAsk { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### BestBid

 Best bid (price and volume), or `null` while unknown.

```
MarketDataArg? BestBid { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### BoldFont

 Bold variant of [Font](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_Font).

```
RenderFont BoldFont { get; }
```

#### Property Value

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

### CumulativeAsks

 Total volume of the ask levels shown in the SmartDOM.

```
decimal CumulativeAsks { get; }
```

#### Property Value

**decimal**

### CumulativeBids

 Total volume of the bid levels shown in the SmartDOM.

```
decimal CumulativeBids { get; }
```

#### Property Value

**decimal**

### Font

 Font of the cell texts selected by the user for the SmartDOM.

```
RenderFont Font { get; }
```

#### Property Value

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

### HeaderBackgroundColor

 Background color of the column headers.

```
Color HeaderBackgroundColor { get; }
```

#### Property Value

**Color**

### HeaderFont

 Font of the column headers.

```
RenderFont HeaderFont { get; }
```

#### Property Value

**[RenderFont](OFT.Rendering.Tools.RenderFont.md)**

### HeaderTextColor

 Text color of the column headers.

```
Color HeaderTextColor { get; }
```

#### Property Value

**Color**

### HighOfDay

 High of the current day.

```
decimal HighOfDay { get; }
```

#### Property Value

**decimal**

### Instrument

 The instrument the SmartDOM displays — the one whose order book, trades and prices the column receives — or
`null` while none is selected. For cross-trading and synthetic instruments this is the displayed (data)
instrument, not the one orders are sent to. [TimeZone](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZone) /
[TimeZoneOffset](ATAS.Indicators.IInstrumentInfo.md#ATAS_Indicators_IInstrumentInfo_TimeZoneOffset) are the time zone set for the instrument in the platform, as chart
indicators of the instrument get them (0 for an instrument the platform does not know, e.g. a synthetic one).

```
IInstrumentInfo? Instrument { get; }
```

#### Property Value

**[IInstrumentInfo](ATAS.Indicators.IInstrumentInfo.md)**

### LastTrade

 The last trade, or `null` while there were no trades.

```
MarketDataArg? LastTrade { get; }
```

#### Property Value

**[MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### LowOfDay

 Low of the current day.

```
decimal LowOfDay { get; }
```

#### Property Value

**decimal**

### MaxAskVolume

 Largest volume of an ask level shown in the SmartDOM.

```
decimal MaxAskVolume { get; }
```

#### Property Value

**decimal**

### MaxBidVolume

 Largest volume of a bid level shown in the SmartDOM.

```
decimal MaxBidVolume { get; }
```

#### Property Value

**decimal**

### RowHeight

 Row height in pixels.

```
int RowHeight { get; }
```

#### Property Value

**int**

### RowPriceStep

 Price distance between two neighbouring rows ([TickSize](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_TickSize) × [Scale](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md#ATAS_Indicators_SmartDom_ISmartDomColumnContext_Scale)).

```
decimal RowPriceStep { get; }
```

#### Property Value

**decimal**

### Scale

 Number of ticks combined into one price row.

```
int Scale { get; }
```

#### Property Value

**int**

### TextFormat

 Text alignment of the cell texts selected by the user for the SmartDOM.

```
RenderStringFormat TextFormat { get; }
```

#### Property Value

**[RenderStringFormat](OFT.Rendering.Tools.RenderStringFormat.md)**

### TickSize

 Minimum price step of the displayed instrument.

```
decimal TickSize { get; }
```

#### Property Value

**decimal**

### VisibleHigh

 Price of the topmost row of the last drawn frame.

```
decimal VisibleHigh { get; }
```

#### Property Value

**decimal**

### VisibleLow

 Price of the bottom row of the last drawn frame.

```
decimal VisibleLow { get; }
```

#### Property Value

**decimal**

## Methods

### FormatPrice(decimal)

 Formats a price the way the SmartDOM shows prices of the instrument.

```
string FormatPrice(decimal price)
```

#### Parameters

**`price` decimal**

#### Returns

**string**

### FormatVolume(decimal)

 Formats a volume the way the SmartDOM shows volumes (user's volume format, K/M shortening).

```
string FormatVolume(decimal volume)
```

#### Parameters

**`volume` decimal**

#### Returns

**string**

### GetAskVolume(decimal)

 Volume of the ask level shown in the row of `price`; 0 if there is none.

```
decimal GetAskVolume(decimal price)
```

#### Parameters

**`price` decimal**

#### Returns

**decimal**

### GetBidVolume(decimal)

 Volume of the bid level shown in the row of `price`; 0 if there is none.

```
decimal GetBidVolume(decimal price)
```

#### Parameters

**`price` decimal**

#### Returns

**decimal**

### GetDepth(bool)

 Snapshot of the bid (`isAsk` = false) or ask levels of the order book.

```
IReadOnlyList GetDepth(bool isAsk)
```

#### Parameters

**`isAsk` bool**

#### Returns

**IReadOnlyList**

### GetPrice(int)

 Price of the row at the Y coordinate `y`.

```
decimal GetPrice(int y)
```

#### Parameters

**`y` int**

#### Returns

**decimal**

### GetY(decimal)

 Top Y coordinate of the row of `price` in the last drawn frame, or `null` if the row is not visible.

```
int? GetY(decimal price)
```

#### Parameters

**`price` decimal**

#### Returns

**int?**

### Redraw()

 Asks the SmartDOM to draw a new frame.

```
void Redraw()
```
