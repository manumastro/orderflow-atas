<!-- Fonte: https://docs.atas.net/api/OFT.Core.BaseConnectorSettings-2.html, scaricata il 2026-11-12 -->

# Class BaseConnectorSettings

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 The base class of the settings of a connector. The platform finds a public non-abstract settings class with a
public parameterless constructor and creates the connector through it. A derived class must override
[Features](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Features), [OnApplySettings(T)](OFT.Core.BaseConnectorSettings-2.md#OFT_Core_BaseConnectorSettings_2_OnApplySettings__0_) and
[CompareCredentials(TSelf)](OFT.Core.BaseConnectorSettings-2.md#OFT_Core_BaseConnectorSettings_2_CompareCredentials__1_), and can override [CheckSupported(out string?)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CheckSupported_System_String__)
and [SettingsTypes](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_SettingsTypes). Its System.ComponentModel.DisplayNameAttribute is the connector
name and must be unique; System.ComponentModel.DescriptionAttribute and System.ComponentModel.CategoryAttribute set the text and
the group in the "Add connection" dialog. Its public properties are shown in the connection settings and saved
with the connection as JSON. Third-party connectors provide market data only; trading through them is not
supported.

Added in ATAS 8.0.15.

```
public abstract class BaseConnectorSettings : BaseConnectorSettings, IConnectorSettings where T : class, IDataFeedConnector, new() where TSelf : BaseConnectorSettings
```

#### Type Parameters

**`T`**

 The connector type; the settings create it with its parameterless constructor.

**`TSelf`**

 The derived settings class itself.

**Inheritance**

 object

 [BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md)

 BaseConnectorSettings<T, TSelf>

**Implements**

 [IConnectorSettings](OFT.Core.IConnectorSettings.md)

**Derived**

 [BaseMarketDataOnlyConnectorSettings](ATAS.DataFeedsCore.BaseMarketDataOnlyConnectorSettings-2.md)

**Inherited Members**

 [BaseConnectorSettings.CreateConnector(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CreateConnector_System_String_)

 [BaseConnectorSettings.ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_)

 [BaseConnectorSettings.CheckSupported(out string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CheckSupported_System_String__)

 [BaseConnectorSettings.HasSameCredentials(IConnectorSettings)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_HasSameCredentials_OFT_Core_IConnectorSettings_)

 [BaseConnectorSettings.ToString()](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ToString)

 [BaseConnectorSettings.GetCategory()](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_GetCategory)

 [BaseConnectorSettings.RaisePropertyChanged(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_RaisePropertyChanged_System_String_)

 [BaseConnectorSettings.SetProperty(ref TValue, TValue, string, Action)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_SetProperty__1___0____0_System_String_System_Action___0___0__)

 [BaseConnectorSettings.Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type)

 [BaseConnectorSettings.Description](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Description)

 [BaseConnectorSettings.Logo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Logo)

 [BaseConnectorSettings.Id](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Id)

 [BaseConnectorSettings.DisplayName](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_DisplayName)

 [BaseConnectorSettings.Name](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Name)

 [BaseConnectorSettings.IsMarketDataEnabled](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsMarketDataEnabled)

 [BaseConnectorSettings.IsAutoConnectEnabled](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsAutoConnectEnabled)

 [BaseConnectorSettings.IsFavorite](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsFavorite)

 [BaseConnectorSettings.AllowUpdatePositionsPnL](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_AllowUpdatePositionsPnL)

 [BaseConnectorSettings.RefreshSecuritiesTime](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_RefreshSecuritiesTime)

 [BaseConnectorSettings.Features](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Features)

 [BaseConnectorSettings.SettingsTypes](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_SettingsTypes)

 [BaseConnectorSettings.IsDemo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_IsDemo)

 [BaseConnectorSettings.AccountKind](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_AccountKind)

 [BaseConnectorSettings.MarketDataDelayPeriod](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_MarketDataDelayPeriod)

 [BaseConnectorSettings.ConnectorServer](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ConnectorServer)

 [BaseConnectorSettings.ConnectionMode](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ConnectionMode)

 [BaseConnectorSettings.PropertyChanged](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_PropertyChanged)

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

```
protected BaseConnectorSettings()
```

## Methods

### CompareCredentials(IConnectorSettings)

 Calls [CompareCredentials(TSelf)](OFT.Core.BaseConnectorSettings-2.md#OFT_Core_BaseConnectorSettings_2_CompareCredentials__1_) with the typed settings.

```
protected override sealed bool CompareCredentials(IConnectorSettings other)
```

#### Parameters

**`other` [IConnectorSettings](OFT.Core.IConnectorSettings.md)**

 Settings of the same type.

#### Returns

**bool**

 The result of [CompareCredentials(TSelf)](OFT.Core.BaseConnectorSettings-2.md#OFT_Core_BaseConnectorSettings_2_CompareCredentials__1_).

### CompareCredentials(TSelf)

 Returns [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if both connections use the same account: the platform does not connect two such
connections at once. Mandatory; return [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the connection has no credentials.

```
protected abstract bool CompareCredentials(TSelf other)
```

#### Parameters

**`other` TSelf**

 Settings of the same type.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) if the credentials are the same; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### OnApplySettings(IDataFeedConnector)

 Calls [OnApplySettings(T)](OFT.Core.BaseConnectorSettings-2.md#OFT_Core_BaseConnectorSettings_2_OnApplySettings__0_) with the typed connector.

```
protected override void OnApplySettings(IDataFeedConnector connector)
```

#### Parameters

**`connector` [IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The connector of this connection.

#### Exceptions

**InvalidOperationException**

 `connector` is not a `T`.

### OnApplySettings(T)

 Copies the settings of the derived class to the connector. Mandatory. The platform calls it after the connector
is created and after every change of the settings; changed settings whose application throws are not saved.
It also runs while the platform starts, so keep it fast and free of I/O.

```
protected abstract void OnApplySettings(T connector)
```

#### Parameters

**`connector` T**

 The connector of this connection.

### OnCreateConnector(string)

 Creates the connector with the parameterless constructor of `T`.

```
protected override IDataFeedConnector OnCreateConnector(string dataPath)
```

#### Parameters

**`dataPath` string**

 The data folder of the connector; not used here.

#### Returns

**[IDataFeedConnector](ATAS.DataFeedsCore.IDataFeedConnector.md)**

 The new connector.
