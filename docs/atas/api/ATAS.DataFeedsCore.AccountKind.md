<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.AccountKind.html, scaricata il 2026-11-12 -->

# Enum AccountKind

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Whose money a trading account holds, as agreed for telemetry in PLAT-4891. Not the server the
connector talks to: a broker's paper account and an exchange testnet are both [Demo](ATAS.DataFeedsCore.AccountKind.md#ATAS_DataFeedsCore_AccountKind_Demo),
a prop firm's challenge and funded accounts are both [Prop](ATAS.DataFeedsCore.AccountKind.md#ATAS_DataFeedsCore_AccountKind_Prop).

Not in ATAS 8.0.15 yet: available from the next version.

```
public enum AccountKind
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Unknown = 0`**

 The connector cannot tell (e.g. a NinjaTrader account that is not a simulator).

**`Live = 1`**

 Real money at a broker or an exchange.

**`Demo = 2`**

 A broker's paper account or an exchange testnet / demo trading.

**`Prop = 3`**

 Any account of a prop firm: evaluation (challenge) and funded alike.

**`Simulator = 4`**

 The platform's own simulators: ATAS Sim, Crypto Sim, delayed-data simulators, NinjaTrader Sim / Playback.
