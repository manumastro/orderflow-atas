<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.IOptionsDataFeed.html, scaricata il 2026-11-12 -->

# Interface IOptionsDataFeed

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Implemented by a connector that can look up option series and option contracts for the options board.

```
public interface IOptionsDataFeed
```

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

### IsOptionsDataUnavailable

 True when this connection cannot serve options data although its connector type can, e.g. a Rithmic
connection without market data: the lookups and the quotes of options need the market data plant.
The options API then does not take the connector as an options source. Negative, so that
implementations and test doubles that do not know the member keep serving options.

Added in ATAS 8.0.15.

```
bool IsOptionsDataUnavailable { get; }
```

#### Property Value

**bool**

## Methods

### GetOptionSeriesAsync(Security)

 Gets the option series available for an underlying instrument.

```
Task> GetOptionSeriesAsync(Security security)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

 The underlying instrument.

#### Returns

**Task>**

 The option series of the instrument.

### GetOptionSeriesAsync(Security, CancellationToken)

 Cancellable overload. The default implementation ignores the token,
so existing connectors stay source- and binary-compatible;
connectors should override it to abort the in-flight request.

Added in ATAS 8.0.15.

```
Task> GetOptionSeriesAsync(Security security, CancellationToken cancellationToken)
```

#### Parameters

**`security` [Security](ATAS.DataFeedsCore.Security.md)**

**`cancellationToken` CancellationToken**

#### Returns

**Task>**

### GetOptionsAsync(OptionSeries)

 Gets the option contracts of a series returned by [GetOptionSeriesAsync(Security)](ATAS.DataFeedsCore.IOptionsDataFeed.md#ATAS_DataFeedsCore_IOptionsDataFeed_GetOptionSeriesAsync_ATAS_DataFeedsCore_Security_).

```
Task> GetOptionsAsync(OptionSeries series)
```

#### Parameters

**`series` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

 The option series.

#### Returns

**Task>**

 The securities of the options of the series.

### GetOptionsAsync(OptionSeries, CancellationToken)

 Added in ATAS 8.0.15.

```
Task> GetOptionsAsync(OptionSeries series, CancellationToken cancellationToken)
```

#### Parameters

**`series` [OptionSeries](ATAS.DataFeedsCore.OptionSeries.md)**

**`cancellationToken` CancellationToken**

#### Returns

**Task>**
