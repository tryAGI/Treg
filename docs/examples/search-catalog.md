# Search the catalog



This example assumes `using Treg;` is in scope and `apiKey` contains your Treg API key.

```csharp
// The catalog is public: searching and reading a tool needs no key.
using var client = new TregClient();

var answer = await client.Catalog.CatalogSearchAsync(q: "web search", limit: 5);
foreach (var tool in answer.Results ?? [])
{
    Console.WriteLine($"{tool.Id}: {tool.Summary} (${tool.Cost?.Usd})");
}

var details = await client.Catalog.CatalogEndpointAsync("treg.web.search");
Console.WriteLine(details.CallTemplate);
```