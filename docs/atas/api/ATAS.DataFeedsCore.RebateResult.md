<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.RebateResult.html, scaricata il 2026-11-12 -->

# Enum RebateResult

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The result of the check of an exchange account against the ATAS referral (rebate) program.

```
public enum RebateResult
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Valid = 0`**

 The account is registered under the ATAS referral code.

**`WrongRefCode = 1`**

 The exchange account is registered under a referral code that does not belong to ATAS.
