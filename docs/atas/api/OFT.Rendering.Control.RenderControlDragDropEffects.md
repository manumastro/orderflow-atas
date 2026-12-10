<!-- Fonte: https://docs.atas.net/api/OFT.Rendering.Control.RenderControlDragDropEffects.html, scaricata il 2026-11-12 -->

# Enum RenderControlDragDropEffects

**Namespace**
OFT.[Rendering](OFT.Rendering.md).[Control](OFT.Rendering.Control.md)

**Assembly**
OFT.Rendering.dll

 Framework-neutral drag-and-drop effect flags. Values match both
`System.Windows.DragDropEffects` and `System.Windows.Forms.DragDropEffects`,
so direct numeric casts between them are safe.

Added in ATAS 8.0.15.

```
[Flags]
public enum RenderControlDragDropEffects
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`None = 0`**

 The drop is not accepted.

**`Copy = 1`**

 The data is copied to the drop target.

**`Move = 2`**

 The data is moved to the drop target.

**`Link = 4`**

 The data is linked to the drop target.

**`Scroll = -2147483648`**

 The target scrolls while dragging.

**`All = Scroll | Copy | Move | Link`**

 Combination of [Copy](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_Copy), [Move](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_Move), [Link](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_Link) and [Scroll](OFT.Rendering.Control.RenderControlDragDropEffects.md#OFT_Rendering_Control_RenderControlDragDropEffects_Scroll).
