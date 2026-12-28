using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Vandal.SDK.Interfaces;
using Vandal.SDK.Models;

namespace Vandal.SDK.Services
{
    public class JsonRequestExecutionStore : IRequestExecutionStore
    {
        public async Task SaveAsync(RequestExecution execution)
        {
            Directory.CreateDirectory("vandal-traces");

            var json = JsonSerializer.Serialize(execution);

            await File.WriteAllTextAsync(
                $"vandal-traces/{Guid.NewGuid()}.json", json);
        }
    }
}
