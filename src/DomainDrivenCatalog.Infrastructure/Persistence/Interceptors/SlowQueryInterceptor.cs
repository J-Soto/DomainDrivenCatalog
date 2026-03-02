using System.Data.Common;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace DomainDrivenCatalog.Infrastructure.Persistence.Interceptors;

/// <summary>
/// EF Core interceptor that logs a warning when a query takes longer than 500ms.
/// Helps detect slow queries and potential N+1 problems.
/// </summary>
public sealed class SlowQueryInterceptor : DbCommandInterceptor
{
    private const int SlowQueryThresholdMs = 500;
    private readonly ILogger<SlowQueryInterceptor> _logger;

    public SlowQueryInterceptor(ILogger<SlowQueryInterceptor> logger)
    {
        _logger = logger;
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Duration.TotalMilliseconds > SlowQueryThresholdMs)
        {
            _logger.LogWarning(
                "⚠️ Slow Query detected ({ElapsedMs}ms). Possible N+1 issue. SQL: {Sql}",
                eventData.Duration.TotalMilliseconds,
                command.CommandText);
        }

        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
}
