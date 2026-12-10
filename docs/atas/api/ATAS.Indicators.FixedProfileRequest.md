<!-- Fonte: https://docs.atas.net/api/ATAS.Indicators.FixedProfileRequest.html, scaricata il 2026-11-12 -->

# Class FixedProfileRequest

**Namespace**
ATAS.[Indicators](ATAS.Indicators.md)

**Assembly**
ATAS.Indicators.dll

 Represents a request for a fixed profile with a specific period.

```
public class FixedProfileRequest
```

**Inheritance**

 object

 FixedProfileRequest

**Extension Methods**

 [Extensions.ConvertToMyTrade(T, Portfolio, Security, Action)](ATAS.DataFeedsCore.Extensions.md#ATAS_DataFeedsCore_Extensions_ConvertToMyTrade__1___0_ATAS_DataFeedsCore_Portfolio_ATAS_DataFeedsCore_Security_System_Action_ATAS_DataFeedsCore_MyTrade___0__)

 [LoggerHelper.DisposeLogger(object)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_DisposeLogger_System_Object_)

 [LoggerHelper.LogDebug(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogDebug_System_Object_System_String_System_Object___)

 [LoggerHelper.LogError(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogError(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogError_System_Object_System_String_System_Object___)

 [LoggerHelper.LogFatal(object, string, Exception, bool)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogFatal_System_Object_System_String_System_Exception_System_Boolean_)

 [LoggerHelper.LogInfo(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogInfo_System_Object_System_String_System_Object___)

 [LoggerHelper.LogWarn(object, string, params object?[])](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_LogWarn_System_Object_System_String_System_Object___)

## Constructors

### FixedProfileRequest(FixedProfilePeriods)

 Initializes a new instance of the [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md) class with the specified period.

```
public FixedProfileRequest(FixedProfilePeriods period)
```

#### Parameters

**`period` [FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)**

 The fixed profile period to be used in the request.

### FixedProfileRequest(FixedProfilePeriods, long?)

 Initializes a new instance of the [FixedProfileRequest](ATAS.Indicators.FixedProfileRequest.md) class with the specified period.

```
public FixedProfileRequest(FixedProfilePeriods period, long? tradingSession)
```

#### Parameters

**`period` [FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)**

 The fixed profile period to be used in the request.

**`tradingSession` long?**

 The fixed profile session type to be used in the request.

## Properties

### Period

 Gets the fixed profile period associated with this request.

```
public FixedProfilePeriods Period { get; }
```

#### Property Value

**[FixedProfilePeriods](ATAS.Indicators.FixedProfilePeriods.md)**

### TradingSession

 Gets the fixed profile trading session identifier (ETH/RTH/etc.) associated with this request.

```
public long? TradingSession { get; }
```

#### Property Value

**long?**
