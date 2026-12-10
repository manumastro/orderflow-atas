<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.Chart.IChartStrategy.html, scaricata il 2026-11-12 -->

# Interface IChartStrategy

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md).[Chart](ATAS.Strategies.Chart.md)

**Assembly**
ATAS.Strategies.dll

 Represents a chart strategy that extends the basic functionality of an [IStrategy](ATAS.Strategies.IStrategy.md) with additional chart-related features.

```
public interface IChartStrategy : IStrategy
```

**Inherited Members**

 [IStrategy.StartAsync()](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_StartAsync)

 [IStrategy.StopAsync()](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_StopAsync)

 [IStrategy.Name](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_Name)

 [IStrategy.State](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_State)

 [IStrategy.CurrentPosition](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_CurrentPosition)

 [IStrategy.AveragePrice](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_AveragePrice)

 [IStrategy.OpenPnL](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_OpenPnL)

 [IStrategy.ClosedPnL](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_ClosedPnL)

 [IStrategy.Security](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_Security)

 [IStrategy.Portfolio](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_Portfolio)

 [IStrategy.TPlusLimit](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_TPlusLimit)

 [IStrategy.Connector](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_Connector)

 [IStrategy.StateChanged](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_StateChanged)

 [IStrategy.ShowNotification](ATAS.Strategies.IStrategy.md#ATAS_Strategies_IStrategy_ShowNotification)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### MyTrades

 Gets the collection of trades associated with this strategy.

Added in ATAS 8.0.15.

```
IEnumerable MyTrades { get; }
```

#### Property Value

**IEnumerable**

### Orders

 Gets the collection of orders associated with this strategy.

Added in ATAS 8.0.15.

```
IEnumerable Orders { get; }
```

#### Property Value

**IEnumerable**

## Methods

### CancelOrder(Order)

 Cancels an existing order for the strategy.

Added in ATAS 8.0.15.

```
[Obsolete("Use CancelOrderAsync instead.")]
void CancelOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be canceled.

### CancelOrderAsync(Order)

 Cancels an existing order for the strategy asynchronously.

Added in ATAS 8.0.15.

```
Task CancelOrderAsync(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be canceled.

#### Returns

**Task**

### ModifyOrder(Order, Order)

 Modifies an existing order for the strategy.

Added in ATAS 8.0.15.

```
[Obsolete("Use ModifyOrderAsync instead.")]
void ModifyOrder(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be modified.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The new order with updated parameters.

### ModifyOrderAsync(Order, Order)

 Modifies an existing order for the strategy asynchronously.

Added in ATAS 8.0.15.

```
Task ModifyOrderAsync(Order order, Order newOrder)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be modified.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The new order with updated parameters.

#### Returns

**Task**

### OpenOrder(Order)

 Opens an order for the strategy.

Added in ATAS 8.0.15.

```
[Obsolete("Use OpenOrderAsync instead.")]
void OpenOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be opened.

### OpenOrderAsync(Order)

 Opens an order for the strategy asynchronously.

Added in ATAS 8.0.15.

```
Task OpenOrderAsync(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to be opened.

#### Returns

**Task**

### StopWithNotification(string)

 Stops the strategy with a notification message.

Added in ATAS 8.0.15.

```
void StopWithNotification(string message)
```

#### Parameters

**`message` string**

 The message to be displayed as a notification.
