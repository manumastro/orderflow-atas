<!-- Fonte: https://docs.atas.net/api/OFT.Core.html, scaricata il 2026-11-12 -->

# Namespace OFT.Core

### Classes

**[BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md)**

 Base of the connection settings: reads [Type](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Type), [Description](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Description) and [Logo](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_Logo) from the
attributes of the settings class, copies the common settings to the connector and raises
[PropertyChanged](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_PropertyChanged). A connector derives its settings from [BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md).

**[BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md)**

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

### Interfaces

**[IConnectorSettings](OFT.Core.IConnectorSettings.md)**

 The settings of one connection: what the connections list and the "Add connection" dialog show, the values the
user edits and that are saved with the connection, and the factory of its connector. Derive from
[BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md) instead of implementing this interface directly.

**[IConnectorSettingsSupportInitialization](OFT.Core.IConnectorSettingsSupportInitialization.md)**

 Settings that need initialization with the data folder of the connector before they are used.

**[ILoginPasswordConnectorSettings](OFT.Core.ILoginPasswordConnectorSettings.md)**

 Settings of a connection that logs in with a login and a password; the platform shows the standard login fields
for it, and [DisplayName](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_DisplayName) falls back to the login.

### Enums

**[ConnectorFeatures](OFT.Core.ConnectorFeatures.md)**

 What a connection supports, reported by [Features](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_Features). Third-party connectors are
market data only: they report [MarketData](OFT.Core.ConnectorFeatures.md#OFT_Core_ConnectorFeatures_MarketData), because trading through them is not supported.

**[ConnectorSettingsTypes](OFT.Core.ConnectorSettingsTypes.md)**

 How the connection settings are edited, reported by [SettingsTypes](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_SettingsTypes). The platform
compares the whole value with one of the members; do not combine them.
