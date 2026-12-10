<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.PlatformModuleStandardButtons.html, scaricata il 2026-11-12 -->

# Enum PlatformModuleStandardButtons

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 The standard buttons of the panel header a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) may hide
([HiddenStandardButtons](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_HiddenStandardButtons)). The close button, the link group selector and — while
the module has settings — the settings button cannot be hidden. The commands stay available in the context menu of
the panel.

Not in ATAS 8.0.15 yet: available from the next version.

```
[Flags]
public enum PlatformModuleStandardButtons
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 Nothing is hidden.

**`InstrumentSelector = 1`**

 The instrument selector of the header (%ATAS and %ATAS X).

**`Settings = 2`**

 The settings button (%ATAS and %ATAS X). Ignored while the module has settings: the user always reaches the
settings window of a module that has something to set.

**`OnTop = 4`**

 The "on top" pin of a floating panel (%ATAS and %ATAS X).

**`Clone = 8`**

 The "clone" button (%ATAS; ignored in %ATAS X, whose header has none).

**`Layouts = 16`**

 The "attach / detach layouts" button (%ATAS; ignored in %ATAS X, whose header has none).
