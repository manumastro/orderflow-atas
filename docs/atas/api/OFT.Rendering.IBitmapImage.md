<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.IBitmapImage.html, scaricata il 2026-11-12 -->

# Interface IBitmapImage

**Namespace**
OFT.[Rendering](OFT.Rendering.md)

**Assembly**
OFT.Rendering.dll

 Raster image in a backend-neutral form, drawn with `RenderContext.DrawStaticImage(IBitmapImage, Rectangle)`.
Backends read the raw pixel rows from [GetData()](OFT.Rendering.IBitmapImage.md#OFT_Rendering_IBitmapImage_GetData).

```
public interface IBitmapImage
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

## Properties

### PixelFormat

 Gets the pixel format of the data returned by [GetData()](OFT.Rendering.IBitmapImage.md#OFT_Rendering_IBitmapImage_GetData). The Skia-based backends treat the data as
32-bit BGRA with premultiplied alpha regardless of this value.

```
PixelFormat PixelFormat { get; }
```

#### Property Value

**PixelFormat**

### Size

 Gets the image size in pixels.

```
Size Size { get; }
```

#### Property Value

**Size**

## Methods

### GetData()

 Returns the pixel data row by row, top row first; the row stride is the data length divided by the image height.

```
ReadOnlySpan GetData()
```

#### Returns

**ReadOnlySpan**

 The pixel data.
