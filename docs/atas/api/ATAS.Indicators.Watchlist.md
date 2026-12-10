<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Watchlist.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators.Watchlist

### Classes

**[WatchlistCellValue](ATAS.Indicators.Watchlist.WatchlistCellValue.md)**

 The content of one Watchlist cell, published by a [WatchlistColumn](ATAS.Indicators.Watchlist.WatchlistColumn.md) through
[Value](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Value). The platform draws it like the built-in cells (font, row height, selection),
sorts the column by it and never calls the column while drawing or sorting.

Not in ATAS 8.0.15 yet: available from the next version.

**[WatchlistColumn](ATAS.Indicators.Watchlist.WatchlistColumn.md)**

 Base class of a Watchlist column written in a custom assembly. Derive from it, mark the class with
[WatchlistColumnAttribute](ATAS.Indicators.Watchlist.WatchlistColumnAttribute.md) and give it a public parameterless constructor. The column computes the
cell of one instrument: the platform creates one instance per Watchlist row, attaches it to the row's
instrument, feeds it the instrument data and shows what the column publishes in [Value](ATAS.Indicators.Watchlist.WatchlistColumn.md#ATAS_Indicators_Watchlist_WatchlistColumn_Value).

Not in ATAS 8.0.15 yet: available from the next version.

**[WatchlistColumnAttribute](ATAS.Indicators.Watchlist.WatchlistColumnAttribute.md)**

 Marks a class derived from [WatchlistColumn](ATAS.Indicators.Watchlist.WatchlistColumn.md) as a Watchlist column and supplies its discovery
metadata. The platform lists only columns that carry this attribute.

Not in ATAS 8.0.15 yet: available from the next version.
