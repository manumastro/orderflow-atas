# La Documentazione Per Sviluppatori Di ATAS

Fonte: https://docs.atas.net/ (DocFX), scaricata il 2026-11-12 con `node scripts/scrape-atas-docs.mjs`. Testo di ATAS, non modificato;
i link fra le pagine sono stati resi relativi. Quando l'API non e' chiara si ispezionano gli assembly installati
(`.claude/rules/indicatore-e-deploy.md`): la documentazione dichiara di seguire il ramo di sviluppo.

- `guide/`: gli articoli
- `api/`: il riferimento, 902 pagine ([indice](api/indice.md))
- `ai-connect/`: il server MCP di ATAS X (istruzioni, strumenti, ATAS Script), scritto da `FabioOrderFlow/tools/atas_mcp.py`
- `archivio-2026-06-doxygen/`: la copia del vecchio sito, del 14 giugno 2026

## Start

- [ATAS Developer API](guide/index.md)

## Getting started

- [Extension kinds and common rules](guide/getting-started/extension-kinds.md)
- [Project setup](guide/getting-started/project-setup.md)
- [Diagnostics: logs and debugging](guide/getting-started/diagnostics.md)

## Chart indicators

- [Your first indicator](guide/chart-indicators/first-indicator.md)
- [Lifecycle and threads](guide/chart-indicators/lifecycle.md)
- [Data series](guide/chart-indicators/data-series.md)
- [Metadata and conventions](guide/chart-indicators/metadata.md)
- [Candles and footprint](guide/chart-indicators/market-data/candles-and-footprint.md)
- [Ticks and cumulative trades](guide/chart-indicators/market-data/cumulative-trades.md)
- [MBO (market by orders)](guide/chart-indicators/market-data/mbo.md)
- [Other timeframes and instruments](guide/chart-indicators/market-data/other-timeframes-and-instruments.md)
- [Options](guide/chart-indicators/market-data/options.md)
- [Volume in money](guide/chart-indicators/market-data/volume-in-money.md)
- [Time, sessions and timers](guide/chart-indicators/sessions.md)
- [Storage](guide/chart-indicators/storage.md)
- [Alerts](guide/chart-indicators/alerts.md)
- [Composite indicators](guide/chart-indicators/composite.md)
- [Built-in graphic shapes](guide/chart-indicators/graphic-shapes.md)
- [Keyboard and mouse](guide/chart-indicators/keyboard-mouse.md)
- [Managing the chart](guide/chart-indicators/chart-managing.md)
- [Collapsing settings categories](guide/chart-indicators/settings-categories.md)
- [Performance](guide/chart-indicators/performance.md)

## Chart strategies

- [Chart strategies: overview and lifecycle](guide/chart-strategies/overview.md)
- [Orders](guide/chart-strategies/orders.md)
- [Trading data and events](guide/chart-strategies/trading-events.md)
- [Full example: SMA cross](guide/chart-strategies/sma-cross.md)

## Heatmap

- [Heatmap indicators](guide/heatmap/indicators.md)

## SmartDOM

- [SmartDOM columns](guide/smartdom/columns.md)

## Watchlist

- [Watchlist columns](guide/watchlist/columns.md)

## Modules

- [Custom modules](guide/modules/custom-modules.md)

## Connectors

- [Connectors](guide/connectors/connectors.md)

## Common API

- [Call model](guide/common-api/call-model.md)
- [Market data](guide/common-api/market-data.md)
- [Drawing](guide/common-api/drawing.md)
- [Settings](guide/common-api/settings.md)
- [Color types](guide/common-api/colors.md)
- [Tariffs](guide/common-api/tariffs.md)

## Publishing

- [ATAS X and macOS](guide/publishing/atas-x.md)
- [Distribution](guide/publishing/distribution.md)
- [Release notes and migration](guide/publishing/release-notes.md)
- [Samples](guide/publishing/samples.md)
