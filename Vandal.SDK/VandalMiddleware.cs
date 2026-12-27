using Microsoft.AspNetCore.Http;
using System.Diagnostics;

public class VandalMiddleware
{
    private readonly RequestDelegate _next;

    public VandalMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        Console.WriteLine(
            $"{context.Request.Method} " +
            $"{context.Request.Path} | " +
            $"{context.Response.StatusCode} | " +
            $"{stopwatch.ElapsedMilliseconds}ms");
    }
}