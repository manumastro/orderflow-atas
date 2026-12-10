<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.EconomicEventComparisonExtensions.html, scaricata il 2026-11-12 -->

# Class EconomicEventComparisonExtensions

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 Conversions of [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md) to the text codes used by the news server
and in [Comparison](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Comparison).

Added in ATAS 8.0.15.

```
public static class EconomicEventComparisonExtensions
```

**Inheritance**

 object

 EconomicEventComparisonExtensions

## Methods

### ToWire(EconomicEventComparison)

 Converts the comparison kind to its text code.

```
public static string ToWire(this EconomicEventComparison value)
```

#### Parameters

**`value` [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)**

 The comparison kind.

#### Returns

**string**

 `mom`, `qoq` or `yoy`.

#### Exceptions

**ArgumentOutOfRangeException**

 `value` is not a defined [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md) value.

### ToWire(EconomicEventComparison?)

 Converts an optional comparison kind to its text code.

```
public static string? ToWire(this EconomicEventComparison? value)
```

#### Parameters

**`value` [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md)?**

 The comparison kind, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Returns

**string**

 `mom`, `qoq` or `yoy`; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when `value` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

#### Exceptions

**ArgumentOutOfRangeException**

 `value` is not a defined [EconomicEventComparison](ATAS.Indicators.News.EconomicEventComparison.md) value.
