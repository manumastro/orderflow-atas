<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Technical.DynamicLevels.DynamicCandle.html, scaricata il 2026-11-12 -->

# Class DynamicLevels.DynamicCandle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Technical](ATAS.Indicators.Technical.md)

**Assembly**
ATAS.Indicators.Technical.dll

```
public class DynamicLevels.DynamicCandle
```

**Inheritance**

 object

 DynamicLevels.DynamicCandle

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

### DynamicCandle()

```
public DynamicCandle()
```

## Fields

### Type

```
public DynamicLevels.MiddleClusterType Type
```

#### Field Value

**[DynamicLevels](ATAS.Indicators.Technical.DynamicLevels.md).[MiddleClusterType](ATAS.Indicators.Technical.DynamicLevels.MiddleClusterType.md)**

## Properties

### Close

```
public decimal Close { get; set; }
```

#### Property Value

**decimal**

### High

```
public decimal High { get; set; }
```

#### Property Value

**decimal**

### Low

```
public decimal Low { get; set; }
```

#### Property Value

**decimal**

### MaxValue

```
public decimal MaxValue { get; set; }
```

#### Property Value

**decimal**

### MaxValuePrice

```
public decimal MaxValuePrice { get; set; }
```

#### Property Value

**decimal**

### Open

```
public decimal Open { get; set; }
```

#### Property Value

**decimal**

### TrueMaxValue

```
public decimal TrueMaxValue { get; set; }
```

#### Property Value

**decimal**

### Volume

```
public decimal Volume { get; set; }
```

#### Property Value

**decimal**

## Methods

### AddCandle(IndicatorCandle, decimal, long)

```
public void AddCandle(IndicatorCandle candle, decimal tickSize, long tpoBlock)
```

#### Parameters

**`candle` [IndicatorCandle](ATAS.Indicators.IndicatorCandle.md)**

**`tickSize` decimal**

**`tpoBlock` long**

### AddTick(MarketDataArg, decimal, long)

 Not in ATAS 8.0.15 yet: available from the next version.

```
public void AddTick(MarketDataArg tick, decimal tickSize, long tpoBlock)
```

#### Parameters

**`tick` [MarketDataArg](ATAS.Indicators.MarketDataArg.md)**

**`tickSize` decimal**

**`tpoBlock` long**

### Clear()

```
public void Clear()
```

### GetTpoValueArea(decimal, int)

```
public (decimal, decimal) GetTpoValueArea(decimal tickSize, int valueAreaPercent)
```

#### Parameters

**`tickSize` decimal**

**`valueAreaPercent` int**

#### Returns

**(decimal, decimal)**

### GetValueArea(decimal, int, int, int, bool)

```
public (decimal, decimal) GetValueArea(decimal tickSize, int valueAreaPercent, int valueAreaStep, int valueAreaDelay, bool useCache)
```

#### Parameters

**`tickSize` decimal**

**`valueAreaPercent` int**

**`valueAreaStep` int**

**`valueAreaDelay` int**

**`useCache` bool**

#### Returns

**(decimal, decimal)**
