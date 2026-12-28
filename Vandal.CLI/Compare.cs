using System.Text.Json;
using Vandal.SDK.Models;

var baseline = JsonSerializer.Deserialize<RequestExecution>(
    await File.ReadAllTextAsync(args[0]));

var candidate = JsonSerializer.Deserialize<RequestExecution>(
    await File.ReadAllTextAsync(args[1]));

if (baseline.Method != candidate.Method ||
    baseline.Endpoint != candidate.Endpoint)
{
    Console.WriteLine("Cannot compare different endpoints.");
    return;
}

int difference = candidate.Queries.Count
               - baseline.Queries.Count;

Console.WriteLine($"Queries: {baseline.Queries.Count} → {candidate.Queries.Count}");

if (difference > 0)
{
    Console.WriteLine($"Potential regression: +{difference} queries");
}