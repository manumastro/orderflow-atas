<!-- Fonte: https://docs.atas.net/api/OFT.Attributes.Extensions.html, scaricata il 2026-11-12 -->

# Class Extensions

**Namespace**
OFT.[Attributes](OFT.Attributes.md)

**Assembly**
OFT.Attributes.dll

 Reads the link and logo attributes of a class.

```
public static class Extensions
```

**Inheritance**

 object

 Extensions

## Methods

### GetHelpLink(Type)

 Gets the address of the help link of the class ([HelpLinkAttribute](OFT.Attributes.HelpLinkAttribute.md)).

Added in ATAS 8.0.15.

```
public static string GetHelpLink(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**string**

 The address, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the class has no help link.

### GetHelpLinkAndModuleName(Type)

 Gets the module help link of the class ([ModuleHelpLinkAttribute](OFT.Attributes.ModuleHelpLinkAttribute.md)).

Added in ATAS 8.0.15.

```
public static (string, string) GetHelpLinkAndModuleName(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**(string, string)**

 The address and the module name; both [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the class has none.

### GetHelpLinkText(Type)

 Gets the text of the help link of the class ([HelpLinkAttribute](OFT.Attributes.HelpLinkAttribute.md)).

Added in ATAS 8.0.15.

```
public static string GetHelpLinkText(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**string**

 The text, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the class has no help link or the link has no text.

### GetLogoUri(Type)

 Gets the address of the logo resource of the class ([LogoAttribute](OFT.Attributes.LogoAttribute.md)).

Added in ATAS 8.0.15.

```
public static Uri GetLogoUri(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**Uri**

 The resource address, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the class has no logo.

### GetReferralLink(Type)

 Gets the referral link of the class ([ReferralLinkAttribute](OFT.Attributes.ReferralLinkAttribute.md)).

Added in ATAS 8.0.15.

```
public static string GetReferralLink(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**string**

 The address, or [null](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null) when the class has none.

### GetRegisterLinks(Type)

 Gets the [RegisterLinkAttribute](OFT.Attributes.RegisterLinkAttribute.md) links of the class, inherited ones included, by their order.

Added in ATAS 8.0.15.

```
public static IReadOnlyList GetRegisterLinks(this Type type)
```

#### Parameters

**`type` Type**

 The class.

#### Returns

**IReadOnlyList**

 The links; empty when there are none.
