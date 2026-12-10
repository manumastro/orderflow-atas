<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AsyncConnector-2.html, scaricata il 2026-11-12 -->

# Class AsyncConnector

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Connector base that allows to use `await` to switch to the connector queue thread

This connector implements its own SynchronizationContext that allows to call
await that will return to the connector thread. This works only if call is made
from the connector queue thread

To move to the connector thread in the first place just call:

```
await SwitchToConnectorThreadAsync();
```

This class seals the OnProcess method.

```
public abstract class AsyncConnector : BaseConnector, IDataFeedConnector, ILoggerSource, ISupportChangePosition, IMarketDataPublisher where TPortfolioKey : notnull where TSecurityKey : notnull
```

#### Type Parameters

**`TPortfolioKey`**

**`TSecurityKey`**

**Inheritance**

 object

 BaseLoggerSource

 [BaseConnector](ATAS.DataFeedsCore.BaseConnector-4.md)<[AsyncConnectorMessage](ATAS.DataFeedsCore.AsyncConnectorMessage.md), TPortfolioKey, TSecurityKey, [ISecurityPositionManager](ATAS.DataFeedsCore.ISecurityPositionManager.md)>

 [BaseConnector](ATAS.DataFeedsCore.BaseConnector-3.md)<[AsyncConnectorMessage](ATAS.DataFeedsCore.AsyncConnectorMessage.md), TPortfolioKey, TSecurityKey>

 AsyncConnector<TPortfolioKey, TSecurityKey>

**Implements**

 [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)

 [ILoggerSource](Utils.Common.Logging.ILoggerSource.md)

 [ISupportChangePosition](ATAS.DataFeedsCore.ISupportChangePosition.md)

 [IMarketDataPublisher](ATAS.DataFeedsCore.IMarketDataPublisher.md)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.CanSubscribeMarketData(IDataFeedConnector)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_CanSubscribeMarketData_ATAS_DataFeedsCore_IDataFeedConnector_)

 [Extensions.CreateOrderToClosePosition(IDataFeedConnector, Position, decimal?, bool)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_CreateOrderToClosePosition_ATAS_DataFeedsCore_IDataFeedConnector_ATAS_DataFeedsCore_Position_System_Nullable_System_Decimal__System_Boolean_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### AsyncConnector()

 Initializes the connector's synchronization context and sets the logging level of its queue to Info.

```
protected AsyncConnector()
```

## Properties

### ConnectorThreadId

 Gets the ManagerThreadId of the Queue thread

```
public int ConnectorThreadId { get; }
```

#### Property Value

**int**

## Methods

### OnCancelOrder(Order, long)

 Runs [OnCancelOrderAsync(Order, long)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnCancelOrderAsync_ATAS_DataFeedsCore_Order_System_Int64_) without waiting for it; sealed.

```
protected override sealed void OnCancelOrder(Order order, long extId)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to cancel.

**`extId` long**

 The external id of the cancel request.

### OnCancelOrderAsync(Order, long)

 Sends the cancellation of an active order to the broker. A fault is logged and fails the cancellation.

```
protected abstract Task OnCancelOrderAsync(Order order, long extId)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to cancel.

**`extId` long**

 A new external id of the cancel request; it is mapped to the same order, so reports by either id find it.

#### Returns

**Task**

 The task of the request.

### OnConnectAsync()

 Queues a setup message that makes the queue's thread the connector's thread (with the connector's
synchronization context), then starts the connect attempt of the base. An override must call it.

```
protected override Task OnConnectAsync()
```

#### Returns

**Task**

 The task of the connect attempt.

### OnModifyOrder(Order, Order)

 Runs [OnModifyOrderAsync(Order, Order)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnModifyOrderAsync_ATAS_DataFeedsCore_Order_ATAS_DataFeedsCore_Order_) without waiting for it, or modifies by cancel and register when it
returns [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null); sealed.

```
protected override sealed void OnModifyOrder(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to modify.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The order with the new parameters.

### OnModifyOrderAsync(Order, Order)

 Sends the replacement of an active order to the broker. Return [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) (the default) when the
broker cannot modify orders: the order is then cancelled and the new one registered after the cancellation.
A fault is logged and fails the modification.

Added in ATAS 8.0.15.

```
protected virtual Task? OnModifyOrderAsync(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to modify.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The order with the new parameters; its external id is set.

#### Returns

**Task**

 The task of the request, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) to modify by cancel and register.

### OnProcess(AsyncConnectorMessage?)

 Runs a queued callback on the connector's thread and signals a waiting `Send`. Sealed: an async
connector does its work in `async` methods on the connector's thread instead of handling messages.

```
protected override sealed void OnProcess(AsyncConnectorMessage? message)
```

#### Parameters

**`message` [AsyncConnectorMessage](ATAS.DataFeedsCore.AsyncConnectorMessage.md)**

 The queued callback; a setup message only makes the current thread the connector's thread.

#### Exceptions

**InvalidOperationException**

 The message has no callback.

### OnRegisterOrder(Order)

 Runs [OnRegisterOrderAsync(Order)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnRegisterOrderAsync_ATAS_DataFeedsCore_Order_) without waiting for it; sealed.

```
protected override sealed void OnRegisterOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order.

### OnRegisterOrderAsync(Order)

 Sends a new order to the broker. The order has its external id set; the connector reports its state with
`ProcessOrder`. A fault is logged and fails the order.

```
protected abstract Task OnRegisterOrderAsync(Order filter)
```

#### Parameters

**`filter` [Order](ATAS.DataFeedsCore.Order.md)**

 The order.

#### Returns

**Task**

 The task of the request.

### OnSearchSecurities(SecurityFilter)

 Runs [OnSearchSecuritiesAsync(SecurityFilter)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnSearchSecuritiesAsync_ATAS_DataFeedsCore_SecurityFilter_) without waiting for it; sealed.

```
protected override sealed void OnSearchSecurities(SecurityFilter filter)
```

#### Parameters

**`filter` [SecurityFilter](ATAS.DataFeedsCore.SecurityFilter.md)**

 The search filter.

### OnSearchSecuritiesAsync(SecurityFilter)

 Searches the broker for the securities matching the filter. The connector reports the result with
`RaiseSearchSecuritiesResult` for the same filter; a fault is logged and reported as the result's error.

```
protected abstract Task OnSearchSecuritiesAsync(SecurityFilter filter)
```

#### Parameters

**`filter` [SecurityFilter](ATAS.DataFeedsCore.SecurityFilter.md)**

 The search filter.

#### Returns

**Task**

 The task of the request.

### OnSubscribeMarketData(Security, SubscriptionType)

 Runs [OnSubscribeMarketDataAsync(Security, SubscriptionType)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnSubscribeMarketDataAsync_ATAS_DataFeedsCore_Security_ATAS_DataFeedsCore_SubscriptionType_) without waiting for it; sealed.

```
protected override sealed void OnSubscribeMarketData(Security security, SubscriptionType subscriptionTypes)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security.

**`subscriptionTypes` [SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)**

 The subscription types to request.

### OnSubscribeMarketDataAsync(Security, SubscriptionType)

 Subscribes to the market data of a security at the broker. Called on the thread that subscribes; the types
are the ones nobody held before. A fault is logged and reported through `SubscribeMarketDataResult`.

```
protected abstract Task OnSubscribeMarketDataAsync(Security security, SubscriptionType subscriptionTypes)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security.

**`subscriptionTypes` [SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)**

 The subscription types to request.

#### Returns

**Task**

 The task of the request.

### OnUnsubscribeMarketData(Security, SubscriptionType)

 Runs [OnUnsubscribeMarketDataAsync(Security, SubscriptionType)](ATAS.DataFeedsCore.AsyncConnector-2.md#ATAS_DataFeedsCore_AsyncConnector_2_OnUnsubscribeMarketDataAsync_ATAS_DataFeedsCore_Security_ATAS_DataFeedsCore_SubscriptionType_) without waiting for it; sealed.

```
protected override sealed void OnUnsubscribeMarketData(Security security, SubscriptionType subscriptionTypes)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security.

**`subscriptionTypes` [SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)**

 The subscription types to cancel.

### OnUnsubscribeMarketDataAsync(Security, SubscriptionType)

 Unsubscribes from the market data of a security at the broker. Called on the thread that unsubscribes; the
types are the ones nobody holds anymore. A fault is logged and reported through
`UnsubscribeMarketDataResult`.

```
protected abstract Task OnUnsubscribeMarketDataAsync(Security security, SubscriptionType subscriptionTypes)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security.

**`subscriptionTypes` [SubscriptionType](ATAS.DataFeedsCore.SubscriptionType.md)**

 The subscription types to cancel.

#### Returns

**Task**

 The task of the request.

### ProcessMyTrade(long, string, Action)

 Creates an own trade of the order with the external id and raises `NewMyTrades`; the positions of the
order's portfolio and security are updated by it. A trade id seen already is ignored, and a trade of an
unknown order is skipped. Call it on the connector's thread.

```
protected void ProcessMyTrade(long extId, string tradeId, Action update)
```

#### Parameters

**`extId` long**

 The external (ATAS) id of the order.

**`tradeId` string**

 The broker's id of the trade.

**`update` Action**

 Fills the new trade.

### ProcessMyTrade(string, string, Action)

 Creates an own trade of the order with the broker's id and raises `NewMyTrades`; the positions of the
order's portfolio and security are updated by it. A trade id seen already is ignored, and a trade of an
unknown order is skipped. Call it on the connector's thread.

```
protected void ProcessMyTrade(string orderId, string tradeId, Action update)
```

#### Parameters

**`orderId` string**

 The broker's id of the order ([Id](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_Id)).

**`tradeId` string**

 The broker's id of the trade.

**`update` Action**

 Fills the new trade.

### ProcessOrder(long, Action)

 Updates the known order with the external id and raises `OrderChanged`, completing a pending action of
the order when the update settles it. Unlike the base method it hides, it raises the events. Call it on the
connector's thread.

Added in ATAS 8.0.15.

```
protected void ProcessOrder(long extId, Action update)
```

#### Parameters

**`extId` long**

 The external (ATAS) id of the order.

**`update` Action**

 Updates the order.

#### Exceptions

**InvalidOperationException**

 No order has the external id.

### ProcessOrder(TPortfolioKey, TSecurityKey, long, Action)

 Creates or updates the order with the external id and raises `NewOrders` or `OrderChanged`,
completing a pending register, modify or cancel of the order when the update settles it. Call it on the
connector's thread. The portfolio and the security must be known already: without a message to delay, an
update for an unknown one is skipped.

```
protected void ProcessOrder(TPortfolioKey accountId, TSecurityKey securityId, long extId, Action update)
```

#### Parameters

**`accountId` TPortfolioKey**

 The connector's key of the order's portfolio.

**`securityId` TSecurityKey**

 The connector's key of the order's security.

**`extId` long**

 The external (ATAS) id of the order; an order the platform placed has it set already.

**`update` Action**

 Updates the order; gets whether the order is new to the connector.

### ProcessPortfolio(TPortfolioKey, string, Action)

 Creates or updates a portfolio and raises `NewPortfolios` or `PortfoliosChanged`. Call it on the
connector's thread.

```
protected void ProcessPortfolio(TPortfolioKey portfolioKey, string accountId, Action update)
```

#### Parameters

**`portfolioKey` TPortfolioKey**

 The connector's key of the portfolio.

**`accountId` string**

 The account id of a new portfolio.

**`update` Action**

 Fills the portfolio.

### ProcessPosition(TPortfolioKey, TSecurityKey, Func)

 Creates or updates the position of a portfolio in a security and raises `NewPositions` or
`PositionsChanged`. Call it on the connector's thread. The portfolio and the security must be known
already: without a message to delay, an update for an unknown one is skipped.

```
protected void ProcessPosition(TPortfolioKey portfolioKey, TSecurityKey securityId, Func update)
```

#### Parameters

**`portfolioKey` TPortfolioKey**

 The connector's key of the portfolio.

**`securityId` TSecurityKey**

 The connector's key of the security.

**`update` Func**

 Updates the position through its manager; gets whether the position is new and returns whether it changed.
A new position is raised in any case.

### SwitchToConnectorThreadAsync()

 Await it to switch to the connector queue thread, does nothing if we on the connector thread already

```
public AsyncConnector.AsyncAwaiterFacade SwitchToConnectorThreadAsync()
```

#### Returns

**[AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md).[AsyncAwaiterFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterFacade.md)**

### WaitConnectorQueueAsync()

 Schedules continuation when all other tasks are done on connector's queue (adds a task itself to the end of the queue)

```
public AsyncConnector.AsyncAwaiterQueueFacade WaitConnectorQueueAsync()
```

#### Returns

**[AsyncConnector](ATAS.DataFeedsCore.AsyncConnector-2.md).[AsyncAwaiterQueueFacade](ATAS.DataFeedsCore.AsyncConnector-2.AsyncAwaiterQueueFacade.md)**
