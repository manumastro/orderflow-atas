<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.IStrategy.html, scaricata il 2026-11-12 -->

# Interface IStrategy

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Represents a trading strategy.

```
public interface IStrategy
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

### AveragePrice

 Gets the average price of the strategy's trades.

```
decimal AveragePrice { get; }
```

#### Property Value

**decimal**

### ClosedPnL

 Gets the closed profit and loss of the strategy.

```
decimal ClosedPnL { get; }
```

#### Property Value

**decimal**

### Connector

 Gets or sets the data feed connector for the strategy.

The host never assigns a raw connector here. ATM strategies get the
`StrategyDataFeed` wrapper, which serves trading and reference data but throws
System.NotSupportedException on market-data subscriptions and on security search;
for chart strategies the property stays [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null). Subscribing to market data
directly from a strategy is not supported - use the chart data of the strategy instead.

Added in ATAS 8.0.15.

```
IDataFeedConnector Connector { get; set; }
```

#### Property Value

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

### CurrentPosition

 Gets the current position volume of the strategy.

```
decimal CurrentPosition { get; }
```

#### Property Value

**decimal**

### Name

 Gets or sets the name of the strategy.

Added in ATAS 8.0.15.

```
string Name { get; set; }
```

#### Property Value

**string**

### OpenPnL

 Gets the open profit and loss of the strategy.

```
decimal OpenPnL { get; }
```

#### Property Value

**decimal**

### Portfolio

 Gets or sets the portfolio associated with the strategy.

Added in ATAS 8.0.15.

```
Portfolio Portfolio { get; set; }
```

#### Property Value

**[Portfolio](ATAS.DataFeedsCore.Portfolio.md)**

### Security

 Gets or sets the security associated with the strategy.

Added in ATAS 8.0.15.

```
Security Security { get; set; }
```

#### Property Value

**[Security](ATAS.DataFeedsCore.Security.md)**

### State

 Gets the current state of the strategy.

```
StrategyStates State { get; }
```

#### Property Value

**[StrategyStates](ATAS.Strategies.StrategyStates.md)**

### TPlusLimit

 Gets or sets the T+ limits for the strategy.

```
TPlusLimits? TPlusLimit { get; set; }
```

#### Property Value

**[TPlusLimits](ATAS.DataFeedsCore.TPlusLimits.md)?**

## Methods

### StartAsync()

 Starts the strategy, allowing it to execute its trading logic.

Added in ATAS 8.0.15.

```
Task StartAsync()
```

#### Returns

**Task**

### StopAsync()

 Stops the strategy, terminating its execution and releasing any resources.

Added in ATAS 8.0.15.

```
Task StopAsync()
```

#### Returns

**Task**

## Events

### ShowNotification

 Occurs when the strategy needs to show a notification or alert.

```
event EventHandler ShowNotification
```

#### Event Type

**EventHandler**

### StateChanged

 Occurs when the state of the strategy changes.

```
event EventHandler StateChanged
```

#### Event Type

**EventHandler**
