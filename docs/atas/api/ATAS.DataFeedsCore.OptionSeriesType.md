<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.OptionSeriesType.html, scaricata il 2026-11-12 -->

# Enum OptionSeriesType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Kind of an option series by its expiration schedule.

Added in ATAS 8.0.15.

```
public enum OptionSeriesType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[Display(ResourceType = typeof(Strings), Name = "OptionsBoardSeriesTypeRegular")]
Regular = 0`**

 Regular (quarterly) options.

**`[Display(ResourceType = typeof(Strings), Name = "OptionsBoardSeriesTypeWeekly")]
Weekly = 1`**

 Weekly options.

**`[Display(ResourceType = typeof(Strings), Name = "OptionsBoardSeriesTypeEndOfMonth")]
EndOfMonth = 2`**

 End of month options.
