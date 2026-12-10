<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IPriceFormatter.html, scaricata il 2026-11-12 -->

# Interface IPriceFormatter

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Exposes the subset of trading-entity properties required to format prices and derive
instrument classification (US bonds, MOEX futures).
Implemented by [Security](ATAS.DataFeedsCore.Security.md) directly and by `OFT.Platform.Models.Instrument`
via explicit interface implementation.

Added in ATAS 8.0.15.

```
public interface IPriceFormatter
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.IsUsBond(IPriceFormatter)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_IsUsBond_ATAS_DataFeedsCore_IPriceFormatter_)

 [Extensions.PriceToFormat(IPriceFormatter, decimal?)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_PriceToFormat_ATAS_DataFeedsCore_IPriceFormatter_System_Nullable_System_Decimal__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Properties

### Code

 Code of the instrument.

```
string Code { get; }
```

#### Property Value

**string**

### Digits

 Number of decimal places used to display prices.

```
int Digits { get; }
```

#### Property Value

**int**

### Exchange

 Code of the exchange of the instrument.

```
string Exchange { get; }
```

#### Property Value

**string**

### TickCost

 Cost of one [TickSize](ATAS.DataFeedsCore.IPriceFormatter.md#ATAS_DataFeedsCore_IPriceFormatter_TickSize) price step, in money.

```
decimal TickCost { get; }
```

#### Property Value

**decimal**

### TickSize

 Minimum price step.

```
decimal TickSize { get; }
```

#### Property Value

**decimal**
