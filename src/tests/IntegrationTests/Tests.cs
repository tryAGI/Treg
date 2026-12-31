namespace Treg.IntegrationTests;

[TestClass]
public partial class Tests
{
    private static TregClient GetAuthenticatedClient()
    {
        var apiKey =
            Environment.GetEnvironmentVariable("TREG_API_KEY") is { Length: > 0 } apiKeyValue
                ? apiKeyValue
                : throw new AssertInconclusiveException("TREG_API_KEY environment variable is not found.");

        var client = new TregClient(apiKey);
        
        return client;
    }
}
