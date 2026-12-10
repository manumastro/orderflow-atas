<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.SmartDom.html, scaricata il 2026-11-12 -->

# Namespace ATAS.Indicators.SmartDom

### Classes

**[SmartDomColumn](ATAS.Indicators.SmartDom.SmartDomColumn.md)**

 Base class of a SmartDOM column written in a custom assembly. Derive from it, mark the class with
[SmartDomColumnAttribute](ATAS.Indicators.SmartDom.SmartDomColumnAttribute.md), give it a public parameterless constructor and override
[OnDrawCell(RenderContext, SmartDomCell)](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnDrawCell_OFT_Rendering_Context_RenderContext_ATAS_Indicators_SmartDom_SmartDomCell_); the other hooks are optional.

Not in ATAS 8.0.15 yet: available from the next version.

**[SmartDomColumnAttribute](ATAS.Indicators.SmartDom.SmartDomColumnAttribute.md)**

 Marks a class derived from [SmartDomColumn](ATAS.Indicators.SmartDom.SmartDomColumn.md) as a SmartDOM column and supplies its
discovery metadata. The platform lists only columns that carry this attribute.

Not in ATAS 8.0.15 yet: available from the next version.

### Structs

**[SmartDomCell](ATAS.Indicators.SmartDom.SmartDomCell.md)**

 One cell of a SmartDOM column: the price row it belongs to and where it is drawn.

```
 Not in ATAS 8.0.15 yet: available from the next version.

```

### Interfaces

**[ISmartDomColumnContext](ATAS.Indicators.SmartDom.ISmartDomColumnContext.md)**

 Read-only view of the SmartDOM a [SmartDomColumn](ATAS.Indicators.SmartDom.SmartDomColumn.md) is shown in: the instrument, the order book,
the visible price range and the drawing resources. Available through [Context](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_Context)
from [OnInitialize()](ATAS.Indicators.SmartDom.SmartDomColumn.md#ATAS_Indicators_SmartDom_SmartDomColumn_OnInitialize) on. The members may be read from any column callback.

Not in ATAS 8.0.15 yet: available from the next version.
