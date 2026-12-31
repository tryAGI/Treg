/*
order: 20
title: Call a tool
slug: call-tool
*/

namespace Treg.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    [TestCategory("Live")]
    public async Task Example_CallTool()
    {
        using var client = GetAuthenticatedClient();

        //// The free route is never charged. Without the suffix set MaximumCostUsd, and an idempotency key for safe retries.
        var result = await client.CallAsync("treg.web.search" + TregClient.FreeSuffix, new TregCall
        {
            JsonBody = """{"query":"AI agents"}""",
            MaximumCostUsd = 0.01m,
        });

        Console.WriteLine($"{result.StatusCode}, ${result.CostUsd}, served by {result.ServedBy}");
        Console.WriteLine(result.EnsureSuccess().ReadText());
    }
}
