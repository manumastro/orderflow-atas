<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.html, scaricata il 2026-11-12 -->

# Namespace ATAS.DataFeedsCore

### Classes

**[AsyncConnectorMessage](ATAS.DataFeedsCore.AsyncConnectorMessage.md)**

 Service message for passing continuations to the connector thread

**[AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md)**

 Connector base that allows to use `await` to switch to the connector queue thread

This connector implements its own SynchronizationContext that allows to call
await that will return to the connector thread. This works only if call is made
from the connector queue thread

To move to the connector thread in the first place just call:

```
await SwitchToConnectorThreadAsync();
```

This class seals the OnProcess method.

**[AsyncConnector.AsyncAwaiterFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterFacade.md)**

 Facade for `SynchronizationContextAwaiter` to allow explicit call of `SwitchToConnectorThreadAsync()`

**[AsyncConnector.AsyncAwaiterQueueFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterQueueFacade.md)**

 Facade for `SynchronizationContextQueueAwaiter` to allow explicit call of `ForceToConnectorThreadAsync()`

**[AsyncConnector.ConnectorSynchronizationContext](ATAS.DataFeedsCore.AsyncConnector-2.ConnectorSynchronizationContext.md)**

 Custom synchronization context to forward await continuations to the connector queue

**[BaseConnector](ATAS.DataFeedsCore.BaseConnector-3.md)**

 [BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md) with
[ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md) as the position manager type: the base class of most connectors.

**[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md)**

 The base class of a connector. It implements the connection lifecycle of [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)
(connect, automatic reconnection, connect and disconnect timeouts), keeps the securities, portfolios, positions,
orders and own trades, counts the market data subscriptions and restores them after a reconnect, and tracks the
order actions until the broker answers them.

A derived connector implements the transport in the `On...` methods: [OnConnect()](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnConnect) (or
[OnConnectAsync()](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnConnectAsync)) reports the outcome with [OnConnected()](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnConnected) or [OnDisconnected()](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnDisconnected);
the market data, search and order requests go to the broker in `OnSubscribeMarketData`,
`OnSearchSecurities`, [OnRegisterOrder(Order)](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnRegisterOrder_ATAS_DataFeedsCore_Order_) and [OnCancelOrder(Order, long)](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnCancelOrder_ATAS_DataFeedsCore_Order_System_Int64_). The data received is
queued with [Enqueue(TMessage)](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_Enqueue__0_), handled in [OnProcess(TMessage)](ATAS.DataFeedsCore.BaseConnector-4.md#ATAS_DataFeedsCore_BaseConnector_4_OnProcess__0_) on the connector's queue thread and
reported with the `Process...` and `Raise...` methods, which update the entities and raise the events.

**[BaseMarketDataOnlyConnectorSettings](ATAS.DataFeedsCore.BaseMarketDataOnlyConnectorSettings-2.md)**

 Base settings of a connector that supports market-data-only connections. While the user has not entered a custom connection name,
the name follows the settings, for example `Bybit Only Market Data`.

Added in ATAS 8.0.15.

**[BaseMessageQueue](ATAS.DataFeedsCore.BaseMessageQueue-2.md)**

 A queue processed by its own thread.

The queue runs in sessions: [Start(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Start_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__) begins one (the first connector of a shared queue), [Stop(IDataFeedConnector)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_Stop_ATAS_DataFeedsCore_IDataFeedConnector_)
ends it (the last connector). An item belongs to the session it was queued in: the items still queued when the
session ends are dropped - also when the next session has already begun (a connect issued right after a disconnect)
and the thread of the stopped session goes on to serve it. A message or an action queued while no session runs waits
for the next session (unless a thread of the stopped queue is still alive and drops it); a continuation
([EnqueueContinuation(IDataFeedConnector, Action)](ATAS.DataFeedsCore.BaseMessageQueue-2.md#ATAS_DataFeedsCore_BaseMessageQueue_2_EnqueueContinuation_ATAS_DataFeedsCore_IDataFeedConnector_System_Action_)) queued after a session ended is dropped, it never runs in a later session.

**[ConnectionRefusalExtensions](ATAS.DataFeedsCore.ConnectionRefusalExtensions.md)**

 Helpers that find a [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md) in a connection error.

```
 Added in ATAS 8.0.15.

```

**[ConnectionStateEventArgs](ATAS.DataFeedsCore.ConnectionStateEventArgs.md)**

 Arguments of a change of the connection state of a connector.

**[DailyNote](ATAS.DataFeedsCore.DailyNote.md)**

 Note the user wrote for a day in the trading journal calendar.

```
 Added in ATAS 8.0.15.

```

**[Exchange](ATAS.DataFeedsCore.Exchange.md)**

 Exchange with its time zone and weekly trading sessions; used to convert data feed times
and to find session, week and month boundaries.

**[Extensions](ATAS.DataFeedsCore.Extensions.md)**

 Helper extension methods for orders, positions, securities, trades, connectors and price/money formatting.

**[HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md)**

 Represents a historical trade record.

**[MarketByOrder](ATAS.DataFeedsCore.MarketByOrder.md)**

 Market by Order (MBO) describes an order-based data feed that provides the ability to view individual
queue position, full depth of book and the size of individual orders at each price level.

**[MarketDepth](ATAS.DataFeedsCore.MarketDepth.md)**

 Represents a market depth entry.

**[MboAnalyticsDataStatus](ATAS.DataFeedsCore.MboAnalyticsDataStatus.md)**

 Runtime state of Market-By-Order data reaching MBO analytics.

Added in ATAS 8.0.15.

**[MboAnnotatedTrade](ATAS.DataFeedsCore.MboAnnotatedTrade.md)**

 Trade fill enriched with MBO-derived classification and matching-event metadata.

Added in ATAS 8.0.15.

**[MboHiddenDetectEvidence](ATAS.DataFeedsCore.MboHiddenDetectEvidence.md)**

 Data behind one hidden-volume detection of an iceberg order.

Added in ATAS 8.0.15.

**[MboIcebergOrderEvent](ATAS.DataFeedsCore.MboIcebergOrderEvent.md)**

 Order book update of an iceberg order.

Added in ATAS 8.0.15.

**[MboIcebergRecord](ATAS.DataFeedsCore.MboIcebergRecord.md)**

 Current iceberg state for one exchange order.

Added in ATAS 8.0.15.

**[MboIcebergTrade](ATAS.DataFeedsCore.MboIcebergTrade.md)**

 Fill of an iceberg order, either passive or as the aggressor.

Added in ATAS 8.0.15.

**[MboOrderEvent](ATAS.DataFeedsCore.MboOrderEvent.md)**

 Normalized Market-By-Order update consumed and stored by MBO analytics.

Added in ATAS 8.0.15.

**[MboPriorityRefreshEvidence](ATAS.DataFeedsCore.MboPriorityRefreshEvidence.md)**

 Data behind one queue priority change of an iceberg order.

Added in ATAS 8.0.15.

**[MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 Represents a trade entity in the system.

**[News](ATAS.DataFeedsCore.News.md)**

 Text message sent to the user by a connector or the trading server; raised through the connector news event.

**[OptionRequestGuard](ATAS.DataFeedsCore.OptionRequestGuard.md)**

 Connector-level limit on option requests that come past the budgeted options API.

The options API (`OptionsSubscriptionService` behind `IOptionsDataProvider` and the Options Board,
PLAT-5011) budgets its own subscriptions and lookups per connector and marks its connector calls with
[EnterBudgetedScope()](ATAS.DataFeedsCore.OptionRequestGuard.md#ATAS_DataFeedsCore_OptionRequestGuard_EnterBudgetedScope). Everything else that reaches a connector for options - a chart or DOM opened
on an option, or a third-party indicator that took the connector itself instead of the provider - is a
direct caller. Direct callers get a small allowance meant for a person opening option charts, not for a
program walking a whole option chain: at most [MaxDirectOptions](ATAS.DataFeedsCore.OptionRequestGuard.md#ATAS_DataFeedsCore_OptionRequestGuard_MaxDirectOptions) options held at once (an option
shared with the options API counts too), a token bucket for the subscribe requests they send to the broker (a
subscription restored after a reconnect costs a token too) and one for series/chain lookups. A request over the
allowance is refused locally and never reaches the broker. The unattended server hosts
([ReconnectOnFirstConnect](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_ReconnectOnFirstConnect)) are our own infrastructure; the base connector does
not consult the guard for them.

The holdings are counted per origin and per subscription type, mirroring the connector's subscription
counter: the budgeted and the direct holders of one option are tracked apart, so a direct caller cannot ride
on a subscription of the options API and keep it after the API released it. The connector serialises the
guard with its own counter (see `BaseConnector`); the guard's own lock only protects its state.

Background: on 2026-09-28 Rithmic blocked clients of 8.0.15.271 that ran an indicator subscribing ~4 000
option strikes straight through the connector, around the budget of the options API, and re-subscribing all
of them after every reconnect.

The scope is a guard against bugs, not a security boundary: indicators run in-process with full trust.

Added in ATAS 8.0.15.

**[Order](ATAS.DataFeedsCore.Order.md)**

 Represents an order for trading on a financial exchange.

**[OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

 Represents additional options for an order.

**[Playbook](ATAS.DataFeedsCore.Playbook.md)**

 Playbook of the trading journal: a named trading setup that own trades can be tagged with.

```
 Added in ATAS 8.0.15.

```

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

 Represents a portfolio entity with various properties related to account balance, Profit and Loss (PnL), permissions, trading options, and more.

**[PortfolioBrokerInfo](ATAS.DataFeedsCore.PortfolioBrokerInfo.md)**

 Broker attribution of a portfolio as reported by the connector. The values are kept raw, without any
normalization: telemetry maps them to canonical broker names on the server side (PLAT-4619).

Not in ATAS 8.0.15 yet: available from the next version.

**[PortfolioChange](ATAS.DataFeedsCore.PortfolioChange.md)**

 Balance or leverage change of a portfolio on the ATAS trading server, stored in the portfolio change history.

**[PortfolioGroup](ATAS.DataFeedsCore.PortfolioGroup.md)**

 Represents a portfolio group used in the application.

**[PortfolioViewer](ATAS.DataFeedsCore.PortfolioViewer.md)**

 Represents a portfolio viewer used in the application.

**[Position](ATAS.DataFeedsCore.Position.md)**

 Represents a trading position.

**[RiskInfo](ATAS.DataFeedsCore.RiskInfo.md)**

 Contains information about marginal trading for a position
null fields values means value is not received

**[Security](ATAS.DataFeedsCore.Security.md)**

 Represents a security entity used in the application.

**[SecurityFilter](ATAS.DataFeedsCore.SecurityFilter.md)**

 Criteria of a security search request sent to a connector (`SearchSecurities`). Each connector uses the fields it supports;
empty strings and zero values mean that the criterion is not set.

**[SecurityRoute](ATAS.DataFeedsCore.SecurityRoute.md)**

 Rule of [SecurityRoutes](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_SecurityRoutes) that routes orders for securities matching [Code](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Code) and
[Exchange](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Exchange) to the real account [Account](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Account). `*` in the code or exchange matches any value.

**[SecurityRouteCache](ATAS.DataFeedsCore.SecurityRouteCache.md)**

 Set of [SecurityRoute](ATAS.DataFeedsCore.SecurityRoute.md) rules of one [TradingOptions](ATAS.DataFeedsCore.TradingOptions.md), indexed by exchange and code. Not thread-safe.

**[SecuritySummary](ATAS.DataFeedsCore.SecuritySummary.md)**

 Summary (daily statistics) of a security, such as best prices and volumes, published by a connector through
[SecuritySummaryChanged](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_SecuritySummaryChanged) for securities subscribed to [Summary](ATAS.DataFeedsCore.SubscriptionType.md#ATAS_DataFeedsCore_SubscriptionType_Summary).
A connector keeps one instance per security and updates it in place; values not received yet are [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

**[SimpleMessageQueue](ATAS.DataFeedsCore.SimpleMessageQueue-1.md)**

 The queue of a single connector with its own process thread; the default queue of
[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md).

**[SubscriptionStatistics](ATAS.DataFeedsCore.SubscriptionStatistics.md)**

 Market data subscription load of a single connector: how many instruments are subscribed at the
moment (state, by [SecType](ATAS.DataFeedsCore.SecType.md)) and how many subscribe/unsubscribe requests actually
reached the broker (flow, since the last [Reset()](ATAS.DataFeedsCore.SubscriptionStatistics.md#ATAS_DataFeedsCore_SubscriptionStatistics_Reset)). Flow divided by state is the flood
signature: a normal number of subscribed instruments with a huge number of requests for them
means somebody re-subscribes in a loop (PLAT-5011).

Added in ATAS 8.0.15.

**[SubscriptionStatisticsSnapshot](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md)**

 Immutable set of [SubscriptionStatistics](ATAS.DataFeedsCore.SubscriptionStatistics.md) values taken at a single moment.
Current values describe the state right now, maximum values and request counters describe
the period since the last [Reset()](ATAS.DataFeedsCore.SubscriptionStatistics.md#ATAS_DataFeedsCore_SubscriptionStatistics_Reset). The state is kept per
[SecType](ATAS.DataFeedsCore.SecType.md): [CurrentOf(SecType)](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_CurrentOf_ATAS_DataFeedsCore_SecType_) and [MaxOf(SecType)](ATAS.DataFeedsCore.SubscriptionStatisticsSnapshot.md#ATAS_DataFeedsCore_SubscriptionStatisticsSnapshot_MaxOf_ATAS_DataFeedsCore_SecType_).

Added in ATAS 8.0.15.

**[Trade](ATAS.DataFeedsCore.Trade.md)**

 Represents an tick on a financial exchange.

**[TradingOptions](ATAS.DataFeedsCore.TradingOptions.md)**

 Trading and risk rules that the ATAS emulation (simulated trading) server applies to portfolios: commissions, leverage,
allowed securities, position and order limits and drawdown limits. Assigned to a [UserGroup](ATAS.DataFeedsCore.UserGroup.md) or to an individual
[Portfolio](ATAS.DataFeedsCore.Portfolio.md); the portfolio's own options take precedence over its group's options.
For every numeric limit, 0 means the limit is not applied. Money values are in the portfolio currency, volumes are in lots.

**[User](ATAS.DataFeedsCore.User.md)**

 User account of the ATAS trading server.

**[UserChange](ATAS.DataFeedsCore.UserChange.md)**

 Record of an administrator's change of a user's access expiration date.

**[UserGroup](ATAS.DataFeedsCore.UserGroup.md)**

 Group of users of the ATAS emulation (simulated trading) server. Defines the prefix of new account numbers,
the exchanges whose market data the users may subscribe to and the default [TradingOptions](ATAS.DataFeedsCore.TradingOptions.md) of their portfolios.
Groups form a hierarchy through [Parent](ATAS.DataFeedsCore.UserGroup.md#ATAS_DataFeedsCore_UserGroup_Parent).

**[UserRole](ATAS.DataFeedsCore.UserRole.md)**

 Named set of administrative rights ([EntityAction](ATAS.DataFeedsCore.EntityAction.md) values) of the ATAS emulation server.

**[WorkingTime](ATAS.DataFeedsCore.WorkingTime.md)**

 Weekly trading session of an [Exchange](ATAS.DataFeedsCore.Exchange.md), in exchange local time.

### Structs

**[AsyncConnector.SynchronizationContextAwaiter](ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextAwaiter.md)**

 Custom awaiter to control continuation execution on the `ConnectorSynchronizationContext`

**[AsyncConnector.SynchronizationContextQueueAwaiter](ATAS.DataFeedsCore.AsyncConnector-2.SynchronizationContextQueueAwaiter.md)**

 Custom awaiter to control continuation execution on the `ConnectorSynchronizationContext`
This awaiter always passes the continuation to the connector's queue

**[CurrencyInfo](ATAS.DataFeedsCore.CurrencyInfo.md)**

 Represents currency information for a decimal value

**[MarketDepthHistoryLevel](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md)**

 One historical order-book level update: at [TimeNanos](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_TimeNanos) (UTC, Unix-epoch
nanoseconds) the resting volume at [Price](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Price) on the given side became
[Volume](ATAS.DataFeedsCore.MarketDepthHistoryLevel.md#ATAS_DataFeedsCore_MarketDepthHistoryLevel_Volume) (0 removes the level). Replaying the chronologically ordered
updates rebuilds the historical book.

Added in ATAS 8.0.15.

**[MarketDepthHistoryQuote](ATAS.DataFeedsCore.MarketDepthHistoryQuote.md)**

 The historical top of book at [TimeNanos](ATAS.DataFeedsCore.MarketDepthHistoryQuote.md#ATAS_DataFeedsCore_MarketDepthHistoryQuote_TimeNanos) (UTC, Unix-epoch nanoseconds).

Aggregated depth history describes level changes but not every level removal, so a book
replayed from it drifts and eventually crosses. The service's own best bid/ask is the authority
that keeps the replayed book honest; a zero price means the side had no quote.

Not in ATAS 8.0.15 yet: available from the next version.

**[Money](ATAS.DataFeedsCore.Money.md)**

 Represents decimal amount in some currency

**[OptionRequestGuard.BudgetedScope](ATAS.DataFeedsCore.OptionRequestGuard.BudgetedScope.md)**

 Ends the budgeted scope entered by [EnterBudgetedScope()](ATAS.DataFeedsCore.OptionRequestGuard.md#ATAS_DataFeedsCore_OptionRequestGuard_EnterBudgetedScope).

Added in ATAS 8.0.15.

**[OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

 An option series of an underlying instrument: the options with one expiration, as returned by
[GetOptionSeriesAsync(Security)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionSeriesAsync_ATAS_DataFeedsCore_Security_) and passed back to
[GetOptionsAsync(OptionSeries)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionsAsync_ATAS_DataFeedsCore_OptionSeries_) to get its contracts.

**[PriceUnit](ATAS.DataFeedsCore.PriceUnit.md)**

 A price distance (for example a stop-loss or take-profit offset) together with its unit.
The default value is a zero [Price](ATAS.DataFeedsCore.PriceUnitTypes.md#ATAS_DataFeedsCore_PriceUnitTypes_Price) distance.

### Interfaces

**[IConnectionWarningSource](ATAS.DataFeedsCore.IConnectionWarningSource.md)**

 A connector that reports problems of a live connection which do not end it, for example Rithmic
"PnL Connection - Heartbeat has been quiet for 55 seconds": the connection stays open, but positions,
balances and order statuses shown by the platform may be out of date.

[Error](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_Error) is not used for that: it reports the failure of the connection itself.

Not in ATAS 8.0.15 yet: available from the next version.

**[IConnectorExchangeInfoProvider](ATAS.DataFeedsCore.IConnectorExchangeInfoProvider.md)**

 Defines methods to retrieve exchange information based on security or exchange codes.

Added in ATAS 8.0.15.

**[IConnectorLatencyManager](ATAS.DataFeedsCore.IConnectorLatencyManager.md)**

 Read-only view of the latency statistics of a connector: order round-trip latency, market data delay and the time of the last market data update.

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 A connection to a broker or a data feed: connects and reconnects, provides securities, portfolios, positions,
orders and own trades, places orders and streams market data through its events.

A connector is normally built on
[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md) or
[AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md), which implement this contract. The events are raised on
the connector's threads (the thread that processes its data, a thread-pool thread for the connection state), not
on the UI thread; a handler must not block them.

**[IEntity](ATAS.DataFeedsCore.IEntity.md)**

 Represents an entity in the application.

**[IEntityFactory](ATAS.DataFeedsCore.IEntityFactory.md)**

 Creates the entities a connector produces, or returns existing instances, so that a host can share one instance per identifier
(for example a database cache or a basket connector). The default connector implementation always calls the supplied factory.

**[IKnowSession](ATAS.DataFeedsCore.IKnowSession.md)**

 Detects trading session, week and month boundaries between two times; implemented by [Exchange](ATAS.DataFeedsCore.Exchange.md).

**[ILiquidationFeed](ATAS.DataFeedsCore.ILiquidationFeed.md)**

 Provides liquidation orders stream for securities

**[IMarketDataPublisher](ATAS.DataFeedsCore.IMarketDataPublisher.md)**

 Reports the outcome of the market data subscription requests of a connector.

**[IMarketDepth](ATAS.DataFeedsCore.IMarketDepth.md)**

 Represents a market depth entry.

**[IMarketDepthHistoryProvider](ATAS.DataFeedsCore.IMarketDepthHistoryProvider.md)**

 Optional connector capability: historical order book (market depth) data, e.g. the dxFeed
ORCS service. Consumers (the heatmap) probe for this interface on the instrument's
connectors and backfill the book history when supported.

Added in ATAS 8.0.15.

**[IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)**

 Optional online-provider capability for MBO-derived analytics.

Added in ATAS 8.0.15.

**[IMboCapabilitiesProvider](ATAS.DataFeedsCore.IMboCapabilitiesProvider.md)**

 Implemented by connectors that publish market by order data to declare what the stream contains.

Not in ATAS 8.0.15 yet: available from the next version.

**[IMessageQueue](ATAS.DataFeedsCore.IMessageQueue-1.md)**

 The queue that serializes the processing of a connector: the messages and actions put into it are processed one by
one by the connector's thread, and the messages are passed to the handler registered by [Start(IDataFeedConnector, Action)](ATAS.DataFeedsCore.IMessageQueue-1.md#ATAS_DataFeedsCore_IMessageQueue_1_Start_ATAS_DataFeedsCore_IDataFeedConnector_System_Action__0__).
[BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md) starts the queue when it
connects and stops it when it ends up disconnected.

**[IOptionsDataFeed](ATAS.DataFeedsCore.IOptionsDataFeed.md)**

 Implemented by a connector that can look up option series and option contracts for the options board.

**[IOrderOptionCloseOnTrigger](ATAS.DataFeedsCore.IOrderOptionCloseOnTrigger.md)**

 Represents an order option for closing a position when triggered.

**[IOrderOptionPostOnly](ATAS.DataFeedsCore.IOrderOptionPostOnly.md)**

 Represents an order option for placing a post-only order.

**[IOrderOptionReduceOnly](ATAS.DataFeedsCore.IOrderOptionReduceOnly.md)**

 Represents an order option for reducing the position size.

**[IPortfolioExtendedInfo](ATAS.DataFeedsCore.IPortfolioExtendedInfo.md)**

 Base interface for extended portfolio information.
Each connector can have its own implementation with unique parameters.

Added in ATAS 8.0.15.

**[IPriceFormatter](ATAS.DataFeedsCore.IPriceFormatter.md)**

 Exposes the subset of trading-entity properties required to format prices and derive
instrument classification (US bonds, MOEX futures).
Implemented by [Security](ATAS.DataFeedsCore.Security.md) directly and by `OFT.Platform.Models.Instrument`
via explicit interface implementation.

Added in ATAS 8.0.15.

**[ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md)**

 Maintains one [Position](ATAS.DataFeedsCore.Position.md) of a connector: applies position values received from the server,
own trades and market prices, and reports whether the position changed.

**[ISecurityTradingOptions](ATAS.DataFeedsCore.ISecurityTradingOptions.md)**

 Represents an interface for providing trading options related to a security or trading connector.

**[ISupportChangePosition](ATAS.DataFeedsCore.ISupportChangePosition.md)**

 Implemented by a connector that lets the user override the average price of a position it calculates itself.

**[ISupportMarketDataOnly](ATAS.DataFeedsCore.ISupportMarketDataOnly.md)**

 Implemented by connector settings that can open a connection for market data only, without trading.

**[ISupportMarketDataRejects](ATAS.DataFeedsCore.ISupportMarketDataRejects.md)**

 A connector whose server can refuse the market data of one security while the connection stays up: the ATAS servers
(SBE) refuse a subscription to a security of an exchange the user's group has no rights to
(`Emulation/Server/Server_SBE.cs`, `ProcessMarketDataRequest`: "Access denied."). Nothing comes for that
security until the connector subscribes it again and the server grants it.

Not in ATAS 8.0.15 yet: available from the next version.

### Enums

**[AccountKind](ATAS.DataFeedsCore.AccountKind.md)**

 Whose money a trading account holds, as agreed for telemetry in PLAT-4891. Not the server the
connector talks to: a broker's paper account and an exchange testnet are both [Demo](ATAS.DataFeedsCore.AccountKind.md#ATAS_DataFeedsCore_AccountKind_Demo),
a prop firm's challenge and funded accounts are both [Prop](ATAS.DataFeedsCore.AccountKind.md#ATAS_DataFeedsCore_AccountKind_Prop).

Not in ATAS 8.0.15 yet: available from the next version.

**[CommissionSource](ATAS.DataFeedsCore.CommissionSource.md)**

 Where the commission of a [MyTrade](ATAS.DataFeedsCore.MyTrade.md) came from (PLAT-4891). Telemetry has to tell a figure
measured by the broker from one estimated by the user.

Not in ATAS 8.0.15 yet: available from the next version.

**[ConnectionRefusalReason](ATAS.DataFeedsCore.ConnectionRefusalReason.md)**

 Why the counterparty refused the connection in a way that a retry cannot fix.
An error carrying one of these (see [ConnectionRefusedException](ATAS.DataFeedsCore.Exceptions.ConnectionRefusedException.md)) stops the automatic
reconnection of [BaseConnector](ATAS.DataFeedsCore.BaseConnector-3.md): the user has to act first.

Added in ATAS 8.0.15.

**[Currencies](ATAS.DataFeedsCore.Currencies.md)**

 Represents a list of currency values used in the application.

**[EntityAction](ATAS.DataFeedsCore.EntityAction.md)**

 Administrative action of the ATAS trading server: the request type of an administration session
and the permission stored in [Rights](ATAS.DataFeedsCore.UserRole.md#ATAS_DataFeedsCore_UserRole_Rights).

**[EntityType](ATAS.DataFeedsCore.EntityType.md)**

 Represents the types of entities used in the application.

**[MarketByOrderFlags](ATAS.DataFeedsCore.MarketByOrderFlags.md)**

 Batch boundary markers carried by market by order rows from feeds that deliver atomic batches.

Not in ATAS 8.0.15 yet: available from the next version.

**[MarketByOrderReason](ATAS.DataFeedsCore.MarketByOrderReason.md)**

 Why a market by order row changed. Feeds that state the reason natively set it in the connector;
feeds that only attribute fills to order ids get it resolved downstream from the trade stream.

Not in ATAS 8.0.15 yet: available from the next version.

**[MarketByOrderUpdateTypes](ATAS.DataFeedsCore.MarketByOrderUpdateTypes.md)**

 Type of market by order update.

**[MarketDataDelayPeriods](ATAS.DataFeedsCore.MarketDataDelayPeriods.md)**

 Delay of the market data provided by a feed; a delayed feed is taken into account when connector latency is measured.

**[MarketDataType](ATAS.DataFeedsCore.MarketDataType.md)**

 Specifies the type of market data.

**[MboCapabilities](ATAS.DataFeedsCore.MboCapabilities.md)**

 What a market by order source can actually deliver for a security. Checked against data, not tariff names.

Not in ATAS 8.0.15 yet: available from the next version.

**[MboIcebergStatus](ATAS.DataFeedsCore.MboIcebergStatus.md)**

 Lifecycle state of an iceberg order.

Added in ATAS 8.0.15.

**[MboOrderSide](ATAS.DataFeedsCore.MboOrderSide.md)**

 Side of a Market-By-Order entry.

Added in ATAS 8.0.15.

**[MboOrderUpdateType](ATAS.DataFeedsCore.MboOrderUpdateType.md)**

 Normalized Market-By-Order update type.

Added in ATAS 8.0.15.

**[MboReasonSource](ATAS.DataFeedsCore.MboReasonSource.md)**

 Where the [Reason](ATAS.DataFeedsCore.MboOrderEvent.md#ATAS_DataFeedsCore_MboOrderEvent_Reason) of a normalized order event came from.

Not in ATAS 8.0.15 yet: available from the next version.

**[MboTradeKind](ATAS.DataFeedsCore.MboTradeKind.md)**

 MBO-derived trade classification.

Added in ATAS 8.0.15.

**[MissingDataCases](ATAS.DataFeedsCore.MissingDataCases.md)**

 Describes what part of the [HistoryMyTrade](ATAS.DataFeedsCore.HistoryMyTrade.md) was incomplete

**[NewsType](ATAS.DataFeedsCore.NewsType.md)**

 Kind of a [News](ATAS.DataFeedsCore.News.md) message.

**[OptionSeriesType](ATAS.DataFeedsCore.OptionSeriesType.md)**

 Kind of an option series by its expiration schedule.

Added in ATAS 8.0.15.

**[OptionTypes](ATAS.DataFeedsCore.OptionTypes.md)**

 Type of an option contract.

**[OrderDirections](ATAS.DataFeedsCore.OrderDirections.md)**

 Specifies the direction of an order.

**[OrderStates](ATAS.DataFeedsCore.OrderStates.md)**

 Represents the possible states of an order.

**[OrderStatus](ATAS.DataFeedsCore.OrderStatus.md)**

 Represents the possible status of an order.

**[OrderTypes](ATAS.DataFeedsCore.OrderTypes.md)**

 Specifies the type of an order.

**[PnlPercentType](ATAS.DataFeedsCore.PnlPercentType.md)**

 Represents the type of percentage calculation for profit and loss (PNL).

**[PortfolioChangeType](ATAS.DataFeedsCore.PortfolioChangeType.md)**

 Kind of a [PortfolioChange](ATAS.DataFeedsCore.PortfolioChange.md).

**[PositionAveragePriceValueTypes](ATAS.DataFeedsCore.PositionAveragePriceValueTypes.md)**

 Represents different types of values for the average price of a position.
The average price is the average cost of all the trades that make up a position.

**[PriceUnitTypes](ATAS.DataFeedsCore.PriceUnitTypes.md)**

 Unit in which a [PriceUnit](ATAS.DataFeedsCore.PriceUnit.md) distance is expressed, for example a stop-loss or take-profit offset.
An unknown value read from settings is deserialized as [Tick](ATAS.DataFeedsCore.PriceUnitTypes.md#ATAS_DataFeedsCore_PriceUnitTypes_Tick).

**[RebateResult](ATAS.DataFeedsCore.RebateResult.md)**

 The result of the check of an exchange account against the ATAS referral (rebate) program.

**[SecType](ATAS.DataFeedsCore.SecType.md)**

 Represents the type of security or financial instrument.

**[SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)**

 Kinds of market data a subscription covers. The values are flags and can be combined.

**[TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)**

 Represents different T+ (settlement) periods for trading.
T+ refers to the number of days it takes for a trade to settle and for the funds and securities to be exchanged between the parties involved in the transaction.

**[TimeInForce](ATAS.DataFeedsCore.TimeInForce.md)**

 Specifies the time in force options for an order.

**[TradeDirection](ATAS.DataFeedsCore.TradeDirection.md)**

 Represents the trade direction.

**[TriggerPriceType](ATAS.DataFeedsCore.TriggerPriceType.md)**

 Defines price source for conditional order trigger

**[UserChangeTypes](ATAS.DataFeedsCore.UserChangeTypes.md)**

 Kind of change of a user's access expiration date.

### Delegates

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler.md)**

 Handles a connector event without arguments.

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-1.md)**

 Handles a connector event with one argument.

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-2.md)**

 Handles a connector event with two arguments.

**[ConnectorEventHandler](ATAS.DataFeedsCore.ConnectorEventHandler-3.md)**

 Handles a connector event with three arguments.
