<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.StrategyStates.html, scaricata il 2026-11-12 -->

# Enum StrategyStates

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Represents the states of a trading strategy.

```
public enum StrategyStates
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Stopped = 0`**

 The strategy is stopped, not currently running or processing any trades.

**`Started = 1`**

 The strategy is started and actively processing trades.

**`Suspended = 2`**

 The strategy is suspended, temporarily paused or waiting for a specific event to resume.

**`Error = 3`**

 The strategy is in error, temporarily waiting for a settings changed event to resume.

**`Watch = 4`**

 The strategy is watching for current position.
