<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.PriceVolumeInfo.html, scaricata il 2026-11-12 -->

# Class PriceVolumeInfo

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents information on volumes at a specific price.

```
public class PriceVolumeInfo
```

**Inheritance**

 object

 PriceVolumeInfo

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

### PriceVolumeInfo()

```
public PriceVolumeInfo()
```

## Properties

### Ask

 Gets or sets the ask data.

```
public decimal Ask { get; set; }
```

#### Property Value

**decimal**

### Between

 Gets or sets the volume data between bids and asks.

```
public decimal Between { get; set; }
```

#### Property Value

**decimal**

### Bid

 Gets or sets the bid data.

```
public decimal Bid { get; set; }
```

#### Property Value

**decimal**

### Price

 Gets or sets the price data.

```
public decimal Price { get; set; }
```

#### Property Value

**decimal**

### Ticks

 Gets or sets the tick count data.

```
public int Ticks { get; set; }
```

#### Property Value

**int**

### Time

 Gets or sets the time data at the current level.

```
public int Time { get; set; }
```

#### Property Value

**int**

### Volume

 Gets or sets the volume data.

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**
