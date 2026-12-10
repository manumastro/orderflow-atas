<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Context.IStringMeasure.html, scaricata il 2026-11-12 -->

# Interface IStringMeasure

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Context](OFT.Rendering.Context.md)

**Assembly**
OFT.Rendering.dll

 Measures text drawn with a [RenderFont](OFT.Rendering.Tools.RenderFont.md). Implemented by [RenderContext](OFT.Rendering.Context.RenderContext.md), so the
measurements use the coordinate units of the context the text is drawn in.

```
public interface IStringMeasure
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Methods

### MeasureString(string, RenderFont)

 Returns size of the text. Resulted height will be maximum of possible font height. Use when your text will change

```
Size MeasureString(string text, RenderFont font)
```

#### Parameters

**`text` string**

**`font` [RenderFont](OFT.Rendering.Tools.RenderFont.md)**

#### Returns

**Size**

### MeasureStringWithOverhang(string, RenderFont)

 Returns the smallest rectangle that text will fit. Height will depend on actual drawing characters.

```
Rectangle MeasureStringWithOverhang(string text, RenderFont renderFont)
```

#### Parameters

**`text` string**

**`renderFont` [RenderFont](OFT.Rendering.Tools.RenderFont.md)**

#### Returns

**Rectangle**
