<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FavoriteByDefaultAttribute.html, scaricata il 2026-11-12 -->

# Class FavoriteByDefaultAttribute

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Adds the indicator to the user's favorites once, when it first appears in the indicators
catalog. Honored only for indicators the platform installed as personal-account modules;
any other custom indicator ignores it. Each indicator is seeded at most one time, so a user
who removes the star afterwards is not overridden on later launches.

Added in ATAS 8.0.15.

```
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class FavoriteByDefaultAttribute : Attribute
```

**Inheritance**

 object

 Attribute

 FavoriteByDefaultAttribute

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

 The platform matches this attribute by type name, so a module may declare its own
`FavoriteByDefaultAttribute` class (any namespace) instead of referencing this one.
That is the safe choice while platform builds whose SDK predates this type are still in
use: an attribute type missing from the loaded ATAS.Indicators makes every attribute
reflection call over the class throw, which would break the module on those builds.

## Constructors

### FavoriteByDefaultAttribute()

```
public FavoriteByDefaultAttribute()
```
