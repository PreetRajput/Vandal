using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

public class VandalQueryInterceptor : DbCommandInterceptor
{
    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine(command.CommandText);
        Console.WriteLine(eventData.Duration);

        return new ValueTask<DbDataReader>(result);
    }
}