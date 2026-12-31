# Call a tool



This example assumes `using Treg;` is in scope and `apiKey` contains your Treg API key.

```csharp
using var client = new TregClient(apiKey);

// The free route is never charged. Without the suffix set MaximumCostUsd, and an idempotency key for safe retries.
var result = await client.CallAsync("treg.web.search" + TregClient.FreeSuffix, new TregCall
{
    JsonBody = """{"query":"AI agents"}""",
    MaximumCostUsd = 0.01m,
});

Console.WriteLine($"{result.StatusCode}, ${result.CostUsd}, served by {result.ServedBy}");
Console.WriteLine(result.EnsureSuccess().ReadText());
```