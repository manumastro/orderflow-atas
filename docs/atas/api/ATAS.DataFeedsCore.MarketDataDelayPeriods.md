<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MarketDataDelayPeriods.html, scaricata il 2026-11-12 -->

# Enum MarketDataDelayPeriods

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Delay of the market data provided by a feed; a delayed feed is taken into account when connector latency is measured.

```
public enum MarketDataDelayPeriods
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Realtime = 0`**

 Real-time data.

**`Delayed15M = 1`**

 Data delayed by 15 minutes.
