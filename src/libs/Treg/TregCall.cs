namespace Treg;

/// <summary>The input and the limits of one <see cref="TregClient.CallAsync"/>.</summary>
public sealed class TregCall
{
    /// <summary>The HTTP method. By default GET, or POST when <see cref="JsonBody"/> is set.</summary>
    public HttpMethod? Method { get; init; }

    /// <summary>Query parameters. A name may repeat.</summary>
    public IReadOnlyCollection<KeyValuePair<string, string>>? Query { get; init; }

    /// <summary>The request body, already serialized as JSON.</summary>
    public string? JsonBody { get; init; }

    /// <summary>Other headers, such as <c>X-Treg-Route-Prefer</c>.</summary>
    public IReadOnlyCollection<KeyValuePair<string, string>>? Headers { get; init; }

    /// <summary>Treg refuses the call, at no charge, when it could cost more than this. It limits one call, not a loop.</summary>
    public decimal? MaximumCostUsd { get; init; }

    /// <summary>Repeating a call with the same key within 24 hours returns the stored answer and is not charged again.</summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>The team, for a personal sign-in token. A team key or an agent key already names its team.</summary>
    public string? Organization { get; init; }

    /// <summary>A longer answer is refused. The default is 16 MiB.</summary>
    public int MaximumResponseBytes { get; init; } = 16 * 1024 * 1024;
}
