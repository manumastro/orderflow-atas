<!-- Fonte: https://docs.atas.net/api/OFT.Core.IConnectorSettingsSupportInitialization.html, scaricata il 2026-11-12 -->

# Interface IConnectorSettingsSupportInitialization

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Settings that need initialization with the data folder of the connector before they are used.

```
public interface IConnectorSettingsSupportInitialization : IConnectorSettings
```

**Inherited Members**

 [IConnectorSettings.CreateConnector(string)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_CreateConnector_System_String_)

 [IConnectorSettings.ApplySettings(IDataFeedConnector)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_)

 [IConnectorSettings.CheckSupported(out string)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_CheckSupported_System_String__)

 [IConnectorSettings.HasSameCredentials(IConnectorSettings)](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_HasSameCredentials_OFT_Core_IConnectorSettings_)

 [IConnectorSettings.Type](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Type)

 [IConnectorSettings.Description](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Description)

 [IConnectorSettings.Logo](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Logo)

 [IConnectorSettings.Id](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Id)

 [IConnectorSettings.Name](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Name)

 [IConnectorSettings.DisplayName](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_DisplayName)

 [IConnectorSettings.IsMarketDataEnabled](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_IsMarketDataEnabled)

 [IConnectorSettings.IsAutoConnectEnabled](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_IsAutoConnectEnabled)

 [IConnectorSettings.IsFavorite](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_IsFavorite)

 [IConnectorSettings.Features](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Features)

 [IConnectorSettings.SettingsTypes](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_SettingsTypes)

 [IConnectorSettings.IsDemo](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_IsDemo)

 [IConnectorSettings.AccountKind](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_AccountKind)

 [IConnectorSettings.MarketDataDelayPeriod](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_MarketDataDelayPeriod)

 [IConnectorSettings.ConnectorServer](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_ConnectorServer)

 [IConnectorSettings.ConnectionMode](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_ConnectionMode)

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### Initialize(string, bool)

 Initializes the settings. The platform calls it when it creates new settings (with `throwErrors`
on), and when it restores a saved connection or clones settings (off). Saved connections are restored while the
platform starts, so keep it fast and do not wait for the network.

```
void Initialize(string dataPath, bool throwErrors)
```

#### Parameters

**`dataPath` string**

 The data folder of the connector, named after [Type](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Type); the platform creates it if needed.

**`throwErrors` bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to throw an initialization failure; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) to swallow it.
