<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.html, scaricata il 2026-11-12 -->

# Class MoneyCurrencyInfo

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md).[Valuation](ATAS.DataFeedsCore.Valuation.md)

**Assembly**
ATAS.DataFeedsCore.dll

 A fiat currency volumes, positions and filter thresholds can be valued in.

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed record MoneyCurrencyInfo
```

**Inheritance**

 object

 MoneyCurrencyInfo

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

### MoneyCurrencyInfo(string, string, bool, int)

 A fiat currency volumes, positions and filter thresholds can be valued in.

```
public MoneyCurrencyInfo(string Code, string Symbol, bool SymbolBeforeAmount, int Decimals)
```

#### Parameters

**`Code` string**

 ISO 4217 code.

**`Symbol` string**

 Symbol shown next to the amount.

**`SymbolBeforeAmount` bool**

 True when the symbol precedes the amount ($100), false when it follows it (100 CHF).

**`Decimals` int**

 Number of fractional digits commonly shown for the currency.

## Properties

### Code

 ISO 4217 code.

```
public string Code { get; init; }
```

#### Property Value

**string**

### Decimals

 Number of fractional digits commonly shown for the currency.

```
public int Decimals { get; init; }
```

#### Property Value

**int**

### Symbol

 Symbol shown next to the amount.

```
public string Symbol { get; init; }
```

#### Property Value

**string**

### SymbolBeforeAmount

 True when the symbol precedes the amount ($100), false when it follows it (100 CHF).

```
public bool SymbolBeforeAmount { get; init; }
```

#### Property Value

**bool**

## Methods

### Deconstruct(out string, out string, out bool, out int)

```
public void Deconstruct(out string Code, out string Symbol, out bool SymbolBeforeAmount, out int Decimals)
```

#### Parameters

**`Code` string**

**`Symbol` string**

**`SymbolBeforeAmount` bool**

**`Decimals` int**

### Equals(MoneyCurrencyInfo?)

```
public bool Equals(MoneyCurrencyInfo? other)
```

#### Parameters

**`other` [MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)**

#### Returns

**bool**

### Equals(object?)

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

#### Returns

**bool**

### GetHashCode()

```
public override int GetHashCode()
```

#### Returns

**int**

### ToString()

```
public override string ToString()
```

#### Returns

**string**

## Operators

### operator ==(MoneyCurrencyInfo?, MoneyCurrencyInfo?)

```
public static bool operator ==(MoneyCurrencyInfo? left, MoneyCurrencyInfo? right)
```

#### Parameters

**`left` [MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)**

**`right` [MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)**

#### Returns

**bool**

### operator !=(MoneyCurrencyInfo?, MoneyCurrencyInfo?)

```
public static bool operator !=(MoneyCurrencyInfo? left, MoneyCurrencyInfo? right)
```

#### Parameters

**`left` [MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)**

**`right` [MoneyCurrencyInfo](ATAS.DataFeedsCore.Valuation.MoneyCurrencyInfo.md)**

#### Returns

**bool**
