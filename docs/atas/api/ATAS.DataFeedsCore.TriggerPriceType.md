<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.TriggerPriceType.html, scaricata il 2026-11-12 -->

# Enum TriggerPriceType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Defines price source for conditional order trigger

```
[Flags]
public enum TriggerPriceType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No trigger price source is specified.

**`Last = 1`**

 Order will trigger based on last tick on the exchange

**`Index = 2`**

 Index price is calculated based on several exchanges price with their weight

Implementation may vary on exchange

**`Mark = 4`**

 Estimated fair value of a contract

Implementation may vary on exchange
