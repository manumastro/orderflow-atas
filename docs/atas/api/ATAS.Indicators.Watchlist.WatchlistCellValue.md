<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Watchlist.WatchlistCellValue.html, scaricata il 2026-11-12 -->

# Class WatchlistCellValue

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Watchlist](ATAS.Indicators.Watchlist.md)

**Assembly**
ATAS.Indicators.dll

 The content of one Watchlist cell, published by a [WatchlistColumn](ATAS.Indicators.Watchlist.WatchlistColumn.md) through
[Value](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Value). The platform draws it like the built-in cells (font, row height, selection),
sorts the column by it and never calls the column while drawing or sorting.

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class WatchlistCellValue
```

**Inheritance**

 object

 WatchlistCellValue

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

 Immutable: publish a new instance to change the cell. A cell with a [SortKey](ATAS.Indicators.Watchlist.WatchlistCellValue.md#ATAS_Indicators_Watchlist_WatchlistCellValue_SortKey) is right-aligned like
the built-in numeric columns; a text-only cell is left-aligned.

## Constructors

### WatchlistCellValue(string, decimal?)

 Initializes a cell value.

```
public WatchlistCellValue(string text, decimal? sortKey = null)
```

#### Parameters

**`text` string**

 The text shown in the cell.

**`sortKey` decimal?**

 The number the column is sorted by; `null` sorts by `text`.

## Fields

### Empty

 An empty cell (sorted like a cell without data).

```
public static readonly WatchlistCellValue Empty
```

#### Field Value

**[WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md)**

## Properties

### BackgroundColor

 Cell background, or `null` for the row background. Not drawn while the row is selected.

```
public Color? BackgroundColor { get; init; }
```

#### Property Value

**Color?**

### SortKey

 The number the column is sorted by, or `null` to sort the cell by its [Text](ATAS.Indicators.Watchlist.WatchlistCellValue.md#ATAS_Indicators_Watchlist_WatchlistCellValue_Text). Cells with a
number come before text-only cells in ascending order.

```
public decimal? SortKey { get; }
```

#### Property Value

**decimal?**

### Text

 The text shown in the cell.

```
public string Text { get; }
```

#### Property Value

**string**

### TextColor

 Text color, or `null` for the regular text color of the Watchlist.

```
public Color? TextColor { get; init; }
```

#### Property Value

**Color?**

## Methods

### FromNumber(decimal, string?)

 A numeric cell: `value` formatted with `format` (current culture) and sorted by the value.

```
public static WatchlistCellValue FromNumber(decimal value, string? format = null)
```

#### Parameters

**`value` decimal**

**`format` string**

#### Returns

**[WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md)**

### ToString()

 Returns the text shown in the cell.

```
public override string ToString()
```

#### Returns

**string**

 The text.
