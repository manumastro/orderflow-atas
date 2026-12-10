<!-- Fonte: https://docs.atas.net/api/OFT.Core.ILoginPasswordConnectorSettings.html, scaricata il 2026-11-12 -->

# Interface ILoginPasswordConnectorSettings

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Settings of a connection that logs in with a login and a password; the platform shows the standard login fields
for it, and [DisplayName](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_DisplayName) falls back to the login.

```
public interface ILoginPasswordConnectorSettings : IConnectorSettings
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

## Properties

### Login

 The login of the account.

```
string Login { get; set; }
```

#### Property Value

**string**

### Password

 The password of the account.

```
SecureString Password { get; set; }
```

#### Property Value

**SecureString**

### UsePlatformLogin

 Whether the connection logs in with the ATAS account: when [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool), the platform copies the login
and password of the ATAS account to [Login](OFT.Core.ILoginPasswordConnectorSettings.md#OFT_Core_ILoginPasswordConnectorSettings_Login) and [Password](OFT.Core.ILoginPasswordConnectorSettings.md#OFT_Core_ILoginPasswordConnectorSettings_Password) when the settings are created,
added, restored or cloned. [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) by default.

```
bool UsePlatformLogin { get; }
```

#### Property Value

**bool**
