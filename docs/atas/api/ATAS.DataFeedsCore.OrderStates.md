<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.OrderStates.html, scaricata il 2026-11-12 -->

# Enum OrderStates

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents the possible states of an order.

```
public enum OrderStates
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 The order is in none state.

**`Active = 1`**

 The order is in active state, i.e., it is currently being processed or waiting to be executed.

**`Done = 2`**

 The order is in done state, i.e., it has been fully executed or processed successfully.

**`Failed = 3`**

 The order is in failed state, i.e., it could not be processed or executed successfully.
