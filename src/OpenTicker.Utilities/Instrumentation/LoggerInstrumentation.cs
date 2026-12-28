using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Instrumentation
{
    /// <summary>
    /// No-operation implementation of IOpenTickerInstrumentation
    /// </summary>
    public sealed class LoggerInstrumentation : OpenTickerBaseLoggerInstrumentation, IOpenTickerInstrumentation
    {
        public LoggerInstrumentation(ILogger<LoggerInstrumentation> logger, SchedulerOptionsBuilder optionsBuilder) : base(logger,  optionsBuilder.NodeIdentifier)
        {
        }

        public override Activity StartJobActivity(string activityName, InternalFunctionContext context)
            => null;
    }
}