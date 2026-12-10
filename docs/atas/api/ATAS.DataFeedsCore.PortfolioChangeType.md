<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.PortfolioChangeType.html, scaricata il 2026-11-12 -->

# Enum PortfolioChangeType

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Kind of a [PortfolioChange](ATAS.DataFeedsCore.PortfolioChange.md).

```
public enum PortfolioChangeType
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[LocalizedDisplayName(typeof(Strings), "IncreaseBalance")]
IncreaseBalance = 0`**

 Deposit: adds [Value](ATAS.DataFeedsCore.PortfolioChange.md#ATAS_DataFeedsCore_PortfolioChange_Value) to the balance; the value must be positive.

**`[LocalizedDisplayName(typeof(Strings), "ReduceBalance")]
ReduceBalance = 1`**

 Withdrawal: subtracts [Value](ATAS.DataFeedsCore.PortfolioChange.md#ATAS_DataFeedsCore_PortfolioChange_Value) from the balance; the value must be positive.

**`[Browsable(false)]
ChangeLeverage = 2`**

 Sets the portfolio leverage to [Value](ATAS.DataFeedsCore.PortfolioChange.md#ATAS_DataFeedsCore_PortfolioChange_Value); the value must be at least 1.

**`[Browsable(false)]
OvernightSwap = 3`**

 Overnight swap charged by the trading server: adds the signed [Value](ATAS.DataFeedsCore.PortfolioChange.md#ATAS_DataFeedsCore_PortfolioChange_Value) to the balance.
