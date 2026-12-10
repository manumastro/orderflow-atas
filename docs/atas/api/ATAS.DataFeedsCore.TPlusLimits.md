<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.TPlusLimits.html, scaricata il 2026-11-12 -->

# Enum TPlusLimits

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents different T+ (settlement) periods for trading.
T+ refers to the number of days it takes for a trade to settle and for the funds and securities to be exchanged between the parties involved in the transaction.

```
public enum TPlusLimits
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`T0 = 0`**

 Same-day settlement (T0).
The trade is settled on the same day it occurs.

**`T1 = 1`**

 One-day settlement (T1).
The trade is settled one business day after the trade date.

**`T2 = 2`**

 Two-day settlement (T2).
The trade is settled two business days after the trade date.

**`Tx = 365`**

 Custom settlement period (Tx).
The trade is settled after a custom number of days (365 days in this case).
