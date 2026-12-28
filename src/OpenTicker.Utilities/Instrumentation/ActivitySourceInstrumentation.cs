using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Instrumentation;

public class ActivitySourceInstrumentation(ILogger<ActivitySourceInstrumentation> logger, SchedulerOptionsBuilder optionsBuilder)
  : OpenTickerBaseLoggerInstrumentation(logger, optionsBuilder.NodeIdentifier)
  , IOpenTickerInstrumentation
{
  private static readonly ActivitySource ActivitySource = new("OpenTicker", "1.0.0");

  public override Activity StartJobActivity(string activityName, InternalFunctionContext context)
  {
    if (ActivitySource.StartActivity(activityName) is not { } activity)
      return null;

    activity.SetTag("openticker.job.id", context.TickerId.ToString());
    activity.SetTag("openticker.job.type", context.Type.ToString());
    activity.SetTag("openticker.job.function", context.FunctionName);
    activity.SetTag("openticker.job.priority", context.CachedPriority.ToString());
    activity.SetTag("openticker.job.machine", InstanceIdentifier);
    activity.SetTag("openticker.job.retries", context.Retries);

    if (context.ParentId.HasValue)
      activity.SetTag("openticker.job.parent_id", context.ParentId.Value.ToString());

    if (context.Type == TickerType.TimeTicker && context.ParentId.HasValue)
      activity.SetTag("openticker.job.run_condition", context.RunCondition.ToString());

    return activity;
  }

  public override void LogJobEnqueued(string jobType, string functionName, Guid jobId, string enqueuedFrom = null)
  {
    // Get detailed caller information for OpenTelemetry
    var callerInfo = string.IsNullOrEmpty(enqueuedFrom) ? CallerInfoHelper.GetCallerInfo(6) : enqueuedFrom;
    base.LogJobEnqueued(jobType, functionName, jobId, callerInfo);

    using var activity = ActivitySource.StartActivity("openticker.job.enqueued");
    if (activity == null) return;

    activity.SetTag("openticker.job.id", jobId.ToString());
    activity.SetTag("openticker.job.type", jobType);
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.enqueued_from", callerInfo);
  }

  public override void LogJobCompleted(Guid jobId, string functionName, long executionTimeMs, bool success)
  {
    base.LogJobCompleted(jobId, functionName, executionTimeMs, success);

    using var activity = ActivitySource.StartActivity("openticker.job.completed");
    if (activity == null) return;

    activity.SetStatus(success ? ActivityStatusCode.Ok : ActivityStatusCode.Error);

    activity.SetTag("openticker.job.id", jobId.ToString());
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.execution_time_ms", executionTimeMs);
    activity.SetTag("openticker.job.success", success);
  }

  public override void LogJobFailed(Guid jobId, string functionName, Exception exception, int retryCount)
  {
    base.LogJobFailed(jobId, functionName, exception, retryCount);

    using var activity = ActivitySource.StartActivity("openticker.job.failed");
    if (activity == null) return;

    activity.SetStatus(ActivityStatusCode.Error, exception.Message);

    activity.SetTag("openticker.job.id", jobId.ToString());
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.retry_count", retryCount);
    activity.SetTag("openticker.job.error_type", exception.GetType().Name);
    activity.SetTag("openticker.job.error_message", exception.Message);

    // Record exception information in tags instead of RecordException (not available in all .NET versions)
    if (exception.StackTrace != null)
      activity.SetTag("openticker.job.error_stack_trace", exception.StackTrace);
  }

  public override void LogJobCancelled(Guid jobId, string functionName, string reason)
  {
    base.LogJobCancelled(jobId, functionName, reason);

    using var activity = ActivitySource.StartActivity("openticker.job.cancelled");
    if (activity == null) return;

    activity.SetStatus(ActivityStatusCode.Error, reason);

    activity.SetTag("openticker.job.id", jobId.ToString());
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.cancellation_reason", reason);
  }

  public override void LogJobSkipped(Guid jobId, string functionName, string reason)
  {
    base.LogJobSkipped(jobId, functionName, reason);

    using var activity = ActivitySource.StartActivity("openticker.job.skipped");
    if (activity == null) return;

    activity.SetTag("openticker.job.id", jobId.ToString());
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.skip_reason", reason);
  }

  public override void LogSeedingDataStarted(string seedingDataType)
  {
    base.LogSeedingDataStarted(seedingDataType);

    using var activity = ActivitySource.StartActivity("openticker.seeding.started");
    if (activity == null) return;

    activity.SetTag("openticker.seeding.type", seedingDataType);
    activity.SetTag("openticker.seeding.environment", InstanceIdentifier);
  }

  public override void LogSeedingDataCompleted(string seedingDataType)
  {
    base.LogSeedingDataCompleted(seedingDataType);

    using var activity = ActivitySource.StartActivity("openticker.seeding.completed");
    if (activity == null) return;

    activity.SetTag("openticker.seeding.type", seedingDataType);
    activity.SetTag("openticker.seeding.environment", InstanceIdentifier);
  }

  public override void LogRequestDeserializationFailure(string requestType, string functionName, Guid tickerId, TickerType type, Exception exception)
  {
    base.LogRequestDeserializationFailure(requestType, functionName, tickerId, type, exception);

    using var activity = ActivitySource.StartActivity("openticker.job_request_serialization.failed");
    if (activity == null) return;

    activity.SetTag("openticker.job.id", tickerId.ToString());
    activity.SetTag("openticker.job.function", functionName);
    activity.SetTag("openticker.job.cancellation_reason", exception.Message);
  }
}