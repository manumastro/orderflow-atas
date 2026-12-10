<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.SmartDom.SmartDomCell.html, scaricata il 2026-11-12 -->

# Struct SmartDomCell

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[SmartDom](ATAS.Indicators.SmartDom.md)

**Assembly**
ATAS.Indicators.dll

 One cell of a SmartDOM column: the price row it belongs to and where it is drawn.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

```
public readonly struct SmartDomCell
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Constructors

### SmartDomCell(decimal, Rectangle, bool)

 Initializes a cell.

```
public SmartDomCell(decimal price, Rectangle bounds, bool isMouseOver)
```

#### Parameters

**`price` decimal**

 The price of the row.

**`bounds` Rectangle**

 The cell rectangle in the coordinates of the SmartDOM control.

**`isMouseOver` bool**

 Whether the mouse pointer is over the cell.

## Properties

### Bounds

 Cell rectangle in the coordinates of the SmartDOM control.

```
public Rectangle Bounds { get; }
```

#### Property Value

**Rectangle**

### IsMouseOver

 True if the mouse pointer is over the cell.

```
public bool IsMouseOver { get; }
```

#### Property Value

**bool**

### Price

 Price of the row.

```
public decimal Price { get; }
```

#### Property Value

**decimal**
