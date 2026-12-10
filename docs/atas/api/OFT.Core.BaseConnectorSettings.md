<!-- Fonte: https://docs.atas.net/api/OFT.Core.BaseConnectorSettings.html, scaricata il 2026-11-12 -->

# Class BaseConnectorSettings

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Base of the connection settings: reads [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type), [Description](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Description) and [Logo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Logo) from the
attributes of the settings class, copies the common settings to the connector and raises
[PropertyChanged](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_PropertyChanged). A connector derives its settings from [BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md).

```
public abstract class BaseConnectorSettings : IConnectorSettings
```

**Inheritance**

 object

 BaseConnectorSettings

**Implements**

 [IConnectorSettings](OFT.Core.IConnectorSettings.md)

**Derived**

 [BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md)<T, TSelf>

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

### BaseConnectorSettings()

 Initializes the settings: generates a new [Id](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Id), reads [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type), [Description](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Description)
and [Logo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Logo) from the attributes of the settings class, enables market data and
[AllowUpdatePositionsPnL](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_AllowUpdatePositionsPnL), and disables automatic connection. The platform calls the public
parameterless constructor of the derived class when it creates new settings and when it restores a saved
connection while starting, so keep the constructor fast.

```
protected BaseConnectorSettings()
```

## Properties

### AccountKind

 Derived from the connector category: simulators and prop connections are kinds of their own, the
rest is live or demo by [IsDemo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsDemo).

Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public virtual AccountKind AccountKind { get; }
```

#### Property Value

**[AccountKind](ATAS.DataFeedsCore.AccountKind.md)**

### AllowUpdatePositionsPnL

 Whether the best bid/ask updates recalculate the open PnL of the positions; [ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_) copies it
to [AllowUpdatePositionsPnL](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_AllowUpdatePositionsPnL). [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default. Trading-only:
third-party connectors have no positions.

```
[Browsable(false)]
public bool AllowUpdatePositionsPnL { get; set; }
```

#### Property Value

**bool**

### ConnectionMode

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public virtual string? ConnectionMode { get; }
```

#### Property Value

**string**

### ConnectorServer

 Added in ATAS 8.0.15.

```
[Browsable(false)]
public virtual string? ConnectorServer { get; }
```

#### Property Value

**string**

### Description

 Description of the connector shown in the "Add connection" dialog and the settings window: the
System.ComponentModel.DescriptionAttribute of the settings class, or an empty string without it.

```
[Browsable(false)]
public string Description { get; }
```

#### Property Value

**string**

### DisplayName

 User-facing connection name: [Name](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Name) when set, otherwise a
connector-specific fallback (e.g. the login).

Not in ATAS 8.0.15 yet: available from the next version.

```
[Display(Order = 1, GroupName = "Common", Name = "ConnectionName", Description = "ConnectionNameDescription", ResourceType = typeof(Strings))]
public virtual string DisplayName { get; set; }
```

#### Property Value

**string**

### Features

 What the connection supports. Mandatory: a third-party connector returns
[MarketData](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_MarketData); trading through third-party connectors is not supported, so do not
add [Executions](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_Executions), [StopOrders](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_StopOrders) or
[OcoOrders](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_OcoOrders).

```
[Browsable(false)]
public abstract ConnectorFeatures Features { get; }
```

#### Property Value

**[ConnectorFeatures](OFT.Core.ConnectorFeatures.md)**

### Id

 Unique identifier of the connection. [BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md) generates a new one in its constructor.

```
[Browsable(false)]
public Guid Id { get; set; }
```

#### Property Value

**Guid**

### IsAutoConnectEnabled

 Whether the platform connects this connection automatically when it starts.

```
[Browsable(false)]
public bool IsAutoConnectEnabled { get; set; }
```

#### Property Value

**bool**

#### Remarks

 [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

### IsDemo

 Indicates that the connector uses a test (demo) environment; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default. Used for
telemetry and for [AccountKind](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_AccountKind).

```
[Browsable(false)]
public virtual bool IsDemo { get; }
```

#### Property Value

**bool**

### IsFavorite

 Not in ATAS 8.0.15 yet: available from the next version.

```
[Browsable(false)]
public bool IsFavorite { get; set; }
```

#### Property Value

**bool**

### IsMarketDataEnabled

 Whether the connector raises market data (trades, best bid/ask, order book): [ApplySettings(IDataFeedConnector)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_) copies it
to [MarketDataStreamEnabled](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_MarketDataStreamEnabled).

```
[Browsable(false)]
public bool IsMarketDataEnabled { get; set; }
```

#### Property Value

**bool**

#### Remarks

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

### Logo

 Resource URI of the connector logo, from the `LogoAttribute` of the settings class; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) without it.

```
[Browsable(false)]
public Uri Logo { get; }
```

#### Property Value

**Uri**

### MarketDataDelayPeriod

 Delay of the market data of this connection; [ApplySettings(IDataFeedConnector)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_) copies it to
[MarketDataDelayPeriod](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_MarketDataDelayPeriod). [BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md) returns
[Realtime](ATAS.DataFeedsCore.MarketDataDelayPeriods.md#ATAS_DataFeedsCore_MarketDataDelayPeriods_Realtime).

```
[Browsable(false)]
public virtual MarketDataDelayPeriods MarketDataDelayPeriod { get; }
```

#### Property Value

**[MarketDataDelayPeriods](ATAS.DataFeedsCore.MarketDataDelayPeriods.md)**

### Name

 Name the user gave the connection; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) or empty until the user names it. Show
[DisplayName](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_DisplayName) instead.

```
[Browsable(false)]
public string Name { get; set; }
```

#### Property Value

**string**

### RefreshSecuritiesTime

 Local time of day of the daily refresh of the security list while connected; [ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_) copies
it to [RefreshSecuritiesTime](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_RefreshSecuritiesTime). [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) (the default) turns the
refresh off.

```
[Browsable(false)]
public TimeOnly? RefreshSecuritiesTime { get; set; }
```

#### Property Value

**TimeOnly?**

### SettingsTypes

 How the connection settings are edited; [Properties](OFT.Core.ConnectorSettingsTypes.md#OFT_Core_ConnectorSettingsTypes_Properties) by default. Override it
only when the connection has no editable properties.

```
[Browsable(false)]
public virtual ConnectorSettingsTypes SettingsTypes { get; }
```

#### Property Value

**[ConnectorSettingsTypes](OFT.Core.ConnectorSettingsTypes.md)**

### Type

 Name of the connector type: the System.ComponentModel.DisplayNameAttribute of the settings class, or the class name
without it; set by the constructor. It identifies the connector, and the data folder of the connector is named
after it. Not saved with the connection.

```
[Browsable(false)]
public string Type { get; set; }
```

#### Property Value

**string**

## Methods

### ApplySettings(IDataFeedConnector)

 Copies [IsMarketDataEnabled](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsMarketDataEnabled), [AllowUpdatePositionsPnL](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_AllowUpdatePositionsPnL), [MarketDataDelayPeriod](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_MarketDataDelayPeriod)
and [RefreshSecuritiesTime](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_RefreshSecuritiesTime) to the connector, then calls [OnApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_OnApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_). The platform
calls it after the connector is created and after every change of the settings.

```
public void ApplySettings(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector of this connection.

#### Exceptions

**ArgumentNullException**

 `connector` is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).

### CheckSupported(out string?)

 Checks if connector is supported on this machine

```
public virtual bool CheckSupported(out string? errorMessage)
```

#### Parameters

**`errorMessage` string**

 Null if supported otherwise contains error text

#### Returns

**bool**

 true if no problems detected, false if not supported

### CompareCredentials(IConnectorSettings)

 Compares credentials with another connector of the same type.
The caller ([HasSameCredentials(IConnectorSettings)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_HasSameCredentials_OFT_Core_IConnectorSettings_)) already guarantees that `other` is the same [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type).

Override examples:

- Login-based: `=> this.HaveSameLogin(other);`
- Key-based: `=> Key.HaveSameValue(other.Key);`
- No credentials: `=> false;`

Added in ATAS 8.0.15.

```
protected abstract bool CompareCredentials(IConnectorSettings other)
```

#### Parameters

**`other` [IConnectorSettings](OFT.Core.IConnectorSettings.md)**

#### Returns

**bool**

### CreateConnector(string)

 Creates the connector with [OnCreateConnector(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_OnCreateConnector_System_String_), sets its [DataPath](ATAS.DataFeedsCore.IDataFeedConnector.md#ATAS_DataFeedsCore_IDataFeedConnector_DataPath)
and applies the settings to it ([ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_)).

```
public IDataFeedConnector CreateConnector(string dataPath)
```

#### Parameters

**`dataPath` string**

 The data folder of the connector, named after [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type); the platform creates it if needed.

#### Returns

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The new connector.

### GetCategory()

 Category of this settings type: the class-level System.ComponentModel.CategoryAttribute, or the group name of
a System.ComponentModel.DataAnnotations.DisplayAttribute. Null when the type declares neither.

Not in ATAS 8.0.15 yet: available from the next version.

```
protected string? GetCategory()
```

#### Returns

**string**

### HasSameCredentials(IConnectorSettings)

 Added in ATAS 8.0.15.

```
public bool HasSameCredentials(IConnectorSettings other)
```

#### Parameters

**`other` [IConnectorSettings](OFT.Core.IConnectorSettings.md)**

#### Returns

**bool**

### OnApplySettings(IDataFeedConnector)

 Copies the settings of the derived class to the connector; called by [ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_) after the
common settings. [BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md) forwards it to its typed overload.

```
protected abstract void OnApplySettings(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector of this connection.

### OnCreateConnector(string)

 Creates the connector instance; [CreateConnector(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CreateConnector_System_String_) then sets its data path and applies the settings.
[BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md) creates a `new T()`.

```
protected abstract IDataFeedConnector OnCreateConnector(string dataPath)
```

#### Parameters

**`dataPath` string**

 The data folder of the connector.

#### Returns

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The new connector.

### RaisePropertyChanged(string)

 Raises [PropertyChanged](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_PropertyChanged) for a property.

```
protected void RaisePropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the changed property.

### SetProperty(ref TValue, TValue, string, Action?)

 Stores a new property value and, when it differs from the old one (by object.Equals(object, object)),
raises [PropertyChanged](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_PropertyChanged) and then calls `onChanged`.

Added in ATAS 8.0.15.

```
protected bool SetProperty(ref TValue storage, TValue newValue, string propertyName, Action? onChanged = null)
```

#### Parameters

**`storage` TValue**

 The backing field of the property.

**`newValue` TValue**

 The new value.

**`propertyName` string**

 The name of the property.

**`onChanged` Action**

 Called with the old and the new value after the change; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for none.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the value changed; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

#### Type Parameters

**`TValue`**

 The type of the property.

### ToString()

 Returns the [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type) of the connector.

```
public override string ToString()
```

#### Returns

**string**

 The [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type).

## Events

### PropertyChanged

 Occurs when a property value changes; raised by [SetProperty(ref TValue, TValue, string, Action?)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_SetProperty__1___0____0_System_String_System_Action___0___0__) and [RaisePropertyChanged(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_RaisePropertyChanged_System_String_).

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
