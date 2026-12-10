<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.MboIcebergOrderEvent.html, scaricata il 2026-11-12 -->

# Class MboIcebergOrderEvent

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Order book update of an iceberg order.

Added in ATAS 8.0.15.

```
public sealed class MboIcebergOrderEvent
```

**Inheritance**

 object

 MboIcebergOrderEvent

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

### MboIcebergOrderEvent()

```
public MboIcebergOrderEvent()
```

## Properties

### Ms

 Gets or sets the time of the update, in milliseconds since the Unix epoch (UTC).

```
public long Ms { get; set; }
```

#### Property Value

**long**

### OrderKey

 Gets or sets the UTC System.DateTime.Ticks of the update time; orders updates and fills within one millisecond.

```
public long OrderKey { get; set; }
```

#### Property Value

**long**

### Price

 Gets or sets the order price reported by the update.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Priority

 Gets or sets the queue priority reported by the update.

```
public long Priority { get; set; }
```

#### Property Value

**long**

### Type

 Gets or sets the kind of the update.

```
public MboOrderUpdateType Type { get; set; }
```

#### Property Value

**[MboOrderUpdateType](ATAS.DataFeedsCore.MboOrderUpdateType.md)**

### Volume

 Gets or sets the visible order volume reported by the update.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**
