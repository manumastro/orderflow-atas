<!-- Fonte: https://docs.atas.net/api/OFT.Core.ConnectorFeatures.html, scaricata il 2026-11-12 -->

# Enum ConnectorFeatures

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 What a connection supports, reported by [Features](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Features). Third-party connectors are
market data only: they report [MarketData](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_MarketData), because trading through them is not supported.

```
[Flags]
public enum ConnectorFeatures
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No features.

**`MarketData = 1`**

 The connection provides market data.

**`Executions = 2`**

 The connection trades (orders, portfolios, positions). Trading-only: not supported for third-party connectors.

**`StopOrders = 4`**

 The broker accepts server-side stop and stop-limit orders. Without this flag a connection with
[Executions](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_Executions) gets them emulated locally, and the user accepts that before the connection is added.
Ignored without [Executions](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_Executions).

**`OcoOrders = 8`**

 The broker supports server-side OCO (one cancels other) orders. Without this flag a connection with
[Executions](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_Executions) gets them emulated locally, and the user accepts that before the connection is added.
Ignored without [Executions](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_Executions).
