<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MarketDataSubscriptionTypes.html, scaricata il 2026-11-12 -->

# Enum MarketDataSubscriptionTypes

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Kinds of live market data an [IMarketDataSubscription](ATAS.Indicators.IMarketDataSubscription.md) delivers.

Added in ATAS 8.0.15.

```
[Flags]
public enum MarketDataSubscriptionTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Trades = 1`**

 Trades, delivered through [NewTrades](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_NewTrades).

**`BestBidAsk = 2`**

 Best bid and ask, delivered through [BestBidAskChanged](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_BestBidAskChanged).

**`MarketDepth = 4`**

 The order book, delivered through [MarketDepthsChanged](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_MarketDepthsChanged)
and [GetMarketDepthSnapshot()](ATAS.Indicators.IMarketDataSubscription.md#ATAS_Indicators_IMarketDataSubscription_GetMarketDepthSnapshot).
