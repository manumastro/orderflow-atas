<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.MaskTypes.html, scaricata il 2026-11-12 -->

# Enum MaskTypes

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 The kind of the input mask of [MaskAttribute](OFT.Attributes.Editors.MaskAttribute.md). ATAS X applies only the numeric and the date-time
kinds; with the others its editor has no mask.

```
public enum MaskTypes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 No mask.

**`DateTime = 1`**

 A date and time format, for example `d` or `HH:mm`.

**`DateTimeAdvancingCaret = 2`**

 A date and time format; the caret moves to the next part once a part is complete.

**`Numeric = 3`**

 A numeric format, for example `n2`, `p` or `c`.

**`RegEx = 4`**

 A full regular expression.

**`Regular = 5`**

 A simplified regular expression.

**`Simple = 6`**

 A fixed pattern of placeholders, for example `00-00`.

**`TimeSpan = 7`**

 A time interval format.

**`TimeSpanAdvancingCaret = 8`**

 A time interval format; the caret moves to the next part once a part is complete.
