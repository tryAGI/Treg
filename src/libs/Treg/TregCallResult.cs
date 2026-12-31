using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Treg;

/// <summary>The provider's answer as it came, with what Treg says about the call in its headers.</summary>
public sealed class TregCallResult
{
    internal TregCallResult(HttpResponseMessage response, byte[] content)
    {
        string? Header(string name) =>
            response.Headers.TryGetValues(name, out var values) ? string.Join(", ", values) : null;

        StatusCode = response.StatusCode;
        Content = content;
        ContentType = response.Content.Headers.ContentType?.ToString();
        CallId = Header("X-Treg-Call-Id");
        CostMicro = long.TryParse(Header("X-Treg-Cost-Micro"), NumberStyles.None, CultureInfo.InvariantCulture, out var cost)
            ? cost
            : null;
        ServedBy = Header("X-Treg-Served-By");
        ServedVia = Header("X-Treg-Served-Via");
        ResultState = Header("X-Treg-Result-State");
        RoutedTool = Header("X-Treg-Routed-Tool");
        ErrorCode = Header("X-Treg-Error-Code");
        RefusedByTreg = Header("X-Treg-Error") == "1";
        IsReplay = string.Equals(Header("X-Treg-Idempotent-Replay"), "true", StringComparison.OrdinalIgnoreCase);
        RetryAfter = response.Headers.RetryAfter?.Delta;
    }

    /// <summary>The status of the answer.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>Whether the status is 2xx.</summary>
    public bool IsSuccess => (int)StatusCode is >= 200 and < 300;

    /// <summary>The body as received.</summary>
    public ReadOnlyMemory<byte> Content { get; }

    /// <summary>The media type of the body.</summary>
    public string? ContentType { get; }

    /// <summary>The id to quote, and to read a lost answer with.</summary>
    public string? CallId { get; }

    /// <summary>The charge in millionths of a US dollar. For a generation task it is the amount reserved until the task ends.</summary>
    public long? CostMicro { get; }

    /// <summary>The charge in US dollars.</summary>
    public decimal? CostUsd => CostMicro / 1_000_000m;

    /// <summary>The provider a routed tool chose.</summary>
    public string? ServedBy { get; }

    /// <summary>Whose key served the call, for example <c>own-key-fallback</c>.</summary>
    public string? ServedVia { get; }

    /// <summary><c>empty</c> when the request was valid and nothing matched, whatever the status.</summary>
    public string? ResultState { get; }

    /// <summary>A tool that falls back between providers by itself, suggested after a miss or a failure.</summary>
    public string? RoutedTool { get; }

    /// <summary>The code of a refusal by Treg.</summary>
    public string? ErrorCode { get; }

    /// <summary>True when Treg refused the call. Otherwise an error status is the provider's own answer.</summary>
    public bool RefusedByTreg { get; }

    /// <summary>True when the answer is a stored one, returned for a repeated idempotency key.</summary>
    public bool IsReplay { get; }

    /// <summary>How long to wait before a retry, when the answer says so.</summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>The body as text.</summary>
    public string ReadText() => Encoding.UTF8.GetString(Content.Span);

    /// <summary>The body as JSON.</summary>
    /// <exception cref="JsonException">The body is not JSON.</exception>
    public JsonElement ReadJson()
    {
        using var document = JsonDocument.Parse(Content);
        return document.RootElement.Clone();
    }

    /// <summary>Throws when the status is not 2xx.</summary>
    /// <exception cref="ApiException">The status is not 2xx.</exception>
    public TregCallResult EnsureSuccess() => IsSuccess
        ? this
        : throw new ApiException(
            $"{(RefusedByTreg ? "Treg refused the call" : "The provider answered with an error")} ({(int)StatusCode}{(ErrorCode is null ? "" : $", {ErrorCode}")}).",
            StatusCode)
        {
            ResponseBody = ReadText(),
        };
}
