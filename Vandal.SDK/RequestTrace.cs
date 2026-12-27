using System;
using System.Collections.Generic;
using System.Text;

namespace Vandal.SDK
{
    public class RequestTrace
    {
        public List<SqlQuery> Queries { get; } = new();
    }

    public record SqlQuery(string Sql, double DurationMs);
}
