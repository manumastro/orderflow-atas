<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.Money.html, scaricata il 2026-11-12 -->

# Struct Money

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Represents decimal amount in some currency

```
public readonly struct Money
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### Money()

 Not supported: a money value needs a currency.

```
public Money()
```

#### Exceptions

**InvalidOperationException**

 Always.

### Money(decimal, CurrencyInfo)

 Creates an amount in a currency.

```
public Money(decimal value, CurrencyInfo currency)
```

#### Parameters

**`value` decimal**

 The amount.

**`currency` [CurrencyInfo](ATAS.DataFeedsCore.CurrencyInfo.md)**

 Currency of the amount.

#### Exceptions

**ArgumentNullException**

 The currency code is [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null), empty or white space.

## Properties

### Currency

 Currency code; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) for a [default](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/default) instance.

```
public string Currency { get; }
```

#### Property Value

**string**

### CurrencyInfo

 Currency of the amount with its display precision.

```
public CurrencyInfo CurrencyInfo { get; }
```

#### Property Value

**[CurrencyInfo](ATAS.DataFeedsCore.CurrencyInfo.md)**

### Value

 The amount.

```
public decimal Value { get; init; }
```

#### Property Value

**decimal**

## Methods

### ToString()

 Formats the amount with [DisplayFormat](ATAS.DataFeedsCore.CurrencyInfo.md#ATAS_DataFeedsCore_CurrencyInfo_DisplayFormat) in the current UI culture, followed by the currency code.

```
public override string ToString()
```

#### Returns

**string**

 A string such as `"1,234.50 USD"`, or `"Invalid money"` when there is no currency.

### ToString(string?, IFormatProvider?)

 Formats the amount using a money format template.

```
public string ToString(string? format, IFormatProvider? formatProvider)
```

#### Parameters

**`format` string**

 Template in which `v` stands for the amount (optionally followed by `:` and a numeric format), `c` for the currency code
and ` escapes the next character; [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) means v`.
The amount uses [DisplayFormat](ATAS.DataFeedsCore.CurrencyInfo.md#ATAS_DataFeedsCore_CurrencyInfo_DisplayFormat) when the template gives no numeric format.

**`formatProvider` IFormatProvider**

 Culture-specific formatting information.

#### Returns

**string**

 The formatted amount.

## Operators

### operator +(Money, Money)

 Adds two amounts of the same currency.

```
public static Money operator +(Money m1, Money m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 First value.

**`m2` [Money](ATAS.DataFeedsCore.Money.md)**

 Second value.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The sum in the currency of `m1`.

#### Exceptions

**InvalidOperationException**

 A currency is missing or the currencies differ.

### operator +(Money, decimal)

 Adds a plain number to the amount.

```
public static Money operator +(Money m1, decimal m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

**`m2` decimal**

 Number to add, in the currency of `m1`.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The sum in the currency of `m1`.

### operator /(Money, decimal)

 Divides the amount by a number.

```
public static Money operator /(Money m1, decimal m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

**`m2` decimal**

 The divisor.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The quotient in the currency of `m1`.

#### Exceptions

**DivideByZeroException**

 `m2` is 0.

### implicit operator decimal(Money)

 Returns the amount without the currency.

```
public static implicit operator decimal(Money m)
```

#### Parameters

**`m` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

#### Returns

**decimal**

### operator *(Money, decimal)

 Multiplies the amount by a number.

```
public static Money operator *(Money m1, decimal m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

**`m2` decimal**

 The multiplier.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The product in the currency of `m1`.

### operator -(Money, Money)

 Subtracts an amount of the same currency.

```
public static Money operator -(Money m1, Money m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value to subtract from.

**`m2` [Money](ATAS.DataFeedsCore.Money.md)**

 The value to subtract.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The difference in the currency of `m1`.

#### Exceptions

**InvalidOperationException**

 A currency is missing or the currencies differ.

### operator -(Money, decimal)

 Subtracts a plain number from the amount.

```
public static Money operator -(Money m1, decimal m2)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

**`m2` decimal**

 Number to subtract, in the currency of `m1`.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The difference in the currency of `m1`.

### operator -(Money)

 Negates the amount.

```
public static Money operator -(Money m1)
```

#### Parameters

**`m1` [Money](ATAS.DataFeedsCore.Money.md)**

 The value.

#### Returns

**[Money](ATAS.DataFeedsCore.Money.md)**

 The value with the opposite sign in the same currency.
