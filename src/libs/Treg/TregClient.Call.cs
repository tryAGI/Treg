using System.Globalization;
using System.Net.Http.Headers;
using System.Text;

namespace Treg;

public sealed partial class TregClient
{
    /// <summary>The suffix that asks for a tool's free route. Such a call is never charged.</summary>
    public const string FreeSuffix = ":free";

    /// <summary>
    /// Calls one tool of the catalog, or one of the team's own tools, by its id.
    /// </summary>
    /// <remarks>
    /// An answer with an error status is returned, not thrown: it can still have been charged, and only
    /// <see cref="TregCallResult.RefusedByTreg"/> tells a refusal of Treg from an error of the provider.
    /// Use <see cref="TregCallResult.EnsureSuccess"/> to throw.
    /// </remarks>
    /// <param name="toolId">A catalog id such as <c>treg.web.search</c> (add <see cref="FreeSuffix"/> for the free route),
    /// or <c>tool-name/path</c> for a tool of the team.</param>
    /// <param name="call">The input and the limits of the call.</param>
    /// <param name="cancellationToken">Cancels waiting. The call may already have been charged: repeat it with the same
    /// <see cref="TregCall.IdempotencyKey"/>.</param>
    public async Task<TregCallResult> CallAsync(string toolId, TregCall? call = null, CancellationToken cancellationToken = default)
    {
        call ??= new TregCall();
        using var request = CreateCallRequest(toolId, call);
        using var response = await HttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        var content = await ReadAtMostAsync(response.Content, call.MaximumResponseBytes, cancellationToken).ConfigureAwait(false);
        return new TregCallResult(response, content);
    }

    private HttpRequestMessage CreateCallRequest(string toolId, TregCall call)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        ArgumentNullException.ThrowIfNull(call);
        var segments = toolId.Split('/');
        if (segments.Any(static segment => segment is "" or "." or ".."))
        {
            throw new ArgumentException("A tool id has no empty or relative parts.", nameof(toolId));
        }
        if (call.MaximumCostUsd is < 0)
        {
            throw new ArgumentException("The maximum cost cannot be negative.", nameof(call));
        }

        var url = new StringBuilder("call/")
            .AppendJoin('/', segments.Select(static segment =>
                Uri.EscapeDataString(segment).Replace("%3A", ":", StringComparison.Ordinal)));
        var separator = '?';
        foreach (var (name, value) in call.Query ?? [])
        {
            url.Append(separator).Append(Uri.EscapeDataString(name)).Append('=').Append(Uri.EscapeDataString(value));
            separator = '&';
        }

        var request = new HttpRequestMessage(
            call.Method ?? (call.JsonBody is null ? HttpMethod.Get : HttpMethod.Post),
            new Uri(HttpClient.BaseAddress ?? new Uri(DefaultBaseUrl), url.ToString()));
        if (call.JsonBody is not null)
        {
            request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(call.JsonBody));
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }
        foreach (var (name, value) in call.Headers ?? [])
        {
            request.Headers.Add(name, value);
        }
        if (call.MaximumCostUsd is { } limit)
        {
            request.Headers.Add("X-Treg-Route-Max-Cost", limit.ToString(CultureInfo.InvariantCulture));
        }
        if (call.IdempotencyKey is { } key)
        {
            request.Headers.Add("Idempotency-Key", key);
        }
        if (call.Organization is { } organization)
        {
            request.Headers.Add("X-Treg-Org", organization);
        }
        foreach (var authorization in Authorizations.Where(static a => a is { Type: "ApiKey", Location: "Header" }))
        {
            request.Headers.Add(authorization.Name, authorization.Value);
        }
        return request;
    }

    private static async Task<byte[]> ReadAtMostAsync(HttpContent content, int maximum, CancellationToken cancellationToken)
    {
        var stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            using var answer = new MemoryStream();
            var buffer = new byte[16 * 1024];
            int read;
            while ((read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
            {
                if (answer.Length + read > maximum)
                {
                    throw new InvalidOperationException(
                        $"The answer is longer than {maximum} bytes. The call may have been charged; read it with Calls.GetCallResultAsync.");
                }
                await answer.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
            }
            return answer.ToArray();
        }
    }
}
