<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.html, scaricata il 2026-11-12 -->

# Namespace OFT.Attributes

### Classes

**[EnabledWhenAttribute](OFT.Attributes.EnabledWhenAttribute.md)**

 Keeps the property editable only when the specified source property's value
matches one of the provided values; otherwise the editor is disabled (greyed out)
in the settings UI. Mirrors [VisibleWhenAttribute](OFT.Attributes.VisibleWhenAttribute.md) but disables the
editor instead of hiding the row — use this when the property should stay visible
so the user knows it exists, yet cannot be changed in the current mode.

Added in ATAS 8.0.15.

**[Extensions](OFT.Attributes.Extensions.md)**

 Reads the link and logo attributes of a class.

**[FeatureIdAttribute](OFT.Attributes.FeatureIdAttribute.md)**

 The identifier of the module a distributed class belongs to: the platform offers the class only to the accounts
that have access to that module in the Personal Area. A class without it is available to anyone who has the file.

**[HelpLinkAttribute](OFT.Attributes.HelpLinkAttribute.md)**

 A link to a page about the class (an indicator, a strategy, a connector), shown in its settings window.

**[IgnoreCloneAttribute](OFT.Attributes.IgnoreCloneAttribute.md)**

 Excludes the property or field from the copy when the platform clones the object (for example the settings of a
SmartDOM column).

**[LogoAttribute](OFT.Attributes.LogoAttribute.md)**

 The logo of a connector or an indicator: an image resource of the same assembly, shown next to it in the lists
of the platform.

**[MappingAttribute](OFT.Attributes.MappingAttribute.md)**

 Keeps the name of the property when the assembly is obfuscated, for properties that are matched by name (for
example when the platform maps objects to one another).

**[ModuleHelpLinkAttribute](OFT.Attributes.ModuleHelpLinkAttribute.md)**

 A help link of a platform module, opened by the help button of its panel.

Added in ATAS 8.0.15.

**[ParameterAttribute](OFT.Attributes.ParameterAttribute.md)**

 Adds the value of the property to the description of the indicator: the text in brackets after its name, for
example in the list of selected indicators.

**[ReferralLinkAttribute](OFT.Attributes.ReferralLinkAttribute.md)**

 A referral link to open an account with the broker or exchange of a connector, offered in the list of connection
types.

**[RegisterLinkAttribute](OFT.Attributes.RegisterLinkAttribute.md)**

 Adds a link (for example to register an account with a broker) to the description area of the settings window of
a connector or an indicator, after its help link. A class may have several; they are shown by [Order](OFT.Attributes.RegisterLinkAttribute.md#OFT_Attributes_RegisterLinkAttribute_Order).

Added in ATAS 8.0.15.

**[RequiredWhenAttribute](OFT.Attributes.RequiredWhenAttribute.md)**

 Behaves like System.ComponentModel.DataAnnotations.RequiredAttribute, but only while the specified source
property's value matches one of the provided values; otherwise the property is
always considered valid. Derives from System.ComponentModel.DataAnnotations.RequiredAttribute so it is
enforced even by validators that run required-only checks
(e.g. `Validator.TryValidateObject` with `validateAllProperties: false`).

Added in ATAS 8.0.15.

**[SupportedExchangesAttribute](OFT.Attributes.SupportedExchangesAttribute.md)**

 Specifies the exchange codes supported by a connector.
The attribute accepts a type containing public const string fields,
each representing a supported exchange code.

Added in ATAS 8.0.15.

**[TabAttribute](OFT.Attributes.TabAttribute.md)**

 Attribute that assigns a property or all properties of a class to a named tab
in the settings UI. Use alongside System.ComponentModel.DataAnnotations.DisplayAttribute
for property display metadata (Name, GroupName, Description, Order).

Added in ATAS 8.0.15.

**[VisibleWhenAttribute](OFT.Attributes.VisibleWhenAttribute.md)**

 Makes the property visible only when the specified source property's value
matches one of the provided values. Used for dynamic property visibility
in the settings UI (e.g., showing/hiding properties based on a mode enum).

Added in ATAS 8.0.15.

### Enums

**[DataSeriesTypes](OFT.Attributes.DataSeriesTypes.md)**

 Enumerates the types of data series available for display on a chart.
