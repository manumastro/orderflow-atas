<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.EconomicEventImportance.html, scaricata il 2026-11-12 -->

# Enum EconomicEventImportance

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 Market impact of an economic event. EODHD does not expose importance, so the NewsAggregator
server derives it from the `(country, type)` pair and delivers it with each event.

Added in ATAS 8.0.15.

```
public enum EconomicEventImportance
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Skip = 0`**

 Not worth displaying at all (holidays and similar non-events). The server filters such
events out, so delivered events never carry this value.

**`Low = 1`**

 Low expected market impact.

**`Medium = 2`**

 Medium expected market impact.

**`High = 3`**

 High expected market impact.
