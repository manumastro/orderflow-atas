<!-- Fonte: https://docs.atas.net/md/index.md, scaricata il 2026-11-12 -->

# ATAS Developer API

Extend the [ATAS trading platform](https://atas.net) with your own code: everything you build is an ordinary .NET
class library that the platform loads at run time. One library may contain several extensions of different kinds, and
the same build runs in the classic ATAS and in ATAS X (Windows and macOS).

## What you can build

| Extension | What it does | Base type | Start here |
|---|---|---|---|
| Chart indicator | Calculates and draws on a chart from bars, trades and the order book | `Indicator` | [Your first indicator](chart-indicators/first-indicator.md) |
| Chart strategy | An indicator that also trades: orders, position, trading events | `ChartStrategy` | [Chart strategies: overview and lifecycle](chart-strategies/overview.md) |
| Heatmap indicator | Draws on top of the Heatmap module from trades, profiles and MBO data | `HeatmapIndicator<TSettings>` | [Heatmap indicators](heatmap/indicators.md) |
| SmartDOM column | A column of the SmartDOM that draws its cells | `SmartDomColumn` | [SmartDOM columns](smartdom/columns.md) |
| Watchlist column | A column of the Watchlist: one value per instrument | `WatchlistColumn` | [Watchlist columns](watchlist/columns.md) |
| Custom module | A panel (ATAS) or widget (ATAS X) whose whole area your code draws | `PlatformModule` | [Custom modules](modules/custom-modules.md) |
| Connector | A data feed: instruments, trades and order book of an external source | `BaseConnector<…>` | [Connectors](connectors/connectors.md) |

## Where to start

1. [Extension kinds and common rules](getting-started/extension-kinds.md): what each kind is and where its DLL goes.
2. [Set up the project](getting-started/project-setup.md): the target framework, the references to the platform
   assemblies and where the DLL goes.
3. [Build your first indicator](chart-indicators/first-indicator.md) and load it into the platform.
4. [Find your way around logs and the debugger](getting-started/diagnostics.md).
5. Look up the types you use in the [API reference](../api/index.md) and borrow from the [samples](publishing/samples.md).

[!include[](https://docs.atas.net/obj/api-versions.html)]

## Links

- [ATAS main site](https://atas.net/)
- [Support center](https://help.atas.net/en/support/home)
- [Personal Area](https://my.atas.net/)
- [ATAS API developers chat](https://t.me/+Afb9R7MEDqY3MDUy)
- [AtasPlatform on GitHub](https://github.com/AtasPlatform): the built-in indicators and sample projects
