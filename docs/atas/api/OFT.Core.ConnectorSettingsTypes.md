<!-- Fonte: https://docs.atas.net/api/OFT.Core.ConnectorSettingsTypes.html, scaricata il 2026-11-12 -->

# Enum ConnectorSettingsTypes

**Namespace**
OFT.[Core](OFT.Core.md)

**Assembly**
ATAS.DataFeedsCore.dll

 How the connection settings are edited, reported by [SettingsTypes](OFT.Core.IConnectorSettings.md#OFT_Core_IConnectorSettings_SettingsTypes). The platform
compares the whole value with one of the members; do not combine them.

```
[Flags]
public enum ConnectorSettingsTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No settings window: the settings button of the connection is disabled, and a new connection is added without a settings step.

**`Description = 1`**

 The settings window shows only the description of the connector, with no editable properties.

**`Properties = 2`**

 The settings window shows the public properties of the settings class for editing. The default of [BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md).
