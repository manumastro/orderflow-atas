<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Tools.RenderAdjustableArrowCap.html, scaricata il 2026-11-12 -->

# Class RenderAdjustableArrowCap

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Tools](OFT.Rendering.Tools.md)

**Assembly**
OFT.Rendering.dll

 Represents an adjustable arrow-shaped line cap. This class cannot be inherited.

```
public sealed class RenderAdjustableArrowCap
```

**Inheritance**

 object

 RenderAdjustableArrowCap

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [Extensions.Compare(RenderAdjustableArrowCap?, RenderAdjustableArrowCap?)](OFT.Rendering.Extensions.md#OFT_Rendering_Extensions_Compare_OFT_Rendering_Tools_RenderAdjustableArrowCap_OFT_Rendering_Tools_RenderAdjustableArrowCap_)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### RenderAdjustableArrowCap(float, float)

 Initializes a new instance of the OFT.Rendering.AdjustableArrowCap class with the specified width and height. The arrow end caps created with this constructor are always filled.

```
public RenderAdjustableArrowCap(float width, float height)
```

#### Parameters

**`width` float**

 The width of the arrow.

**`height` float**

 The height of the arrow.

## Properties

### Height

 Gets or sets the height of the arrow cap.

```
public float Height { get; }
```

#### Property Value

**float**

 The height of the arrow cap.

### Width

 Gets or sets the width of the arrow cap.

```
public float Width { get; }
```

#### Property Value

**float**

 The width, in units, of the arrow cap.

## Methods

### Equals(RenderAdjustableArrowCap?)

 Determines whether `other` has the same width and height. The fill flag is not compared.

Added in ATAS 8.0.15.

```
public bool Equals(RenderAdjustableArrowCap? other)
```

#### Parameters

**`other` [RenderAdjustableArrowCap](OFT.Rendering.Tools.RenderAdjustableArrowCap.md)**

 Cap to compare with.

#### Returns

**bool**

 [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) when the sizes are equal; [false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) for [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null).
