<!-- Fonte: https://docs.atas.net/api/ATAS.Strategies.StrategyErrorTypes.html, scaricata il 2026-11-12 -->

# Enum StrategyErrorTypes

**Namespace**
ATAS.[Strategies](ATAS.Strategies.md)

**Assembly**
ATAS.Strategies.dll

 Strategy error types.

```
public enum StrategyErrorTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`MaxNumberOfErrorsExceeded = 0`**

 The allowed number of errors has been exceeded.

**`MaxNumberOfConnectionErrorsExceeded = 1`**

 The allowed number of [ConnectorNotConnectedException](ATAS.DataFeedsCore.Exceptions.ConnectorNotConnectedException.md) errors has been exceeded.

**`PreviousOrdersNotFound = 2`**

 The previous SL/TP orders are not found.

**`MoneyUnitUnavailable = 3`**

 The settings use the money ($) unit, but the security has no valid tick metadata.

Not in ATAS 8.0.15 yet: available from the next version.

**`SecurityTickSizeUnavailable = 4`**

 The security has no valid tick size, so SL/TP prices cannot be calculated.

Not in ATAS 8.0.15 yet: available from the next version.
