<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators.Modules

### Classes

**[PlatformModule](ATAS.Indicators.Modules.PlatformModule.md)**

 Base class of a custom module written in a custom assembly: a panel of the classic %ATAS and a widget of %ATAS X
whose whole client area the module draws through [RenderContext](OFT.Rendering.Context.RenderContext.md) — one code base for both platforms.
Derive from it, mark the class with [PlatformModuleAttribute](ATAS.Indicators.Modules.PlatformModuleAttribute.md), give it a public parameterless constructor
and override [OnRender(RenderContext, Rectangle)](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnRender_OFT_Rendering_Context_RenderContext_System_Drawing_Rectangle_); the other hooks are optional.

Not in ATAS 8.0.15 yet: available from the next version.

**[PlatformModuleAttribute](ATAS.Indicators.Modules.PlatformModuleAttribute.md)**

 Marks a class derived from [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) as a custom module and supplies its discovery metadata.
The platform lists only modules that carry this attribute.

Not in ATAS 8.0.15 yet: available from the next version.

**[PlatformModuleButton](ATAS.Indicators.Modules.PlatformModuleButton.md)**

 A button a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) shows in the header of its panel, next to the standard buttons of the
platform. Create it, set its properties and add it to [Buttons](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_Buttons); the same code
works in %ATAS and %ATAS X. Changing a property of a button that is in the list updates the header.

Not in ATAS 8.0.15 yet: available from the next version.

**[PlatformModuleIcons](ATAS.Indicators.Modules.PlatformModuleIcons.md)**

 Ready-made icons for [Icon](ATAS.Indicators.Modules.PlatformModuleButton.md#ATAS_Indicators_Modules_PlatformModuleButton_Icon): path geometry data in a 16×16 box. Any other data of
the same form can be used instead.

Not in ATAS 8.0.15 yet: available from the next version.

**[PlatformModuleInstrumentInfo](ATAS.Indicators.Modules.PlatformModuleInstrumentInfo.md)**

 An instrument the platform knows, as [FindInstruments(string, int)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_FindInstruments_System_String_System_Int32_) returns it: what to show
to the user and the [Id](ATAS.Indicators.Modules.PlatformModuleInstrumentInfo.md#ATAS_Indicators_Modules_PlatformModuleInstrumentInfo_Id) that names exactly this instrument for
[AddInstrument(string, string?, bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_AddInstrument_System_String_System_String_System_Boolean_).

Not in ATAS 8.0.15 yet: available from the next version.

**[PlatformModuleKeyEventArgs](ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.md)**

 A key pressed or released while a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) has the keyboard focus. The same type is used in
%ATAS and %ATAS X, so a module needs no WPF or Avalonia types.

Not in ATAS 8.0.15 yet: available from the next version.

### Interfaces

**[IPlatformModuleContext](ATAS.Indicators.Modules.IPlatformModuleContext.md)**

 Read-only view of the panel (%ATAS) or widget (%ATAS X) a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) is shown in: the selected
instrument and its latest market data, the size of the client area and the drawing resources of the platform theme.
Available through [Context](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_Context) from [OnInitialize()](ATAS.Indicators.Modules.PlatformModule.md#ATAS_Indicators_Modules_PlatformModule_OnInitialize) on.

Not in ATAS 8.0.15 yet: available from the next version.

**[IPlatformModuleInstrument](ATAS.Indicators.Modules.IPlatformModuleInstrument.md)**

 An instrument a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) asked for in addition to the one selected in its panel
([AddInstrument(string, string?, bool)](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_AddInstrument_System_String_System_String_System_Boolean_)): what it is and the latest market data delivered to the module.

Not in ATAS 8.0.15 yet: available from the next version.

### Enums

**[PlatformModuleInstrumentState](ATAS.Indicators.Modules.PlatformModuleInstrumentState.md)**

 What the platform currently does with an additional instrument of a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md).

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

**[PlatformModuleStandardButtons](ATAS.Indicators.Modules.PlatformModuleStandardButtons.md)**

 The standard buttons of the panel header a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) may hide
([HiddenStandardButtons](ATAS.Indicators.Modules.IPlatformModuleContext.md#ATAS_Indicators_Modules_IPlatformModuleContext_HiddenStandardButtons)). The close button, the link group selector and — while
the module has settings — the settings button cannot be hidden. The commands stay available in the context menu of
the panel.

Not in ATAS 8.0.15 yet: available from the next version.
