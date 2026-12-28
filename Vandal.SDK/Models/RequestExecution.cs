using System;
using System.Collections.Generic;
using System.Text;

namespace Vandal.SDK.Models
{
      public class RequestExecution
        {
            public string? Method { get; set; }
            public string? Endpoint { get; set; }
            public int StatusCode { get; set; }
            public long DurationMs { get; set; }
            public List<SqlQuery> Queries { get; set; } = new();
        }
}
