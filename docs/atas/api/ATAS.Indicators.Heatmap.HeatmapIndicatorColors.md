<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.Heatmap.HeatmapIndicatorColors.html, scaricata il 2026-11-12 -->

# Class HeatmapIndicatorColors

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[Heatmap](ATAS.Indicators.Heatmap.md)

**Assembly**
ATAS.Indicators.dll

 Small colour helpers for heatmap indicator settings and visual overrides.
They keep indicator assemblies from duplicating platform-internal colour
parsing code.

Added in ATAS 8.0.15.

```
public static class HeatmapIndicatorColors
```

**Inheritance**

 object

 HeatmapIndicatorColors

## Methods

### ParseHex(string?)

 Parse `#RRGGBB` or `#AARRGGBB`. Invalid input returns the
default colour value.

```
public static Color ParseHex(string? text)
```

#### Parameters

**`text` string**

#### Returns

**Color**

### ToHex(Color)

 Convert a cross-platform colour to renderer-facing `#AARRGGBB`.

```
public static string ToHex(Color color)
```

#### Parameters

**`color` Color**

#### Returns

**string**
