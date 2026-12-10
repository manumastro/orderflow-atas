<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.html, scaricata il 2026-11-12 -->

# Class PlatformModuleKeyEventArgs

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Modules](ATAS.Indicators.Modules.md)

**Assembly**
ATAS.Indicators.dll

 A key pressed or released while a [PlatformModule](ATAS.Indicators.Modules.PlatformModule.md) has the keyboard focus. The same type is used in
%ATAS and %ATAS X, so a module needs no WPF or Avalonia types.

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class PlatformModuleKeyEventArgs : EventArgs
```

**Inheritance**

 object

 EventArgs

 PlatformModuleKeyEventArgs

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### PlatformModuleKeyEventArgs(string, RenderControlKeyModifiers)

 Initializes the arguments of a key press.

```
public PlatformModuleKeyEventArgs(string key, RenderControlKeyModifiers modifiers)
```

#### Parameters

**`key` string**

 The pressed key ([Key](ATAS.Indicators.Modules.PlatformModuleKeyEventArgs.md#ATAS_Indicators_Modules_PlatformModuleKeyEventArgs_Key)).

**`modifiers` [RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

 The modifier keys held down.

## Properties

### Alt

 True if Alt is held down.

```
public bool Alt { get; }
```

#### Property Value

**bool**

### Control

 True if Ctrl is held down.

```
public bool Control { get; }
```

#### Property Value

**bool**

### Handled

 Set to `true` if the module handled the key: the platform then does not process it further.

```
public bool Handled { get; set; }
```

#### Property Value

**bool**

### Key

 The name of the key as in the `Key` enumerations of WPF and Avalonia, which agree on it: `"A"`…`"Z"`,
`"D0"`…`"D9"` (digits of the main keyboard), `"NumPad0"`…, `"F1"`…, `"Left"`,
`"Right"`, `"Up"`, `"Down"`, `"Enter"`, `"Escape"`, `"Space"`, `"Back"`,
`"Delete"`, `"Tab"`, `"Home"`, `"End"`, `"PageUp"`, `"PageDown"`, `"Add"`,
`"Subtract"`…

```
public string Key { get; }
```

#### Property Value

**string**

### Modifiers

 The modifier keys held down.

```
public RenderControlKeyModifiers Modifiers { get; }
```

#### Property Value

**[RenderControlKeyModifiers](OFT.Rendering.Control.RenderControlKeyModifiers.md)**

### Shift

 True if Shift is held down.

```
public bool Shift { get; }
```

#### Property Value

**bool**
