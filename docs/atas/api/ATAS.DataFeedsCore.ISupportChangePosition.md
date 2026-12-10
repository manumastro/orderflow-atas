<!-- Fonte: https://docs.atas.net/api/ATAS.DataFeedsCore.ISupportChangePosition.html, scaricata il 2026-11-12 -->

# Interface ISupportChangePosition

**Namespace**
ATAS.[DataFeedsCore](ATAS.DataFeedsCore.md)

**Assembly**
ATAS.DataFeedsCore.dll

 Implemented by a connector that lets the user override the average price of a position it calculates itself.

```
public interface ISupportChangePosition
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

### CanSetPositionAveragePrice(Position)

 Checks whether the average price of the position can be changed, i.e. the connector calculates the position's average price itself.

```
bool CanSetPositionAveragePrice(Position position)
```

#### Parameters

**`position` [Position](ATAS.DataFeedsCore.Position.md)**

 The position.

#### Returns

**bool**

### SetPositionAveragePrice(Position, decimal)

 Sets the average price of the position and publishes the updated position. The change is applied asynchronously.

```
void SetPositionAveragePrice(Position position, decimal avgPrice)
```

#### Parameters

**`position` [Position](ATAS.DataFeedsCore.Position.md)**

 The position.

**`avgPrice` decimal**

 The new average price.
