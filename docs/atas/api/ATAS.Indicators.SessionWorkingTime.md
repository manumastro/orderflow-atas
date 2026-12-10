<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.SessionWorkingTime.html, scaricata il 2026-11-12 -->

# Struct SessionWorkingTime

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 A trading session working window.

Added in ATAS 8.0.15.

```
public readonly struct SessionWorkingTime
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### SessionWorkingTime(DateTime, DateTime)

 A trading session working window.

```
public SessionWorkingTime(DateTime From, DateTime To)
```

#### Parameters

**`From` DateTime**

 The start time of the working window.

**`To` DateTime**

 The end time of the working window.

## Properties

### From

 The start time of the working window.

```
public DateTime From { get; init; }
```

#### Property Value

**DateTime**

### To

 The end time of the working window.

```
public DateTime To { get; init; }
```

#### Property Value

**DateTime**

## Methods

### Deconstruct(out DateTime, out DateTime)

```
public void Deconstruct(out DateTime From, out DateTime To)
```

#### Parameters

**`From` DateTime**

**`To` DateTime**

### Equals(SessionWorkingTime)

```
public bool Equals(SessionWorkingTime other)
```

#### Parameters

**`other` [SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

#### Returns

**bool**

### Equals(object)

```
public override bool Equals(object obj)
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

### operator ==(SessionWorkingTime, SessionWorkingTime)

```
public static bool operator ==(SessionWorkingTime left, SessionWorkingTime right)
```

#### Parameters

**`left` [SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

**`right` [SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

#### Returns

**bool**

### operator !=(SessionWorkingTime, SessionWorkingTime)

```
public static bool operator !=(SessionWorkingTime left, SessionWorkingTime right)
```

#### Parameters

**`left` [SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

**`right` [SessionWorkingTime](ATAS.Indicators.SessionWorkingTime.md)**

#### Returns

**bool**
