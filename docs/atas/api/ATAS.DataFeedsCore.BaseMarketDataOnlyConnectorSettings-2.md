<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.BaseMarketDataOnlyConnectorSettings-2.html, scaricata il 2026-11-12 -->

# Class BaseMarketDataOnlyConnectorSettings

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Base settings of a connector that supports market-data-only connections. While the user has not entered a custom connection name,
the name follows the settings, for example `Bybit Only Market Data`.

Added in ATAS 8.0.15.

```
public abstract class BaseMarketDataOnlyConnectorSettings : BaseConnectorSettings, IConnectorSettings, ISupportMarketDataOnly where T : class, IDataFeedConnector, new() where TSelf : BaseMarketDataOnlyConnectorSettings
```

#### Type Parameters

**`T`**

 The connector type.

**`TSelf`**

 The settings type itself.

**Inheritance**

 object

 [BaseConnectorSettings](OFT.Core.BaseConnectorSettings.md)

 [BaseConnectorSettings](OFT.Core.BaseConnectorSettings-2.md)<T, TSelf>

 BaseMarketDataOnlyConnectorSettings<T, TSelf>

**Implements**

 [IConnectorSettings](OFT.Core.IConnectorSettings.md)

 [ISupportMarketDataOnly](ATAS.DataFeedsCore.ISupportMarketDataOnly.md)

**Inherited Members**

 [BaseConnectorSettings.CreateConnector(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CreateConnector_System_String_)

 [BaseConnectorSettings.ApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_)

 [BaseConnectorSettings.CheckSupported(out string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CheckSupported_System_String__)

 [BaseConnectorSettings.HasSameCredentials(IConnectorSettings)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_HasSameCredentials_OFT_Core_IConnectorSettings_)

 [BaseConnectorSettings.ToString()](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_ToString)

 [BaseConnectorSettings.GetCategory()](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_GetCategory)

 [BaseConnectorSettings.CompareCredentials(IConnectorSettings)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_CompareCredentials_OFT_Core_IConnectorSettings_)

 [BaseConnectorSettings.OnCreateConnector(string)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_OnCreateConnector_System_String_)

 [BaseConnectorSettings.OnApplySettings(IDataFeedConnector)](OFT.Core.BaseConnectorSettings.md#OFT_Core_BaseConnectorSettings_OnApplySettings_ATAS_DataFeedsCore_IDataFeedConnector_)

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

### BaseMarketDataOnlyConnectorSettings()

```
protected BaseMarketDataOnlyConnectorSettings()
```

## Fields

### OnlyMarketDataNamePart

 The part added to the connection name of a market-data-only connection. Intentionally not localized: the composed
value is persisted as the connection name.

Not in ATAS 8.0.15 yet: available from the next version.

```
protected const string OnlyMarketDataNamePart = "Only Market Data"
```

#### Field Value

**string**

## Properties

### MarketDataOnly

 Gets or sets whether the connection is used for market data only.

```
[Browsable(false)]
public bool MarketDataOnly { get; set; }
```

#### Property Value

**bool**

## Methods

### ComposeAutoName()

 Suggested connection name for the current settings state, e.g. "Binance Futures, Spot"
or "Bybit Only Market Data" (PLAT-4563). Applied only while the user has not entered
a custom name.

Not in ATAS 8.0.15 yet: available from the next version.

```
protected virtual string ComposeAutoName()
```

#### Returns

**string**

### SetPropertyWithAutoName(ref TValue, TValue, string)

 Sets the property and refreshes the auto-generated connection name when the current
name is empty or equals the name generated for the previous state; a custom
user-entered name is never touched.

Not in ATAS 8.0.15 yet: available from the next version.

```
protected bool SetPropertyWithAutoName(ref TValue storage, TValue newValue, string propertyName)
```

#### Parameters

**`storage` TValue**

**`newValue` TValue**

**`propertyName` string**

#### Returns

**bool**

#### Type Parameters

**`TValue`**
