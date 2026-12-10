<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.News.NewsSentiment.html, scaricata il 2026-11-12 -->

# Class NewsSentiment

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md).[News](ATAS.Indicators.News.md)

**Assembly**
ATAS.Indicators.dll

 Sentiment scores of a [NewsArticle](ATAS.Indicators.News.NewsArticle.md), passed through unchanged from the EODHD news feed.

Added in ATAS 8.0.15.

```
public sealed class NewsSentiment
```

**Inheritance**

 object

 NewsSentiment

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

### NewsSentiment()

```
public NewsSentiment()
```

## Properties

### Neg

 Gets the negative sentiment score of the article.

```
public double Neg { get; init; }
```

#### Property Value

**double**

### Neu

 Gets the neutral sentiment score of the article.

```
public double Neu { get; init; }
```

#### Property Value

**double**

### Polarity

 Gets the overall sentiment polarity score of the article.

```
public double Polarity { get; init; }
```

#### Property Value

**double**

### Pos

 Gets the positive sentiment score of the article.

```
public double Pos { get; init; }
```

#### Property Value

**double**
