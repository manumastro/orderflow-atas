<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.PlatformModule.html, scaricata il 2026-11-12 -->

# Class PlatformModule

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 Base class of a custom module written in a custom assembly: a panel of the classic %ATAS and a widget of %ATAS X
whose whole client area the module draws through [RenderContext](OFT.Rendering.Context.RenderContext.md) — one code base for both platforms.
Derive from it, mark the class with [PlatformModuleAttribute](ATAS.Indicators.Modules.PlatformModuleAttribute.md), give it a public parameterless constructor
and override [OnRender(RenderContext, Rectangle)](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnRender_OFT_Rendering_Context_RenderContext_System_Drawing_Rectangle_); the other hooks are optional.

Not in ATAS 8.0.15 yet: available from the next version.

```
[Obfuscation(Feature = "renaming", ApplyToMembers = true, Exclude = true)]
public abstract class PlatformModule
```

**Inheritance**

 object

 PlatformModule

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

The platform never calls one module instance concurrently: data callbacks, the timer, input and the drawing are
serialized, so the module needs no locks for its own fields. Data callbacks are delivered on a platform thread
shortly after the data arrives (in arrival order), never on the thread of the data feed. Drawing and input are
called on the thread of the panel.

Public read/write properties are the module settings: they are shown in the settings window of the panel (use
`[Display]` for names, groups and order, `[Browsable(false)]` to hide one) and saved with the workspace.
[OnSettingsChanged()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnSettingsChanged) is called after the user changed them.

A module reads market data and draws; it has no access to orders, accounts or positions.

If an override throws, the platform logs the exception, releases the instance ([OnDispose()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnDispose)) and shows
the error in the panel; clicking the panel, opening its settings or loading the workspace again starts a new instance
with the saved settings.

## Constructors

### PlatformModule()

 Initializes the module. The platform creates it with its parameterless constructor; the module is attached to its
panel afterwards, so do not use the platform services here.

```
protected PlatformModule()
```

## Properties

### Context

 The panel the module is shown in. Available from [OnInitialize()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInitialize) on.

```
protected IPlatformModuleContext Context { get; }
```

#### Property Value

**[IPlatformModuleContext](ATAS.Indicators.Modules.IPlatformModuleContext.md)**

#### Exceptions

**InvalidOperationException**

 The module is not attached to a panel yet.

### IsAttached

 True once the module is attached to a panel ([Context](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_Context) is available).

```
protected bool IsAttached { get; }
```

#### Property Value

**bool**

## Methods

### OnBestBidAskChanged(MarketDataArg)

 The best bid or the best ask changed ([DataType](ATAS.Indicators.MarketDataArg.md#ATAS_Indicators_MarketDataArg_DataType) tells which). The latest value is
delivered: changes that happen faster than the platform delivers them are merged.

```
protected virtual void OnBestBidAskChanged(MarketDataArg bestPrice)
```

#### Parameters

**`bestPrice` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### OnBestBidAskChanged(IPlatformModuleInstrument, MarketDataArg)

 The best bid or the best ask of an additional instrument changed; the latest value is delivered.

```
protected virtual void OnBestBidAskChanged(IPlatformModuleInstrument instrument, MarketDataArg bestPrice)
```

#### Parameters

**`instrument` [IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

**`bestPrice` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

### OnButtonClick(PlatformModuleButton)

 The user clicked a button of [Buttons](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_Buttons). For a toggle
([IsCheckable](ATAS.Indicators.Modules.PlatformModuleButton.md#ATAS_Indicators_Modules_PlatformModuleButton_IsCheckable)) the platform has already flipped
[IsChecked](ATAS.Indicators.Modules.PlatformModuleButton.md#ATAS_Indicators_Modules_PlatformModuleButton_IsChecked). The default implementation calls
[Click](ATAS.Indicators.Modules.PlatformModuleButton.md#ATAS_Indicators_Modules_PlatformModuleButton_Click).

```
protected virtual void OnButtonClick(PlatformModuleButton button)
```

#### Parameters

**`button` [PlatformModuleButton](ATAS.Indicators.Modules.PlatformModuleButton.md)**

### OnDispose()

 The platform stops using this instance: the panel was closed (also when the workspace is switched or the platform
exits), the module was stopped by an error, the tariff no longer allows custom modules, its settings were replaced
as a whole, or the assembly was reloaded. Called exactly once for every instance whose constructor completed, even
if [OnInitialize()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInitialize) was not reached or threw. Release what the module created (timers, files,
subscriptions to your own services, native resources) here; no other method is called afterwards. An exception
thrown here is logged and ignored.

```
protected virtual void OnDispose()
```

### OnInitialize()

 Called when the module is attached to its panel (once per instance), after its saved settings were restored.
[Context](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_Context) is available from here on.

```
protected virtual void OnInitialize()
```

### OnInstrumentChanged()

 Called after the panel switched to another instrument (or lost it: [Instrument](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_Instrument)
is then `null`), and once after [OnSettingsChanged()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnSettingsChanged) when an instrument is selected. Reset the
accumulated data here; the data callbacks that follow belong to the new instrument.

```
protected virtual void OnInstrumentChanged()
```

### OnInstrumentStateChanged(IPlatformModuleInstrument)

 The state of an additional instrument ([AddInstrument(string, string?, bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_AddInstrument_System_String_System_String_System_Boolean_)) changed: the platform
subscribed to its data, stopped delivering it, or delivers it again. When the instrument becomes
[Active](ATAS.Indicators.Modules.PlatformModuleInstrumentState.md#ATAS_Indicators_Modules_PlatformModuleInstrumentState_Active), its statistics and — if asked for — its whole order book
follow right after this call.

```
protected virtual void OnInstrumentStateChanged(IPlatformModuleInstrument instrument)
```

#### Parameters

**`instrument` [IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

### OnKeyDown(PlatformModuleKeyEventArgs)

 A key was pressed while the module has the keyboard focus (the user clicked it).

```
protected virtual void OnKeyDown(PlatformModuleKeyEventArgs e)
```

#### Parameters

**`e` [PlatformModuleKeyEventArgs](ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.md)**

### OnKeyUp(PlatformModuleKeyEventArgs)

 A key was released while the module has the keyboard focus.

```
protected virtual void OnKeyUp(PlatformModuleKeyEventArgs e)
```

#### Parameters

**`e` [PlatformModuleKeyEventArgs](ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.md)**

### OnMarketDepthChanged(IPlatformModuleInstrument, IReadOnlyList)

 Changed order book levels of an additional instrument added with the order book (a zero volume removes the
level). The first call after the instrument became active carries its whole book. Do not keep the list.

```
protected virtual void OnMarketDepthChanged(IPlatformModuleInstrument instrument, IReadOnlyList levels)
```

#### Parameters

**`instrument` [IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

**`levels` IReadOnlyList**

### OnMarketDepthChanged(IReadOnlyList)

 Changed order book levels ([DataType](ATAS.Indicators.MarketDataArg.md#ATAS_Indicators_MarketDataArg_DataType) is [Bid](ATAS.Indicators.MarketDataType.md#ATAS_Indicators_MarketDataType_Bid) or
[Ask](ATAS.Indicators.MarketDataType.md#ATAS_Indicators_MarketDataType_Ask); a zero volume removes the level). The first call after
[OnInstrumentChanged()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInstrumentChanged) carries the whole book of the new instrument. The book as of the delivered changes
is available through [GetDepth(bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_GetDepth_System_Boolean_). Do not keep the list: it belongs to this call.

```
protected virtual void OnMarketDepthChanged(IReadOnlyList levels)
```

#### Parameters

**`levels` IReadOnlyList**

### OnMouseClick(RenderControlMouseEventArgs)

 The user clicked the module. Set [Handled](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Handled) to suppress the panel context menu of a right click.

```
protected virtual void OnMouseClick(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

### OnMouseDown(RenderControlMouseEventArgs)

 A mouse button was pressed over the module.

```
protected virtual void OnMouseDown(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

### OnMouseLeave()

 The mouse left the module.

```
protected virtual void OnMouseLeave()
```

### OnMouseMove(RenderControlMouseEventArgs)

 The mouse moved over the module. Coordinates are relative to the client area.

```
protected virtual void OnMouseMove(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

### OnMouseUp(RenderControlMouseEventArgs)

 A mouse button was released over the module.

```
protected virtual void OnMouseUp(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

### OnMouseWheel(RenderControlMouseEventArgs)

 The mouse wheel was turned over the module ([Delta](OFT.Rendering.Control.RenderControlMouseEventArgs.md#OFT_Rendering_Control_RenderControlMouseEventArgs_Delta)).

```
protected virtual void OnMouseWheel(RenderControlMouseEventArgs e)
```

#### Parameters

**`e` [RenderControlMouseEventArgs](OFT.Rendering.Control.RenderControlMouseEventArgs.md)**

### OnNewTrades(IPlatformModuleInstrument, IReadOnlyList)

 New trades of an additional instrument, oldest first. Do not keep the list: it belongs to this call.

```
protected virtual void OnNewTrades(IPlatformModuleInstrument instrument, IReadOnlyList trades)
```

#### Parameters

**`instrument` [IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

**`trades` IReadOnlyList**

### OnNewTrades(IReadOnlyList)

 New trades of the instrument, oldest first. Do not keep the list: it belongs to this call.

```
protected virtual void OnNewTrades(IReadOnlyList trades)
```

#### Parameters

**`trades` IReadOnlyList**

### OnRender(RenderContext, Rectangle)

 Draws the module. `bounds` is the whole client area; the platform has filled it with
[BackgroundColor](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_BackgroundColor). Called for every frame — keep it cheap: compute in the data
callbacks and the timer, draw here.

```
protected abstract void OnRender(RenderContext context, Rectangle bounds)
```

#### Parameters

**`context` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

**`bounds` Rectangle**

### OnSettingsChanged()

 Called after the module settings changed (and once after [OnInitialize()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInitialize)).

```
protected virtual void OnSettingsChanged()
```

### OnSizeChanged(Size)

 The client area of the module changed its size (also called before the first [OnRender(RenderContext, Rectangle)](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnRender_OFT_Rendering_Context_RenderContext_System_Drawing_Rectangle_)).

```
protected virtual void OnSizeChanged(Size size)
```

#### Parameters

**`size` Size**

### OnSummaryChanged(InstrumentDailySummary)

 The exchange statistics of the instrument (day open/high/low, volume, previous close, …) changed. The latest value
is delivered: changes that happen faster than the platform delivers them are merged.

```
protected virtual void OnSummaryChanged(InstrumentDailySummary summary)
```

#### Parameters

**`summary` [InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)**

### OnSummaryChanged(IPlatformModuleInstrument, InstrumentDailySummary)

 The exchange statistics of an additional instrument changed; the latest value is delivered.

```
protected virtual void OnSummaryChanged(IPlatformModuleInstrument instrument, InstrumentDailySummary summary)
```

#### Parameters

**`instrument` [IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

**`summary` [InstrumentDailySummary](ATAS.Indicators.InstrumentDailySummary.md)**

### OnTimer()

 Called about ten times per second while the panel is open (also while it is hidden behind another tab).

```
protected virtual void OnTimer()
```

### Redraw()

 Asks the platform to draw a new frame; calls are merged. Does nothing before [OnInitialize()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInitialize).

```
protected void Redraw()
```
