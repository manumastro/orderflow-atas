<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.NewsArticle.html, scaricata il 2026-11-12 -->

# Class NewsArticle

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 A financial news article delivered by [NewsReceived](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_NewsReceived).
Articles come from the EODHD financial news feed through the ATAS news server.

Added in ATAS 8.0.15.

```
public sealed class NewsArticle
```

**Inheritance**

 object

 NewsArticle

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### NewsArticle()

```
public NewsArticle()
```

## Properties

### Content

 Gets the text of the article as supplied by the news feed; empty when not provided.

```
public string Content { get; init; }
```

#### Property Value

**string**

### Date

 Gets the publication date and time in UTC. Its System.DateTime.Kind is not guaranteed to be System.DateTimeKind.Utc.

```
public DateTime Date { get; init; }
```

#### Property Value

**DateTime**

### Id

 Gets the stable identifier of the article. Use it to deduplicate articles received more than once
(for example, from the history and from the live stream).

```
public string Id { get; init; }
```

#### Property Value

**string**

### Link

 Gets the URL of the original article; empty when not provided.

```
public string Link { get; init; }
```

#### Property Value

**string**

### Sentiment

 Gets the sentiment scores of the article, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the news feed does not provide them.

```
public NewsSentiment? Sentiment { get; init; }
```

#### Property Value

**[NewsSentiment](ATAS.Indicators.News.NewsSentiment.md)**

### Symbols

 Gets the ATAS security identifiers (in the `code@exchange` form) of the instruments the article mentions.
Symbols of the news feed that have no matching ATAS instrument are omitted, so the list may be empty.

```
public IReadOnlyList Symbols { get; init; }
```

#### Property Value

**IReadOnlyList**

### Tags

 Gets the topic tags of the article assigned by the news feed. See [GetTagsAsync(CancellationToken)](ATAS.Indicators.News.INewsProvider.md#ATAS_Indicators_News_INewsProvider_GetTagsAsync_System_Threading_CancellationToken_)
for the catalog of known tags.

```
public IReadOnlyList Tags { get; init; }
```

#### Property Value

**IReadOnlyList**

### Title

 Gets the headline of the article.

```
public string Title { get; init; }
```

#### Property Value

**string**
