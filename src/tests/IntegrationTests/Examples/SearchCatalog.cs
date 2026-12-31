/*
order: 10
title: Search the catalog
slug: search-catalog
*/

namespace Treg.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    [TestCategory("Live")]
    public async Task Example_SearchCatalog()
    {
        //// The catalog is public: searching and reading a tool needs no key.
        using var client = new TregClient();

        var answer = await client.Catalog.CatalogSearchAsync(q: "web search", limit: 5);
        foreach (var tool in answer.Results ?? [])
        {
            Console.WriteLine($"{tool.Id}: {tool.Summary} (${tool.Cost?.Usd})");
        }

        var details = await client.Catalog.CatalogEndpointAsync("treg.web.search");
        Console.WriteLine(details.CallTemplate);

        answer.Results.Should().NotBeNullOrEmpty();
        details.Endpoint!.Id.Should().Be("treg.web.search");
    }
}
