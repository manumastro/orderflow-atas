<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.SecurityRoute.html, scaricata il 2026-11-12 -->

# Class SecurityRoute

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Rule of [SecurityRoutes](ATAS.DataFeedsCore.TradingOptions.md#ATAS_DataFeedsCore_TradingOptions_SecurityRoutes) that routes orders for securities matching [Code](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Code) and
[Exchange](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Exchange) to the real account [Account](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_Account). `*` in the code or exchange matches any value.

```
public class SecurityRoute
```

**Inheritance**

 object

 SecurityRoute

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

### SecurityRoute()

```
public SecurityRoute()
```

## Properties

### Account

 Gets or sets the real account that receives the routed orders.

```
public string Account { get; set; }
```

#### Property Value

**string**

### Code

 Gets or sets the security code the rule applies to (case-sensitive); `*`, the default, matches any code.

```
public string Code { get; set; }
```

#### Property Value

**string**

### Exchange

 Gets or sets the exchange the rule applies to (case-sensitive); `*`, the default, matches any exchange.

```
public string Exchange { get; set; }
```

#### Property Value

**string**

### Name

 Gets the display name of the rule: `Code@Exchange`.

```
[Browsable(false)]
public string Name { get; }
```

#### Property Value

**string**

### TradingOptionsId

 Gets or sets the identifier of the trading options the rule belongs to.

```
[Browsable(false)]
public long TradingOptionsId { get; set; }
```

#### Property Value

**long**

## Methods

### OnPropertyChanged(string)

 Raises the [PropertyChanged](ATAS.DataFeedsCore.SecurityRoute.md#ATAS_DataFeedsCore_SecurityRoute_PropertyChanged) event.

```
protected virtual void OnPropertyChanged(string propertyName)
```

#### Parameters

**`propertyName` string**

 The name of the changed property.

## Events

### PropertyChanged

 Occurs when a property value changes.

Added in ATAS 8.0.15.

```
public event PropertyChangedEventHandler? PropertyChanged
```

#### Event Type

**PropertyChangedEventHandler**
