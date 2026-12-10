<!-- Fonte: https://docs.atas.net/md/en/chart-indicators/market-data/mbo.md, scaricata il 2026-11-12 -->

# MBO (market by orders)

Market-by-order data, the individual orders of the order book, is available only when the connector and the data
feed of the instrument provide it, and the user's tariff may restrict it.

1. Subscribe with [SubscribeMarketByOrderData](../../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_SubscribeMarketByOrderData_);
   the returned `Task` completes when the subscription is active.
2. [MarketByOrders](../../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_MarketByOrders) is then the snapshot of the current orders,
   a collection of [MarketByOrder](../../../api/ATAS.DataFeedsCore.MarketByOrder.md).
3. Override [OnMarketByOrdersChanged(values)](../../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_OnMarketByOrdersChanged_) to
   receive the changed orders in real time.
4. [GetMarketByOrdersCache](../../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetMarketByOrdersCache_) and
   [GetMarketByOrdersWithTradesCache](../../../api/ATAS.Indicators.ExtendedIndicator.md#ATAS_Indicators_ExtendedIndicator_GetMarketByOrdersWithTradesCache_)
   return caches that keep the updates received during a time window.

A [MarketByOrder](../../../api/ATAS.DataFeedsCore.MarketByOrder.md):

| Property | Meaning |
|---|---|
| [Security](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Security) | The instrument |
| [Time](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Time) | The time of the entry |
| [SourceTimeNs](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_SourceTimeNs) | The exchange time in nanoseconds since the Unix epoch (UTC); 0 if the feed does not provide it |
| [Type](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Type) | [Snapshot](../../../api/ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md#ATAS_DataFeedsCore_MarketByOrderUpdateTypes_Snapshot) (from the cache, not from the live stream), [New](../../../api/ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md#ATAS_DataFeedsCore_MarketByOrderUpdateTypes_New), [Change](../../../api/ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md#ATAS_DataFeedsCore_MarketByOrderUpdateTypes_Change) or [Delete](../../../api/ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md#ATAS_DataFeedsCore_MarketByOrderUpdateTypes_Delete) |
| [Side](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Side) | [Bid](../../../api/ATAS.DataFeedsCore.MarketDataType.md#ATAS_DataFeedsCore_MarketDataType_Bid) (a buy order) or [Ask](../../../api/ATAS.DataFeedsCore.MarketDataType.md#ATAS_DataFeedsCore_MarketDataType_Ask) (a sell order) |
| [Priority](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Priority) | The position of the order in the queue of the matching engine |
| [ExchangeOrderId](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ExchangeOrderId) | The exchange id of the order |
| [Price](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Price), [Volume](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Volume) | The price and the volume |
| [Reason](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Reason) | Why the order changed (cancelled, executed, ...); [Unknown](../../../api/ATAS.DataFeedsCore.MarketByOrderReason.md#ATAS_DataFeedsCore_MarketByOrderReason_Unknown) if the feed does not state it |
| [Flags](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_Flags) | Batch boundaries (the beginning and the end of a snapshot) for feeds that deliver updates in atomic batches |
| [ReceivedTime](../../../api/ATAS.DataFeedsCore.MarketByOrder.md#ATAS_DataFeedsCore_MarketByOrder_ReceivedTime) | The UTC time the platform received the entry |

With MBO data a trade delivered to `OnNewTrade` carries `ExchangeOrderId` and `AggressorExchangeOrderId`: the ids of
the resting and the aggressing order.

```csharp
using System.Collections.Generic;

using ATAS.DataFeedsCore;
using ATAS.Indicators;
using Utils.Common.Logging;

namespace ATAS.Docs.Samples.ChartIndicators.MarketData;

public class MboDataIndicator : Indicator
{
    protected override async void OnInitialize()
    {
        // The task completes when the subscription is active; MarketByOrders is the snapshot
        await SubscribeMarketByOrderData();

        ProcessMarketByOrders(MarketByOrders);
    }

    protected override void OnMarketByOrdersChanged(IEnumerable<MarketByOrder> values)
    {
        this.LogInfo("new MBO data");

        ProcessMarketByOrders(values);
    }

    protected override void OnNewTrade(MarketDataArg trade)
    {
        // With MBO data a trade carries the ids of the orders it was matched with
        this.LogInfo($"ExchangeOrderId: {trade.ExchangeOrderId}, AggressorExchangeOrderId: {trade.AggressorExchangeOrderId}");
    }

    protected override void OnCalculate(int bar, decimal value)
    {
    }

    private void ProcessMarketByOrders(IEnumerable<MarketByOrder> marketByOrders)
    {
        foreach (var marketByOrder in marketByOrders)
            this.LogInfo("{0}", marketByOrder);
    }
}
```
