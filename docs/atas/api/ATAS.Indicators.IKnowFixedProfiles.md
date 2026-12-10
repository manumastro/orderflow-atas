<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.IKnowFixedProfiles.html, scaricata il 2026-11-12 -->

# Interface IKnowFixedProfiles

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents an interface for objects that know fixed profiles and can request them.

```
public interface IKnowFixedProfiles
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

### GetFixedProfile(FixedProfileRequest)

 Requests a fixed profile based on the specified [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md).

```
[Obsolete]
void GetFixedProfile(FixedProfileRequest request)
```

#### Parameters

**`request` [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md)**

 The request containing the fixed profile period.

### RequestFixedProfileAsync(FixedProfileRequest)

 Asynchronously requests a fixed market profile parameterized with [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md).

```
Task RequestFixedProfileAsync(FixedProfileRequest request)
```

#### Parameters

**`request` [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md)**

 The request containing the fixed profile period.

#### Returns

**Task**

## Events

### FixedProfileBothCandlesReceived

 Event that is triggered when both the main and secondary indicator candles of a fixed profile are received.

```
[Obsolete]
event Action FixedProfileBothCandlesReceived
```

#### Event Type

**Action**

### FixedProfileReceived

 [Obsolete] Event that is triggered when a fixed profile is received.

```
[Obsolete]
event Action FixedProfileReceived
```

#### Event Type

**Action**
