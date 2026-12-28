using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Instrumentation;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Instrumentation.OpenTelemetry;

internal class OpenTelemetryInstrumentation : OpenTickerBaseLoggerInstrumentation , IOpenTickerInstrumentation
{
    private readonly ILogger<OpenTelemetryInstrumentation> _logger;
    private static readonly ActivitySource ActivitySource = new("OpenTicker", "1.0.0");

    public OpenTelemetryInstrumentation(ILogger<OpenTelemetryInstrumentation> logger, SchedulerOptionsBuilder optionsBuilder) : base(logger, optionsBuilder.NodeIdentifier)
    {
        _logger = logger;
    }

    public override Activity? StartJobActivity(string activityName, InternalFunctionContext context)
    {
        var activity = ActivitySource.StartActivity(activityName);
            
        if (activity != null)
        {
            activity.SetTag("openticker.job.id", context.TickerId.ToString());
            activity.SetTag("openticker.job.type", context.Type.ToString());
            activity.SetTag("openticker.job.function", context.FunctionName);
            activity.SetTag("openticker.job.priority", context.CachedPriority.ToString());
            activity.SetTag("openticker.job.machine", InstanceIdentifier);
            activity.SetTag("openticker.job.retries", context.Retries);
                
            if (context.ParentId.HasValue)
            {
                activity.SetTag("openticker.job.parent_id", context.ParentId.Value.ToString());
            }

            if (context.Type == TickerType.TimeTicker && context.ParentId.HasValue)
            {
                activity.SetTag("openticker.job.run_condition", context.RunCondition.ToString());
            }
        }
            
        return activity;
    }

    public override void LogJobEnqueued(string jobType, string functionName, Guid jobId, string? enqueuedFrom = null)
    {
        using var activity = ActivitySource.StartActivity("openticker.job.enqueued");
        activity?.SetTag("openticker.job.id", jobId.ToString());
        activity?.SetTag("openticker.job.type", jobType);
        activity?.SetTag("openticker.job.function", functionName);
            
        // Get detailed caller information for OpenTelemetry
        var callerInfo = string.IsNullOrEmpty(enqueuedFrom) ? CallerInfoHelper.GetCallerInfo(6) : enqueuedFrom;
        activity?.SetTag("openticker.job.enqueued_from", callerInfo);
            
        _logger.LogInformation("OpenTicker Job enqueued: {JobType} - {Function} ({JobId}) from {EnqueuedFrom}", 
            jobType, functionName, jobId, callerInfo);
    }

    public override void LogJobCompleted(Guid jobId, string functionName, long executionTimeMs, bool success)
    {
        using var activity = ActivitySource.StartActivity("openticker.job.completed");
        activity?.SetTag("openticker.job.id", jobId.ToString());
        activity?.SetTag("openticker.job.function", functionName);
        activity?.SetTag("openticker.job.execution_time_ms", executionTimeMs);
        activity?.SetTag("openticker.job.success", success);
            
        // Set activity status based on success
        if (activity != null)
        {
            activity.SetStatus(success ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
        }
            
        base.LogJobCompleted(jobId, functionName, executionTimeMs, success);
    }

    public override void LogJobFailed(Guid jobId, string functionName, Exception exception, int retryCount)
    {
        using var activity = ActivitySource.StartActivity("openticker.job.failed");
        activity?.SetTag("openticker.job.id", jobId.ToString());
        activity?.SetTag("openticker.job.function", functionName);
        activity?.SetTag("openticker.job.retry_count", retryCount);
        activity?.SetTag("openticker.job.error_type", exception.GetType().Name);
        activity?.SetTag("openticker.job.error_message", exception.Message);
            
        if (activity != null)
        {
            activity.SetStatus(ActivityStatusCode.Error, exception.Message);
            // Record exception information in tags instead of RecordException (not available in all .NET versions)
            if (exception.StackTrace != null)
            {
                activity.SetTag("openticker.job.error_stack_trace", exception.StackTrace);
            }
        }
            
        base.LogJobFailed(jobId, functionName, exception, retryCount);
    }

    public override void LogJobCancelled(Guid jobId, string functionName, string reason)
    {
        using var activity = ActivitySource.StartActivity("openticker.job.cancelled");
        activity?.SetTag("openticker.job.id", jobId.ToString());
        activity?.SetTag("openticker.job.function", functionName);
        activity?.SetTag("openticker.job.cancellation_reason", reason);
            
        if (activity != null)
        {
            activity.SetStatus(ActivityStatusCode.Error, reason);
        }
            
        base.LogJobCancelled(jobId, functionName, reason);
    }

    public override void LogJobSkipped(Guid jobId, string functionName, string reason)
    {
        using var activity = ActivitySource.StartActivity("openticker.job.skipped");
        activity?.SetTag("openticker.job.id", jobId.ToString());
        activity?.SetTag("openticker.job.function", functionName);
        activity?.SetTag("openticker.job.skip_reason", reason);
            
        base.LogJobSkipped(jobId, functionName, reason);
    }

    public override void LogSeedingDataStarted(string seedingDataType)
    {
        using var activity = ActivitySource.StartActivity("openticker.seeding.started");
        activity?.SetTag("openticker.seeding.type", seedingDataType);
        activity?.SetTag("openticker.seeding.environment", InstanceIdentifier);
            
        base.LogSeedingDataStarted(seedingDataType);
    }

    public override void LogSeedingDataCompleted(string seedingDataType)
    {
        using var activity = ActivitySource.StartActivity("openticker.seeding.completed");
        activity?.SetTag("openticker.seeding.type", seedingDataType);
        activity?.SetTag("openticker.seeding.environment", InstanceIdentifier);
            
        base.LogSeedingDataCompleted(seedingDataType);
    }

    public override void LogRequestDeserializationFailure(string requestType, string functionName, Guid tickerId, TickerType type, Exception exception)
    {
        using var activity = ActivitySource.StartActivity("openticker.job_request_serialization.failed");
        activity?.SetTag("openticker.job.id", tickerId.ToString());
        activity?.SetTag("openticker.job.function", functionName);
        activity?.SetTag("openticker.job.cancellation_reason", exception.Message);
        base.LogRequestDeserializationFailure(requestType, functionName, tickerId, type, exception);
    }
}