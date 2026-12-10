<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.StdCursor.html, scaricata il 2026-11-12 -->

# Enum StdCursor

**Namespace**
OFT.[Rendering](OFT.Rendering.md)

**Assembly**
OFT.Rendering.dll

 Framework-neutral mouse cursor shapes, returned for example by `GetCursor` of indicators and drawing objects
and applied with `IRenderControl.SetCursor`.

```
public enum StdCursor
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`NULL = -1`**

 No cursor is requested by this object; the next object under the pointer may supply one.

**`Default = 0`**

 The default cursor (an arrow).

**`Arrow = 2`**

 The arrow cursor.

**`Cross = 3`**

 The crosshair cursor.

**`Hand = 4`**

 The hand cursor.

**`HSplit = 6`**

 Horizontal splitter cursor; shown as the north-south resize cursor.

**`NotAllowed = 8`**

 The "operation not allowed" cursor.

```
 Added in ATAS 8.0.15.

```

**`SizeAll = 20`**

 The four-way move cursor.

**`SizeNESW = 21`**

 The north-east/south-west diagonal resize cursor.

**`SizeNS = 22`**

 The north-south (vertical) resize cursor.

**`SizeWE = 24`**

 The west-east (horizontal) resize cursor.
