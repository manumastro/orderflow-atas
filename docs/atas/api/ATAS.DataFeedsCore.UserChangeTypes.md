<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.UserChangeTypes.html, scaricata il 2026-11-12 -->

# Enum UserChangeTypes

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Kind of change of a user's access expiration date.

```
public enum UserChangeTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`[LocalizedDisplayName(typeof(Strings), "ExtendExpirationPeriod")]
ExtendExpirationPeriod = 0`**

 Moves the expiration date forward by the period in [Value](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_Value).

**`[LocalizedDisplayName(typeof(Strings), "ReduceExpirationPeriod")]
ReduceExpirationPeriod = 1`**

 Moves the expiration date back by the period in [Value](ATAS.DataFeedsCore.UserChange.md#ATAS_DataFeedsCore_UserChange_Value).
