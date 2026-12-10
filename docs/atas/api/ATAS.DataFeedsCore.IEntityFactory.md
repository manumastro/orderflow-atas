<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IEntityFactory.html, scaricata il 2026-11-12 -->

# Interface IEntityFactory

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Creates the entities a connector produces, or returns existing instances, so that a host can share one instance per identifier
(for example a database cache or a basket connector). The default connector implementation always calls the supplied factory.

```
public interface IEntityFactory
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### CreateMarketDepth()

 Creates a new market depth level.

```
MarketDepth CreateMarketDepth()
```

#### Returns

**[MarketDepth](ATAS.DataFeedsCore.MarketDepth.md)**

### CreateTrade()

 Creates a new market trade (tick).

```
Trade CreateTrade()
```

#### Returns

**[Trade](ATAS.DataFeedsCore.Trade.md)**

### GetOrCreateMyTrade(string, Func)

 Returns the own trade with the identifier, creating it with `create` when needed.

```
MyTrade GetOrCreateMyTrade(string id, Func create)
```

#### Parameters

**`id` string**

 The trade ID.

**`create` Func**

 Creates a new trade for the ID.

#### Returns

**[MyTrade](ATAS.DataFeedsCore.MyTrade.md)**

 The existing or new trade.

### GetOrCreateOrder(long, Func)

 Returns the order with the [ExtId](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtId), creating it with `create` when needed.

```
Order GetOrCreateOrder(long extId, Func create)
```

#### Parameters

**`extId` long**

 The [ExtId](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtId) of the order.

**`create` Func**

 Creates a new order for the identifier.

#### Returns

**[Order](ATAS.DataFeedsCore.Order.md)**

 The existing or new order.

### GetOrCreatePortfolio(string, Func)

 Returns the portfolio with the account ID, creating it with `create` when needed.

```
Portfolio GetOrCreatePortfolio(string accountId, Func create)
```

#### Parameters

**`accountId` string**

 The account ID.

**`create` Func**

 Creates a new portfolio for the account ID.

#### Returns

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

 The existing or new portfolio.

### GetOrCreatePosition(Portfolio, Security, Func)

 Returns the position of the portfolio in the security, creating it with `create` when needed.

```
Position GetOrCreatePosition(Portfolio portfolio, Security security, Func create)
```

#### Parameters

**`portfolio` [Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

 The portfolio.

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The security.

**`create` Func**

 Creates a new position for the portfolio and security.

#### Returns

**[Position](ATAS.DataFeedsCore.Position.md)**

 The existing or new position.

### GetOrCreateSecurity(string, Func)

 Returns the security with the identifier, creating it with `create` when needed.

```
Security GetOrCreateSecurity(string id, Func create)
```

#### Parameters

**`id` string**

 The security ID.

**`create` Func**

 Creates a new security for the ID.

#### Returns

**[Security](ATAS.DataFeedsCore.Security.md)**

 The existing or new security.
