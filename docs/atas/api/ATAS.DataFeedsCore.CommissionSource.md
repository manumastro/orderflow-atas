<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.CommissionSource.html, scaricata il 2026-11-12 -->

# Enum CommissionSource

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Where the commission of a [MyTrade](ATAS.DataFeedsCore.MyTrade.md) came from (PLAT-4891). Telemetry has to tell a figure
measured by the broker from one estimated by the user.

Not in ATAS 8.0.15 yet: available from the next version.

```
public enum CommissionSource
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No commission is known: the connector reported none and the user set no rate.

**`Connector = 1`**

 Reported by the connector per fill, or computed by it from the broker's rate (Rithmic RMS).

**`UserSettings = 2`**

 Substituted from the rate the user entered in the commission settings.
