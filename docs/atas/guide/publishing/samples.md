<!-- Fonte: https://docs.atas.net/md/en/publishing/samples.md, scaricata il 2026-11-12 -->

# Samples

## The examples of this documentation

Every piece of code in these articles comes from one project that is compiled against the platform API on
every build of the site, so the examples are complete (full `using` lists, one class per example) and current. Copy
them from the article pages; each of them is a finished indicator, strategy, column, module or connector that you can
build and load into the platform as it is.

## The built-in indicators on GitHub

The source code of the built-in indicators is published in the
[AtasPlatform/Indicators](https://github.com/AtasPlatform/Indicators) repository: more than 250 indicators in the
`Technical` folder, written with the same API that is available to you. A few of them show a technique in a compact
form:

| Indicator | Shows |
|---|---|
| [CurrentPrice](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/CurrentPrice.cs) | A label with the current price and time drawn in `OnRender` next to the last bar |
| [VolumeOnChart](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/VolumeOnChart.cs) | Inheriting the built-in Volume indicator and drawing its values on the price chart |
| [ClusterStatistic](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/ClusterStatistic.cs) | A table of values per bar in a separate panel |
| [Watermark](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/Watermark.cs) | Text drawn behind the chart, with a font setting and its editor |
| [MaxLevels](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/MaxLevels.cs) | A fixed profile requested with `GetFixedProfile` and a level with a label on the price axis |
| [SampleProperties](https://github.com/AtasPlatform/Indicators/blob/Develop/Technical/SampleProperties.cs) | Every kind of setting and editor attribute |

The repository builds against an installed platform (the `README` there describes the setup); its `Samples` folder
holds the [custom editors sample](https://github.com/AtasPlatform/Indicators/tree/Develop/Samples) with WPF and
Avalonia editors for both platforms ([ATAS X and macOS](atas-x.md)).
