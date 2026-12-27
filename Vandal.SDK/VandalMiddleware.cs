using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Text.Json;
using Vandal.SDK;
using Vandal.SDK.Models;

public class VandalMiddleware
{
    private readonly RequestDelegate _next;

    public VandalMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, RequestTrace _trace)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        var execution = new RequestExecution
        {
            Method = context.Request.Method,
            Endpoint = context.Request.Path,
            StatusCode = context.Response.StatusCode,
            DurationMs = stopwatch.ElapsedMilliseconds,
            Queries = _trace.Queries
        };
        Directory.CreateDirectory("vandal-traces");

        var json = JsonSerializer.Serialize(execution,
            new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(
            $"vandal-traces/{Guid.NewGuid()}.json", json);

        Console.WriteLine(
            $"{context.Request.Method} " +
            $"{context.Request.Path} | " +
            $"{context.Response.StatusCode} | " +
            $"{stopwatch.ElapsedMilliseconds}ms");

        foreach (var query in _trace.Queries)
        {
            Console.WriteLine($"{query.Sql} | {query.DurationMs}ms");
        }
    }
}