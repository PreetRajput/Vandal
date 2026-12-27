using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Diagnostics;
using Vandal.SDK;

public class VandalQueryInterceptor : DbCommandInterceptor
{
    private readonly RequestTrace requestTrace;
    public VandalQueryInterceptor(RequestTrace request)
    {
        requestTrace = request;
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        requestTrace.Queries.Add(new SqlQuery(
                    command.CommandText,
                    eventData.Duration.TotalMilliseconds));
        return new ValueTask<DbDataReader>(result);
    }
}