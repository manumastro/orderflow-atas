<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Exceptions.html, scaricata il 2026-11-12 -->

# Namespace ATAS.DataFeedsCore.Exceptions

### Classes

**[ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)**

 The counterparty refused the connection for a reason a retry cannot fix (see [ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)).
Raised through `OnConnectionError`, it makes the base connector stop the reconnection timer on the platform
and report the error to the user instead of retrying. It is a fatal connection error for the unattended server
hosts: they keep reconnecting and, once the error reaches them, restart the process as they do for any fatal one.

Added in ATAS 8.0.15.

**[ConnectorNotConnectedException](ATAS.DataFeedsCore.Exceptions.ConnectorNotConnectedException.md)**

 Thrown, or reported as an order error, when a connector operation requires a connection that is not established.

**[FatalConnectionErrorEcxeption](ATAS.DataFeedsCore.Exceptions.FatalConnectionErrorEcxeption.md)**

 Connection error after which the connector cannot continue the session, e.g. the server is unreachable or stops sending data.
Raised through the connector error event; unattended hosts restart on it.

**[MarketDataStreamEndedException](ATAS.DataFeedsCore.Exceptions.MarketDataStreamEndedException.md)**

 A connector that streamed a security's market data can no longer stream it while its connection stays up: the source
refused or dropped that one contract (an unknown symbol, a contract limit, a subscription the feed ended). Raised with
[SubscribeMarketDataResult](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_SubscribeMarketDataResult) for that security, it tells the platform's trading core that the
connector is no longer a market data source of the security's instruments, so another connector that streams them takes
over - the core's failover of a connector that went away, for one contract - and the platform tells the user (PLAT-5182:
the SBE connector of the ATAS servers raises it for a security the server refuses). A failed subscription of any other
kind keeps its meaning (the core ignores it).

Not in ATAS 8.0.15 yet: available from the next version.
