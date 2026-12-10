<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Editors.PostValueModes.html, scaricata il 2026-11-12 -->

# Enum PostValueModes

**Namespace**
OFT.[Attributes](OFT.Attributes.md).[Editors](OFT.Attributes.Editors.md)

**Assembly**
OFT.Attributes.dll

 When the value typed into the editor of a setting is applied ([PostValueModeAttribute](OFT.Attributes.Editors.PostValueModeAttribute.md)).

```
public enum PostValueModes
```

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

## Fields

**`OnChanged = 0`**

 On every change.

**`OnLostFocus = 1`**

 When the editor loses focus.

**`Delayed = 2`**

 After a pause in typing ([DelayMilliseconds](OFT.Attributes.Editors.PostValueModeAttribute.md#OFT_Attributes_Editors_PostValueModeAttribute_DelayMilliseconds)).
