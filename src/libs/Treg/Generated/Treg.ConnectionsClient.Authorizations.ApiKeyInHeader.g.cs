
#nullable enable

namespace Treg
{
    public sealed partial class ConnectionsClient
    {

        /// <inheritdoc/>
        public void AuthorizeUsingApiKeyInHeader(
            string apiKey)
        {
            apiKey = apiKey ?? throw new global::System.ArgumentNullException(nameof(apiKey));

            for (var i = Authorizations.Count - 1; i >= 0; i--)
            {
                var __authorization = Authorizations[i];
                if (__authorization.Type == "ApiKey" &&
                    __authorization.Location == "Header" &&
                    __authorization.Name == "X-Treg-Token")
                {
                    Authorizations.RemoveAt(i);
                }
            }

            Authorizations.Add(new global::Treg.EndPointAuthorization
            {
                Type = "ApiKey",
                SchemeId = "ApikeyXTregToken",
                Location = "Header",
                Name = "X-Treg-Token",
                Value = apiKey,
            });
        }
    }
}