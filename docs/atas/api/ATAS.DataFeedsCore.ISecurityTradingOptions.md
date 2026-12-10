<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ISecurityTradingOptions.html, scaricata il 2026-11-12 -->

# Interface ISecurityTradingOptions

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents an interface for providing trading options related to a security or trading connector.

```
public interface ISecurityTradingOptions
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.CreateExtendedOptions(ISecurityTradingOptions, OrderTypes)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_CreateExtendedOptions_ATAS_DataFeedsCore_ISecurityTradingOptions_ATAS_DataFeedsCore_OrderTypes_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### TimeInForce

 Gets a value which contains all possible TimeInForce values supported by the connector when opening an order.

```
TimeInForce TimeInForce { get; }
```

#### Property Value

**[TimeInForce](ATAS.DataFeedsCore.TimeInForce.md)**

### TriggerPriceTypes

 Gets a value which contains all possible TriggerPriceTypes when opening a conditional order by the connector.

```
TriggerPriceType TriggerPriceTypes { get; }
```

#### Property Value

**[TriggerPriceType](ATAS.DataFeedsCore.TriggerPriceType.md)**

## Methods

### CreateConditionalLimitOrderFlagsObject()

 Gets an object of all possible conditional limit (stop) order options passed as [ExtendedOptions](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtendedOptions).

```
OrderExtendedOptions? CreateConditionalLimitOrderFlagsObject()
```

#### Returns

**[OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

### CreateConditionalMarketOrderFlagsObject()

 Gets an object of all possible conditional market (stop) order options passed as [ExtendedOptions](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtendedOptions).

```
OrderExtendedOptions? CreateConditionalMarketOrderFlagsObject()
```

#### Returns

**[OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

### CreateLimitOrderFlagsObject()

 Gets an object of all possible limit order options passed as [ExtendedOptions](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtendedOptions).

```
OrderExtendedOptions? CreateLimitOrderFlagsObject()
```

#### Returns

**[OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**

### CreateMarketOrderFlagsObject()

 Gets an object of all possible marker order options passed as [ExtendedOptions](ATAS.DataFeedsCore.Order.md#ATAS_DataFeedsCore_Order_ExtendedOptions).

```
OrderExtendedOptions? CreateMarketOrderFlagsObject()
```

#### Returns

**[OrderExtendedOptions](ATAS.DataFeedsCore.OrderExtendedOptions.md)**
