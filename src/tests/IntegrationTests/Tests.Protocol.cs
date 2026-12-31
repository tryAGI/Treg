using System.Net;
using System.Text;

namespace Treg.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task Search_SendsTheFiltersAndReadsPrices()
    {
        var handler = new Handler("""
            {"query":"web search","count":1,"total":7,"results":[{"id":"treg.web.search","provider":"treg","name":"Web search",
            "method":"POST","cost":{"type":"per_call","value":{"min":0.001},"usd":0.004,"varies":true},"miss":{"status":404},"new_field":1}]}
            """);
        using var client = FakeClient(handler);

        var answer = await client.Catalog.CatalogSearchAsync(q: "web search", limit: 3, free: true);

        handler.Uri.Should().Be("https://treg.to/catalog/search?q=web%20search&limit=3&free=true");
        answer.Total.Should().Be(7);
        answer.Results.Should().ContainSingle();
        answer.Results![0].Id.Should().Be("treg.web.search");
        answer.Results[0].Cost!.Usd.Should().Be(0.004);
    }

    [TestMethod]
    public async Task Home_SendsTheTokenAndReadsTheBalance()
    {
        var handler = new Handler("""{"account":"a","team":"t","role":"owner","balance_micro":1250000,"own_tools":[]}""");
        using var client = FakeClient(handler);

        var home = await client.Home.HomeAsync();

        handler.Uri.Should().Be("https://treg.to/home");
        handler.Headers["X-Treg-Token"].Should().Be("test-token");
        home.BalanceMicro.Should().Be(1_250_000);
    }

    [TestMethod]
    public async Task Call_SendsTheInputTheLimitsAndTheToken()
    {
        var handler = new Handler("""{"results":[]}""", headers: new()
        {
            ["X-Treg-Cost-Micro"] = "4000",
            ["X-Treg-Call-Id"] = "call-1",
            ["X-Treg-Served-By"] = "exa",
            ["X-Treg-Result-State"] = "empty",
        });
        using var client = FakeClient(handler);

        var result = await client.CallAsync("treg.web.search:free", new TregCall
        {
            Query = [new("country", "ae"), new("tag", "a&b"), new("tag", "c")],
            JsonBody = """{"query":"Дубай"}""",
            MaximumCostUsd = 0.05m,
            IdempotencyKey = "key-1",
            Organization = "team",
        });

        handler.Method.Should().Be("POST");
        handler.Uri.Should().Be("https://treg.to/call/treg.web.search:free?country=ae&tag=a%26b&tag=c");
        handler.Body.Should().Be("""{"query":"Дубай"}""");
        handler.ContentType.Should().Be("application/json");
        handler.Headers["X-Treg-Token"].Should().Be("test-token");
        handler.Headers["X-Treg-Route-Max-Cost"].Should().Be("0.05");
        handler.Headers["Idempotency-Key"].Should().Be("key-1");
        handler.Headers["X-Treg-Org"].Should().Be("team");
        result.IsSuccess.Should().BeTrue();
        result.CostUsd.Should().Be(0.004m);
        result.CallId.Should().Be("call-1");
        result.ServedBy.Should().Be("exa");
        result.ResultState.Should().Be("empty");
        result.ReadJson().GetProperty("results").GetArrayLength().Should().Be(0);
    }

    [TestMethod]
    public async Task Call_WithoutABodyIsAGetAndKeepsThePath()
    {
        var handler = new Handler("ok");
        using var client = FakeClient(handler);

        await client.CallAsync("my-tool/v1/items");

        handler.Method.Should().Be("GET");
        handler.Uri.Should().Be("https://treg.to/call/my-tool/v1/items");
        handler.Headers.Should().NotContainKey("X-Treg-Route-Max-Cost");
    }

    [TestMethod]
    public async Task Call_TellsARefusalFromAProviderError()
    {
        using var refused = FakeClient(new Handler("""{"detail":"no balance"}""", HttpStatusCode.PaymentRequired,
            new() { ["X-Treg-Error"] = "1", ["X-Treg-Error-Code"] = "insufficient_balance" }));
        using var failed = FakeClient(new Handler("missing", HttpStatusCode.NotFound,
            new() { ["X-Treg-Cost-Micro"] = "1000" }));

        var refusal = await refused.CallAsync("a.b");
        var failure = await failed.CallAsync("a.b");

        refusal.RefusedByTreg.Should().BeTrue();
        refusal.ErrorCode.Should().Be("insufficient_balance");
        refusal.CostMicro.Should().BeNull();
        failure.RefusedByTreg.Should().BeFalse();
        failure.CostMicro.Should().Be(1000);
        refusal.Invoking(static x => x.EnsureSuccess()).Should().Throw<ApiException>()
            .Where(static x => x.StatusCode == HttpStatusCode.PaymentRequired && x.ResponseBody!.Contains("no balance"));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("../admin/users")]
    [DataRow("a//b")]
    public async Task Call_RefusesAnIdThatLeavesTheCallRoute(string id)
    {
        var handler = new Handler("");
        using var client = FakeClient(handler);

        await client.Invoking(x => x.CallAsync(id)).Should().ThrowAsync<ArgumentException>();

        handler.Uri.Should().BeNull();
    }

    [TestMethod]
    public async Task Call_StopsReadingAnOversizedAnswer()
    {
        using var client = FakeClient(new Handler(new string('x', 100)));

        await client.Invoking(static x => x.CallAsync("a.b", new TregCall { MaximumResponseBytes = 99 }))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    private static TregClient FakeClient(Handler handler) => new("test-token", new HttpClient(handler));

    private sealed class Handler(string answer, HttpStatusCode status = HttpStatusCode.OK, Dictionary<string, string>? headers = null)
        : HttpMessageHandler
    {
        public string? Method { get; private set; }
        public string? Uri { get; private set; }
        public string? Body { get; private set; }
        public string? ContentType { get; private set; }
        public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method.Method;
            Uri = request.RequestUri!.AbsoluteUri;
            foreach (var (name, values) in request.Headers)
            {
                Headers[name] = string.Join(",", values);
            }
            if (request.Content is { } content)
            {
                Body = await content.ReadAsStringAsync(cancellationToken);
                ContentType = content.Headers.ContentType?.ToString();
            }
            var response = new HttpResponseMessage(status)
            {
                RequestMessage = request,
                Content = new StringContent(answer, Encoding.UTF8, "application/json"),
            };
            foreach (var (name, value) in headers ?? [])
            {
                response.Headers.Add(name, value);
            }
            return response;
        }
    }
}
