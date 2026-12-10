<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.PlatformModuleInstrumentState.html, scaricata il 2026-11-12 -->

# Enum PlatformModuleInstrumentState

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 What the platform currently does with an additional instrument of a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md).

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public enum PlatformModuleInstrumentState
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`Connecting = 0`**

 Just added: the platform subscribes to the data on its next delivery pass.

**`Active = 1`**

 Subscribed: the data of the instrument is delivered to the module as it arrives.

**`NoData = 2`**

 The platform does not show live data of the instrument right now (no data permission, a market replay is running,
or the subscription failed). Nothing is delivered; the platform retries by itself.

**`NotAllowed = 3`**

 The tariff does not allow it (market data of other instruments for custom code, or the number of open
instruments). Nothing is delivered; the platform retries by itself, so the data starts when the tariff allows it.

**`Removed = 4`**

 The module removed the instrument, or the module instance was released.
