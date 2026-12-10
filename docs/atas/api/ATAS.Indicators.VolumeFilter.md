<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.VolumeFilter.html, scaricata il 2026-11-12 -->

# Class VolumeFilter

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A volume threshold that can be set either in instrument volume units or in money (PLAT-5080).

Not in ATAS 8.0.15 yet: available from the next version.

```
public sealed class VolumeFilter : Filter, IFilterValue, IFilter
```

**Inheritance**

 object

 [NotifyPropertyChangedBase](ATAS.Indicators.NotifyPropertyChangedBase.md)

 [FilterBase](ATAS.Indicators.FilterBase.md)

 [Filter](ATAS.Indicators.Filter-2.md)<decimal, [VolumeFilter](ATAS.Indicators.VolumeFilter.md)>

 VolumeFilter

**Implements**

 [IFilterValue](ATAS.Indicators.IFilterValue.md)

 [IFilter](ATAS.Indicators.IFilter.md)

**Inherited Members**

 [FilterBase.Enabled](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_Enabled)

 [FilterBase.EnabledVisible](ATAS.Indicators.FilterBase.md#ATAS_Indicators_FilterBase_EnabledVisible)

 [NotifyPropertyChangedBase.PropertyChanged](ATAS.Indicators.NotifyPropertyChangedBase.md#ATAS_Indicators_NotifyPropertyChangedBase_PropertyChanged)

**Extension Methods**

 [FilterExtensions.SetEnabled(IFilter?, bool)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_SetEnabled_ATAS_Indicators_IFilter_System_Boolean_)

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [FilterExtensions.Apply(TFilter, TFilter?)](ATAS.Indicators.FilterExtensions.md#ATAS_Indicators_FilterExtensions_Apply__1___0___0_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

 [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) always holds the threshold in volume units. In money mode it is kept
untouched and serves as the fallback: when no exchange rate is known and when an older platform version,
which only knows [Filter](ATAS.Indicators.Filter.md), loads the template - it reads the same JSON object, ignores
the money fields and keeps working with the volume threshold.

A money threshold is compared with each trade at the trade's own price, so it keeps its meaning while the
price of the instrument moves.

## Constructors

### VolumeFilter()

 Initializes a new instance of the [VolumeFilter](ATAS.Indicators.VolumeFilter.md) class with default settings.

```
public VolumeFilter()
```

### VolumeFilter(bool, bool)

 Initializes a new instance of the [VolumeFilter](ATAS.Indicators.VolumeFilter.md) class.

```
public VolumeFilter(bool enableVisible, bool asScalar = false)
```

#### Parameters

**`enableVisible` bool**

 A value indicating whether the filter's Enabled property is visible.

**`asScalar` bool**

 A value indicating whether the filter is stored as a bare value while it is set in volume units.

## Fields

### InstrumentCurrencyUnitKey

 [UnitKey](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_UnitKey) of money in the instrument's own currency (no exchange rate).

```
public const string InstrumentCurrencyUnitKey = "Instrument"
```

#### Field Value

**string**

### VolumeUnitKey

 [UnitKey](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_UnitKey) of the volume unit.

```
public const string VolumeUnitKey = "Volume"
```

#### Field Value

**string**

## Properties

### Amount

 Threshold in money, used when [Unit](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Unit) is [Money](ATAS.Indicators.VolumeFilterUnit.md#ATAS_Indicators_VolumeFilterUnit_Money).

```
[Browsable(false)]
public decimal Amount { get; set; }
```

#### Property Value

**decimal**

### Currency

 Currency of [Amount](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Amount); null means the instrument's own currency.

```
[Browsable(false)]
public string? Currency { get; set; }
```

#### Property Value

**string**

### DisplayValue

 Threshold in the current unit: [Amount](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Amount) in money mode, otherwise [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value).
Bound by editors.

```
[Browsable(false)]
public decimal DisplayValue { get; set; }
```

#### Property Value

**decimal**

### IsMoney

 True when the threshold is set in money.

```
[Browsable(false)]
public bool IsMoney { get; }
```

#### Property Value

**bool**

### MoneyScalar

 The money part of the threshold as one invariant scalar, for indicators whose threshold was persisted as a bare
number (PLAT-5080): "50000 EUR", "50000" for the instrument currency, null in volume mode. Such an indicator keeps
persisting [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) under the old property name and this text in a new one, so older
versions read the volume threshold and skip the text. Setting it does not convert anything.

```
[Browsable(false)]
public string? MoneyScalar { get; set; }
```

#### Property Value

**string**

### Unit

 Unit the threshold is set in.

```
[Browsable(false)]
public VolumeFilterUnit Unit { get; set; }
```

#### Property Value

**[VolumeFilterUnit](ATAS.Indicators.VolumeFilterUnit.md)**

### UnitKey

 Unit selector value for editors: [VolumeUnitKey](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_VolumeUnitKey), [InstrumentCurrencyUnitKey](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_InstrumentCurrencyUnitKey) or a currency code.
Switching from volume to money converts the threshold at the reference price when the filter is bound to a valuation.

```
[Browsable(false)]
public string UnitKey { get; set; }
```

#### Property Value

**string**

### Valuation

 Valuation of the instrument the filter is applied to. Bound by the host (indicators get it bound automatically);
used when no valuation is passed explicitly and by editors to convert the threshold between units.

```
[Browsable(false)]
public IVolumeValuation? Valuation { get; set; }
```

#### Property Value

**[IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

## Methods

### Clone()

 Creates a copy of the filter with its value, its enabled state, the unit, the money amount and the currency.

```
public override object Clone()
```

#### Returns

**object**

 The copy.

### Compare(decimal, decimal, IVolumeValuation?)

 Compares a traded volume with the threshold.

```
public int Compare(decimal volume, decimal price, IVolumeValuation? valuation = null)
```

#### Parameters

**`volume` decimal**

 Traded volume in instrument units.

**`price` decimal**

 Trade price; used in money mode.

**`valuation` [IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

 Valuation of the instrument; the bound [Valuation](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Valuation) when null.

#### Returns

**int**

 Less than zero when the volume is below the threshold, zero when equal, greater than zero when above.

### Equals(object?)

 Determines whether the object is a filter with the same value, enabled state, unit, money amount and currency.

```
public override bool Equals(object? obj)
```

#### Parameters

**`obj` object**

 The object to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the filters are equal.

### FormatThreshold()

 Returns the threshold as text in its current unit, e.g. "100" or "€50,000.00".

```
public string FormatThreshold()
```

#### Returns

**string**

### GetHashCode()

 Returns a hash code consistent with [Equals(object?)](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Equals_System_Object_).

```
public override int GetHashCode()
```

#### Returns

**int**

 The hash code.

### GetStringValue()

 Added in ATAS 8.0.15.

```
public override string GetStringValue()
```

#### Returns

**string**

 The string representation of the value.

### GetUnitOptions()

 Returns the units offered by editors: volume, the instrument currency and the display currencies.

```
public static IReadOnlyList GetUnitOptions()
```

#### Returns

**IReadOnlyList**

### GetVolumeThreshold(decimal, IVolumeValuation?)

 Returns the threshold in volume units at a price: [Value](ATAS.Indicators.Filter-2.md#ATAS_Indicators_Filter_2_Value) in volume mode
or when no rate is known, the volume worth [Amount](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Amount) at `price` in money mode.

```
public decimal GetVolumeThreshold(decimal price, IVolumeValuation? valuation = null)
```

#### Parameters

**`price` decimal**

**`valuation` [IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

#### Returns

**decimal**

 The threshold; decimal.MaxValue when the price does not allow the conversion (zero price).

### HasThreshold(IVolumeValuation?)

 True when the threshold is not zero in the unit it is applied in (a zero maximum usually means "no limit").

```
public bool HasThreshold(IVolumeValuation? valuation = null)
```

#### Parameters

**`valuation` [IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

#### Returns

**bool**

### IsMoneyApplied(IVolumeValuation?)

 True when the threshold is compared in money: money mode with a known exchange rate.
In money mode without a rate the filter falls back to the volume threshold.

```
public bool IsMoneyApplied(IVolumeValuation? valuation = null)
```

#### Parameters

**`valuation` [IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

#### Returns

**bool**

### TryGetMoneyFactor(IVolumeValuation?, out VolumeValueFactor)

 Gets the factor converting volumes into money of the filter currency.

```
public bool TryGetMoneyFactor(IVolumeValuation? valuation, out VolumeValueFactor factor)
```

#### Parameters

**`valuation` [IVolumeValuation](ATAS.Indicators.IVolumeValuation.md)**

 Valuation of the instrument; the bound [Valuation](ATAS.Indicators.VolumeFilter.md#ATAS_Indicators_VolumeFilter_Valuation) when null.

**`factor` [VolumeValueFactor](ATAS.Indicators.VolumeValueFactor.md)**

 The factor when available.

#### Returns

**bool**

 False in volume mode, or when the instrument cannot be valued in the filter currency.
