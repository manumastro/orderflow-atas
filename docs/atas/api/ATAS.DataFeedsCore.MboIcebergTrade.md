<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboIcebergTrade.html, scaricata il 2026-11-12 -->

# Class MboIcebergTrade

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Fill of an iceberg order, either passive or as the aggressor.

Added in ATAS 8.0.15.

```
public sealed class MboIcebergTrade
```

**Inheritance**

 object

 MboIcebergTrade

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

### MboIcebergTrade()

```
public MboIcebergTrade()
```

## Properties

### AggressorOrderId

 Gets or sets the aggressor order id of a passive fill; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for fills where the iceberg order
was the aggressor or when the feed does not provide it.

```
public long? AggressorOrderId { get; set; }
```

#### Property Value

**long?**

### Direction

 Gets or sets the aggressor side of the fill.

```
public TradeDirection Direction { get; set; }
```

#### Property Value

**[TradeDirection](ATAS.DataFeedsCore.TradeDirection.md)**

### Ms

 Gets or sets the time of the fill, in milliseconds since the Unix epoch (UTC).

```
public long Ms { get; set; }
```

#### Property Value

**long**

### OrderKey

 Gets or sets the UTC System.DateTime.Ticks of the fill time; orders updates and fills within one millisecond.

```
public long OrderKey { get; set; }
```

#### Property Value

**long**

### Price

 Gets or sets the fill price.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### RelatedOrderId

 Gets or sets the passive order id of a fill where the iceberg order was the aggressor; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for
passive fills or when the feed does not provide it.

```
public long? RelatedOrderId { get; set; }
```

#### Property Value

**long?**

### Volume

 Gets or sets the fill volume.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**
