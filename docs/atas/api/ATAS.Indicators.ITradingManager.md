<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.ITradingManager.html, scaricata il 2026-11-12 -->

# Interface ITradingManager

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Interface representing a trading manager for handling trading-related operations.

```
public interface ITradingManager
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

## Properties

### IsStopLossModeActivated

 Indicates whether the Stop-Loss mode is activated.

```
bool IsStopLossModeActivated { get; }
```

#### Property Value

**bool**

### IsTakeProfitModeActivated

 Indicates whether the Take-Profit mode is activated.

```
bool IsTakeProfitModeActivated { get; }
```

#### Property Value

**bool**

### MyTrades

 Collection of [MyTrade](ATAS.DataFeedsCore.MyTrade.md) for the selected security and portfolio.

```
IEnumerable MyTrades { get; }
```

#### Property Value

**IEnumerable**

### Orders

 Collection of orders for the selected security and portfolio.

```
IEnumerable Orders { get; }
```

#### Property Value

**IEnumerable**

### Portfolio

 The selected portfolio.

```
Portfolio? Portfolio { get; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### Position

 The current position for the selected security and portfolio.

```
Position? Position { get; }
```

#### Property Value

**[Position](ATAS.DataFeedsCore.Position.md)**

### Security

 The selected security.

```
Security? Security { get; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### TPlusLimit

 The T+ limits for the selected security.

```
TPlusLimits? TPlusLimit { get; }
```

#### Property Value

**[TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)?**

### TradingVolumeInfo

 Gets [ITradingVolumeInfo](ATAS.Indicators.ITradingVolumeInfo.md) for current [Security](ATAS.Indicators.ITradingManager.md#ATAS_Indicators_ITradingManager_Security).

```
ITradingVolumeInfo? TradingVolumeInfo { get; }
```

#### Property Value

**[ITradingVolumeInfo](ATAS.Indicators.ITradingVolumeInfo.md)**

## Methods

### CancelOrder(Order, bool, bool)

 Cancels an existing order.

```
[Obsolete("Use CancelOrderAsync instead.")]
void CancelOrder(Order order, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to cancel.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before cancelling the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before cancelling the order.

### CancelOrderAsync(Order, bool, bool)

 Cancels an existing order.

```
Task CancelOrderAsync(Order order, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to cancel.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before cancelling the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before cancelling the order.

#### Returns

**Task**

### ClosePosition(Position, bool, bool)

 Closes the specified position.

```
[Obsolete("Use ClosePositionAsync instead.")]
bool ClosePosition(Position position, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`position` [Position](ATAS.DataFeedsCore.Position.md)**

 The position to close.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before closing the position.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before closing the position.

#### Returns

**bool**

### ClosePositionAsync(Position, bool, bool)

 Closes the specified position.

```
Task ClosePositionAsync(Position position, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`position` [Position](ATAS.DataFeedsCore.Position.md)**

 The position to close.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before closing the position.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before closing the position.

#### Returns

**Task**

### GetSecurityTradingOptions()

 Gets [ISecurityTradingOptions](ATAS.DataFeedsCore.ISecurityTradingOptions.md) for current [Security](ATAS.Indicators.ITradingManager.md#ATAS_Indicators_ITradingManager_Security).

```
ISecurityTradingOptions? GetSecurityTradingOptions()
```

#### Returns

**[ISecurityTradingOptions](ATAS.DataFeedsCore.ISecurityTradingOptions.md)**

### IsStopLossOrder(Order)

 Checks if [Order](ATAS.DataFeedsCore.Order.md) is Stop-Loss order.

```
bool IsStopLossOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The [Order](ATAS.DataFeedsCore.Order.md) to check.

#### Returns

**bool**

 Returns `true` if the order is Stop-Loss, otherwise `false`.

### IsTakeProfitOrder(Order)

 Checks if [Order](ATAS.DataFeedsCore.Order.md) is Take-Profit order.

```
bool IsTakeProfitOrder(Order order)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The [Order](ATAS.DataFeedsCore.Order.md) to check.

#### Returns

**bool**

 Returns `true` if the order is Take-Profit, otherwise `false`.

### ModifyOrder(Order, Order, bool, bool)

 Modifies an existing order.

```
[Obsolete("Use ModifyOrderAsync instead.")]
void ModifyOrder(Order order, Order newOrder, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to modify.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The modified order.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before modifying the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before modifying the order.

### ModifyOrderAsync(Order, Order, bool, bool)

 Modifies an existing order.

```
Task ModifyOrderAsync(Order order, Order newOrder, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to modify.

**`newOrder` [Order](ATAS.DataFeedsCore.Order.md)**

 The modified order.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before modifying the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before modifying the order.

#### Returns

**Task**

### OpenOrder(Order, bool, bool, bool)

 Opens a new order for trading.

```
[Obsolete("Use OpenOrderAsync instead.")]
void OpenOrder(Order order, bool setDefaultQuantity, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to open.

**`setDefaultQuantity` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to use default quantity.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before opening the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before opening the order.

### OpenOrderAsync(Order, bool, bool, bool)

 Opens a new order for trading.

```
Task OpenOrderAsync(Order order, bool setDefaultQuantity, bool askConfirmation = true, bool checkOrderStates = true)
```

#### Parameters

**`order` [Order](ATAS.DataFeedsCore.Order.md)**

 The order to open.

**`setDefaultQuantity` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to use default quantity.

**`askConfirmation` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to ask for confirmation before opening the order.

**`checkOrderStates` bool**

 Set to [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to check order states before opening the order.

#### Returns

**Task**

### SetBreakeven()

 Sets a Stop-Loss to breakeven.

```
Task SetBreakeven()
```

#### Returns

**Task**

### SetStopLoss(PriceUnit)

 Sets a new Stop-Loss value.

```
Task SetStopLoss(PriceUnit value)
```

#### Parameters

**`value` [PriceUnit](ATAS.DataFeedsCore.PriceUnit.md)**

 Stop-Loss value.

#### Returns

**Task**

### SetTakeProfit(PriceUnit)

 Sets a new Take-Profit value.

```
Task SetTakeProfit(PriceUnit value)
```

#### Parameters

**`value` [PriceUnit](ATAS.DataFeedsCore.PriceUnit.md)**

 Take-Profit value.

#### Returns

**Task**

## Events

### NewMyTrade

 Event that is raised when a new [MyTrade](ATAS.DataFeedsCore.MyTrade.md) is added.

```
event Action NewMyTrade
```

#### Event Type

**Action**

### NewOrder

 Event that is raised when a new order is added.

```
event Action NewOrder
```

#### Event Type

**Action**

### OrderCancelFailed

 Event that is raised when order cancellation fails.

```
event Action OrderCancelFailed
```

#### Event Type

**Action**

### OrderChanged

 Event that is raised when an order is modified.

```
event Action OrderChanged
```

#### Event Type

**Action**

### OrderModifyFailed

 Event that is raised when order modification fails.

```
event Action OrderModifyFailed
```

#### Event Type

**Action**

### OrderRegisterFailed

 Event that is raised when order registration fails.

```
event Action OrderRegisterFailed
```

#### Event Type

**Action**

### PortfolioChanged

 Event that is raised when the selected portfolio is changed: on every update of its
data (balance, PnL, margin) as well as when another portfolio is selected.
Use [PortfolioSelected](ATAS.Indicators.ITradingManager.md#ATAS_Indicators_ITradingManager_PortfolioSelected) to react to the selection only.

```
event Action PortfolioChanged
```

#### Event Type

**Action**

### PortfolioSelected

 Event that is raised when a portfolio is selected.

```
event Action PortfolioSelected
```

#### Event Type

**Action**

### PositionChanged

 Event that is raised when the position is changed.

```
event Action PositionChanged
```

#### Event Type

**Action**

### SecuritySelected

 Event that is raised when a security is selected.

```
event Action SecuritySelected
```

#### Event Type

**Action**
