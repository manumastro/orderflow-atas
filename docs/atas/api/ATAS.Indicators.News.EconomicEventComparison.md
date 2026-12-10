<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.EconomicEventComparison.html, scaricata il 2026-11-12 -->

# Enum EconomicEventComparison

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 Comparison basis of an economic indicator value, used to filter economic events in [INewsProvider](ATAS.Indicators.News.INewsProvider.md).
Corresponds to the text values of [Comparison](ATAS.Indicators.News.EconomicEvent.md#ATAS_Indicators_News_EconomicEvent_Comparison).

Added in ATAS 8.0.15.

```
public enum EconomicEventComparison
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [EconomicEventComparisonExtensions.ToWire(EconomicEventComparison)](ATAS.Indicators.News.EconomicEventComparisonExtensions.md#ATAS_Indicators_News_EconomicEventComparisonExtensions_ToWire_ATAS_Indicators_News_EconomicEventComparison_)

## Fields

**`MonthOverMonth = 0`**

 Change compared with the previous month (`mom`).

**`QuarterOverQuarter = 1`**

 Change compared with the previous quarter (`qoq`).

**`YearOverYear = 2`**

 Change compared with the same period a year earlier (`yoy`).
