<!-- Fonte: https://docs.atas.net/api/index.html, scaricata il 2026-11-12 -->

# API reference

##### Note

This reference is built from the development branch of ATAS, so it is ahead of the released versions. A member
that ATAS 7.0.9 does not have says Added in ATAS x.y.z; a member that no released version has yet says
Not in ATAS 8.0.15 yet: available from the next version; a member of one platform says Classic ATAS only
or ATAS X only. Members that ATAS 7.0.9 already has carry no mark.

The reference is generated from the API assemblies of the platform (`ATAS.Indicators`, `ATAS.Strategies`,
`ATAS.DataFeedsCore`, `OFT.Rendering`, `OFT.Attributes`, `Utils.Common` and the built-in indicators) and shows the
types extensions are meant to use. The namespaces you will use most:

| Namespace | What is in it |
| --- | --- |
| ATAS.Indicators | Indicator, data series, candles, market data of the chart, the chart and trading managers |
| ATAS.Indicators.Drawing | Built-in graphic shapes (trend lines, rectangles, ...) |
| ATAS.Indicators.Filters | Settings that can be switched on and off (Filter, FilterColor, ...) |
| ATAS.Indicators.Technical | The built-in indicators (SMA, EMA, ...) that your indicator can compose |
| ATAS.Strategies.Chart | ChartStrategy and the order methods of a chart strategy |
| ATAS.DataFeedsCore | Instruments, portfolios, orders, trades, market depth: the types shared with connectors |
| ATAS.Indicators.Heatmap, ATAS.Indicators.SmartDom, ATAS.Indicators.Watchlist, ATAS.Indicators.Modules | Heatmap indicators, SmartDOM and Watchlist columns, custom modules |
| OFT.Rendering.Context | RenderContext: drawing on the chart and in modules |
| OFT.Attributes | Attributes such as [FeatureId], [Parameter] and the property editors |
| Utils.Common.Logging | The LogInfo, LogWarn, LogError extension methods |
