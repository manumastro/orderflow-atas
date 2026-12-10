<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.MboAnalyticsDataProviderExtensions.html, scaricata il 2026-11-12 -->

# Class MboAnalyticsDataProviderExtensions

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Extension methods for optional MBO analytics support.

Added in ATAS 8.0.15.

```
public static class MboAnalyticsDataProviderExtensions
```

**Inheritance**

 object

 MboAnalyticsDataProviderExtensions

## Methods

### GetMboAnalyticsDataProvider(IIndicatorDataProvider?)

 Gets the optional MBO analytics provider for an indicator data provider.

```
public static IMboAnalyticsDataProvider? GetMboAnalyticsDataProvider(this IIndicatorDataProvider? dataProvider)
```

#### Parameters

**`dataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 Indicator data provider.

#### Returns

**[IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)**

 MBO analytics provider, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the current provider does not support it.

### GetMboAnalyticsDataProvider(IOnlineDataProvider?)

 Gets the optional MBO analytics provider for an online data provider.

```
public static IMboAnalyticsDataProvider? GetMboAnalyticsDataProvider(this IOnlineDataProvider? onlineDataProvider)
```

#### Parameters

**`onlineDataProvider` [IOnlineDataProvider](ATAS.Indicators.IOnlineDataProvider.md)**

 Online data provider.

#### Returns

**[IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)**

 MBO analytics provider, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the current provider does not support it.

### TryGetMboAnalyticsDataProvider(IIndicatorDataProvider?, out IMboAnalyticsDataProvider?)

 Tries to get the optional MBO analytics provider for an indicator data provider.

```
public static bool TryGetMboAnalyticsDataProvider(this IIndicatorDataProvider? dataProvider, out IMboAnalyticsDataProvider? provider)
```

#### Parameters

**`dataProvider` [IIndicatorDataProvider](ATAS.Indicators.IIndicatorDataProvider.md)**

 Indicator data provider.

**`provider` [IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)**

 MBO analytics provider when supported.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when MBO analytics are supported; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).

### TryGetMboAnalyticsDataProvider(IOnlineDataProvider?, out IMboAnalyticsDataProvider?)

 Tries to get the optional MBO analytics provider for an online data provider.

```
public static bool TryGetMboAnalyticsDataProvider(this IOnlineDataProvider? onlineDataProvider, out IMboAnalyticsDataProvider? provider)
```

#### Parameters

**`onlineDataProvider` [IOnlineDataProvider](ATAS.Indicators.IOnlineDataProvider.md)**

 Online data provider.

**`provider` [IMboAnalyticsDataProvider](ATAS.DataFeedsCore.IMboAnalyticsDataProvider.md)**

 MBO analytics provider when supported.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when MBO analytics are supported; otherwise, [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool).
