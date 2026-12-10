<!-- Fonte: https://docs.atas.net/api/Utils.Common.Logging.html, scaricata il 2026-11-12 -->

# Namespace Utils.Common.Logging

### Classes

**[LoggerHelper](Utils.Common.Logging.LoggerHelper.md)**

 Extension methods that write log records through log4net. The records go to the appenders configured by Utils.Common.Logging.Logger
(the log files) and to the Utils.Common.Logging.ILoggerListener instances added to it.
For an [ILoggerSource](Utils.Common.Logging.ILoggerSource.md) sender the record is written under the source's [LoggerName](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_LoggerName) and
discarded when its level is below the effective level of the source (see [GetLoggingLevel(ILoggerSource)](Utils.Common.Logging.LoggerHelper.md#Utils_Common_Logging_LoggerHelper_GetLoggingLevel_Utils_Common_Logging_ILoggerSource_)). For any other sender
it is written under the full name of the sender's type (or under the string itself when the sender is a string) with the
Info level, so Debug records of such senders are discarded.
Format strings use string.Format(string, params object[]) placeholders. The log4net logger is cached per sender and
released when the sender is garbage collected.

### Interfaces

**[ILoggerSource](Utils.Common.Logging.ILoggerSource.md)**

 An object that writes its own log records under its own name and level. Sources form a tree through
[ParentLoggerSource](Utils.Common.Logging.ILoggerSource.md#Utils_Common_Logging_ILoggerSource_ParentLoggerSource): a source with [Inherit](Utils.Common.Logging.LoggingLevel.md#Utils_Common_Logging_LoggingLevel_Inherit) uses the level of the nearest ancestor
that sets one. Write records with the [LoggerHelper](Utils.Common.Logging.LoggerHelper.md) extension methods such as `this.LogInfo(...)`.

### Enums

**[LoggingLevel](Utils.Common.Logging.LoggingLevel.md)**

 The minimum severity of the messages a logger source writes; messages of a lower level are discarded.
