<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.DrawingLayout.html, scaricata il 2026-11-12 -->

# Class DrawingLayout

**Namespace**
OFT.[Rendering](OFT.Rendering.md)

**Assembly**
OFT.Rendering.dll

 Represents a layout used for drawing operations.

```
public class DrawingLayout
```

**Inheritance**

 object

 DrawingLayout

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Remarks

 Threading: producers may bump the content version ([Invalidate()](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_Invalidate) /
[Modified](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_Modified)) from any thread, but rendering a layout is single-threaded by
contract — [BeginRender(RenderContext)](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_BeginRender_OFT_Rendering_Context_RenderContext_)/[EndRender(RenderContext)](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_EndRender_OFT_Rendering_Context_RenderContext_) of the same layout must not
overlap (the version staged for commit is a single slot). WPF serializes frames per
control, PlatformX per chart.

## Constructors

### DrawingLayout()

 Initializes a new instance of the [DrawingLayout](OFT.Rendering.DrawingLayout.md) class.

```
public DrawingLayout()
```

## Fields

### ID

 Process-wide sequence number of the layout, assigned at construction; identifies the layout in serialized command buffers.

```
public readonly int ID
```

#### Field Value

**int**

## Properties

### ContentVersion

 Gets the version of the layout content. Producers bump it (via [Invalidate()](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_Invalidate))
whenever the content changes.

Added in ATAS 8.0.15.

```
public long ContentVersion { get; }
```

#### Property Value

**long**

### Height

 Gets the height of the drawing layout.

```
public int Height { get; }
```

#### Property Value

**int**

### Modified

 Gets or sets flag that this layout must be re-rendered.
Invalidation needed if one of child layouts was changed or cached bitmaps were lost (resize).
Setting [true](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) is an alias for [Invalidate()](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_Invalidate); setting
[false](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool) is a no-op — dirtiness is cleared only by committing a rendered
version, never by the producer, so a dropped frame cannot mark stale content as valid.

```
public bool Modified { get; set; }
```

#### Property Value

**bool**

### Name

 Gets or sets the name of layout for debugging.

```
public string Name { get; set; }
```

#### Property Value

**string**

### Size

 Gets the size of the drawing layout as a [Size](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_Size) object.

```
public Size Size { get; }
```

#### Property Value

**Size**

### Width

 Gets the width of the drawing layout.

```
public int Width { get; }
```

#### Property Value

**int**

## Methods

### BeginRender(RenderContext)

 Begins rendering the layout using the specified parent render context.

```
public RenderContext BeginRender(RenderContext parentRenderContext)
```

#### Parameters

**`parentRenderContext` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

 The parent render context to use for rendering.

#### Returns

**[RenderContext](OFT.Rendering.Context.RenderContext.md)**

 The render context used for rendering the layout.

#### Exceptions

**ArgumentNullException**

 Thrown if the `parentRenderContext` is null.

**[RenderException](OFT.Rendering.RenderException.md)**

 Thrown if the render context creation fails.

### Clear()

 Marks the layout as modified, indicating that it needs to be redrawn.

```
public void Clear()
```

### CommitRenderedVersion(long)

 Commits a rendered content version after the frame that carried it was successfully
presented. Monotonic: an older version never overwrites a newer commit.

Added in ATAS 8.0.15.

```
public void CommitRenderedVersion(long version)
```

#### Parameters

**`version` long**

### EndRender(RenderContext)

 Ends rendering the layout using the specified render context.

```
public void EndRender(RenderContext renderContext)
```

#### Parameters

**`renderContext` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

 The render context used for rendering the layout.

#### Exceptions

**[RenderException](OFT.Rendering.RenderException.md)**

 Thrown if the specified `renderContext` is null. Make sure to call [BeginRender(RenderContext)](OFT.Rendering.DrawingLayout.md#OFT_Rendering_DrawingLayout_BeginRender_OFT_Rendering_Context_RenderContext_) before calling this method.

### Invalidate()

 Marks the layout content as changed so it will be re-rendered.

Added in ATAS 8.0.15.

```
public void Invalidate()
```

### SetSizeAndCheckIsNeedToRedraw(RenderContext, int, int)

 Sets the size of the layout and checks if the layout needs to be redrawn.

```
public bool SetSizeAndCheckIsNeedToRedraw(RenderContext parentRenderContext, int width, int height)
```

#### Parameters

**`parentRenderContext` [RenderContext](OFT.Rendering.Context.RenderContext.md)**

 The parent render context used for checking font anti-aliasing settings.

**`width` int**

 The new width of the layout.

**`height` int**

 The new height of the layout.

#### Returns

**bool**

 True if the layout needs to be redrawn, otherwise false.

### ToString()

```
public override string ToString()
```

#### Returns

**string**
