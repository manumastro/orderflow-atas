<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IndicatorCategories.html, scaricata il 2026-11-12 -->

# Class IndicatorCategories

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Category names for the System.ComponentModel.CategoryAttribute of an indicator, which selects its group in the list of indicators.
The list accepts only [VolumeOrderFlow](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_VolumeOrderFlow), [OrderBook](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_OrderBook), [OptionsAnalytics](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_OptionsAnalytics),
[CommitmentsOfTradersCOT](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_CommitmentsOfTradersCOT), [TechnicalIndicators](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_TechnicalIndicators), [CryptoMetrics](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_CryptoMetrics), [Trading](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Trading)
and [Samples](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Samples); any other value puts the indicator into [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom). For an indicator from a third-party library the category
is honored only when the module was installed from the Personal Area and the attribute is declared directly on the class.

```
public static class IndicatorCategories
```

**Inheritance**

 object

 IndicatorCategories

## Fields

### AdvancedTrading

 The `Advanced Trading` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string AdvancedTrading = "Advanced Trading"
```

#### Field Value

**string**

### BidAskDeltaVolume

 The `Bid x Ask, Delta, Volume` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string BidAskDeltaVolume = "Bid x Ask, Delta, Volume"
```

#### Field Value

**string**

### ClustersProfilesLevels

 The `Clusters, Profiles, Levels` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string ClustersProfilesLevels = "Clusters, Profiles, Levels"
```

#### Field Value

**string**

### CommitmentsOfTradersCOT

 The `Commitments of Traders` group; accepted from module indicators.

```
public const string CommitmentsOfTradersCOT = "Commitments of Traders"
```

#### Field Value

**string**

### Community

 The `Community` category; selecting an indicator from a group with this name requires the user to accept the community indicators agreement.

```
public const string Community = "Community"
```

#### Field Value

**string**

### CryptoMetrics

 The `Crypto Metrics` group; accepted from module indicators.

```
 Added in ATAS 8.0.15.

```

```
public const string CryptoMetrics = "Crypto Metrics"
```

#### Field Value

**string**

### Custom

 The `Custom` group, where the list of indicators shows every indicator without an accepted category.

```
public const string Custom = "Custom"
```

#### Field Value

**string**

### OptionsAnalytics

 The `Options Analytics` group; accepted from module indicators.

```
 Added in ATAS 8.0.15.

```

```
public const string OptionsAnalytics = "Options Analytics"
```

#### Field Value

**string**

### OrderBook

 The `Order Book` group; accepted from module indicators.

```
public const string OrderBook = "Order Book"
```

#### Field Value

**string**

### OrderFlow

 The `Order Flow` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string OrderFlow = "Order Flow"
```

#### Field Value

**string**

### Other

 The `Other` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string Other = "Other"
```

#### Field Value

**string**

### Samples

 The `Samples` group; accepted from module indicators.

```
public const string Samples = "Samples"
```

#### Field Value

**string**

### TechnicalIndicators

 The `Technical indicators` group; accepted from module indicators.

```
public const string TechnicalIndicators = "Technical indicators"
```

#### Field Value

**string**

### ThirdPartyAddons

 The `3rd party addons` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string ThirdPartyAddons = "3rd party addons"
```

#### Field Value

**string**

### Trading

 The `Trading` group; accepted from module indicators.

```
public const string Trading = "Trading"
```

#### Field Value

**string**

### TradingAlgorithms

 The `Trading Algorithms` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string TradingAlgorithms = "Trading Algorithms"
```

#### Field Value

**string**

### TradingModules

 The `Trading modules` category; not a group of the list of indicators: an indicator with this category is listed in [Custom](ATAS.Indicators.IndicatorCategories.md#ATAS_Indicators_IndicatorCategories_Custom).

```
public const string TradingModules = "Trading modules"
```

#### Field Value

**string**

### Ttw

 The `TTW` category; selecting an indicator from a group with this name requires the user to accept the community indicators agreement.

```
public const string Ttw = "TTW"
```

#### Field Value

**string**

### VolumeOrderFlow

 The `Volume & OrderFlow` group; accepted from module indicators.

```
public const string VolumeOrderFlow = "Volume & OrderFlow"
```

#### Field Value

**string**
