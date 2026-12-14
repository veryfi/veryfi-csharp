using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Veryfi
{
    /// <summary>
    ///
    /// </summary>
    public partial class VeryfiApi
    {
        /// <summary>
        /// Prefix of client-scoped API keys. These authenticate as
        /// <c>Authorization: Bearer &lt;key&gt;</c> and need no username.
        /// </summary>
        private const string ClientScopedKeyPrefix = "vrfk_";

        /// <summary>
        ///
        /// </summary>
        /// <param name="username">
        /// Your username. Required for standard (legacy) API keys; optional and ignored for
        /// client-scoped keys (those starting with <c>vrfk_</c>).
        /// </param>
        /// <param name="apiKey">
        /// Your API key. A client-scoped key (starting with <c>vrfk_</c>) is sent as
        /// <c>Authorization: Bearer &lt;key&gt;</c>; any other key is sent as
        /// <c>Authorization: apikey &lt;username&gt;:&lt;key&gt;</c>.
        /// </param>
        /// <param name="clientId"></param>
        /// <param name="httpClient"></param>
        /// <param name="clientSecret">Used to sign request.</param>
        /// <param name="timeout">Default: 120 seconds.</param>
        public VeryfiApi(
            string? username,
            string apiKey,
            string clientId,
            HttpClient httpClient,
            string? clientSecret = null,
            TimeSpan? timeout = null) :
            this(httpClient)
        {
            apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            clientId = clientId ?? throw new ArgumentNullException(nameof(clientId));
            httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            ClientSecret = clientSecret ?? string.Empty;

            var authorization = AuthorizationHeader(username, apiKey);

#if NET45_OR_GREATER
#pragma warning disable CA5386 // Avoid hardcoding SecurityProtocolType value
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
#pragma warning restore CA5386 // Avoid hardcoding SecurityProtocolType value
#endif

            httpClient.Timeout = timeout ?? TimeSpan.FromSeconds(120);

            httpClient.DefaultRequestHeaders.Add("Client-Id", clientId);
            httpClient.DefaultRequestHeaders.Authorization = authorization;
            httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue(
                    "Veryfi-CSharp",
                    $"{typeof(VeryfiApi).Assembly.GetName().Version}"));
        }

        /// <summary>
        /// Builds the Authorization header for <paramref name="apiKey"/>: <c>Bearer &lt;key&gt;</c>
        /// for client-scoped keys (exact, case-sensitive <c>vrfk_</c> prefix), otherwise the legacy
        /// <c>apikey &lt;username&gt;:&lt;key&gt;</c>, which requires a username.
        /// </summary>
        private static AuthenticationHeaderValue AuthorizationHeader(string? username, string apiKey)
        {
            apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));

            if (apiKey.StartsWith(ClientScopedKeyPrefix, StringComparison.Ordinal))
            {
                return new AuthenticationHeaderValue("Bearer", apiKey);
            }

            username = username ?? throw new ArgumentNullException(
                nameof(username),
                $"A username is required for standard API keys. Client-scoped keys start with \"{ClientScopedKeyPrefix}\" and need no username.");

            return new AuthenticationHeaderValue("apikey", $"{username}:{apiKey}");
        }
    }
}
