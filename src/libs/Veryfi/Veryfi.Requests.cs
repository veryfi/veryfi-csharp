using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

#pragma warning disable CA1801 // Review unused parameters
// ReSharper disable UnusedParameter.Local

namespace Veryfi
{
    public partial class VeryfiApi
    {
        private static Task PrepareRequestAsync(
            HttpClient client,
            HttpRequestMessage request,
            StringBuilder urlBuilder)
        {
            return Task.FromResult(false);
        }

        private static Task ProcessResponseAsync(
            HttpClient client,
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(false);
        }

        private async Task PrepareRequestAsync(
            HttpClient client,
            HttpRequestMessage request,
            string url)
        {
            EnsureKeySupportsApiVersion(client, request, url);

            await SignRequestAsync(request, url).ConfigureAwait(false);
        }

        /// <summary>
        /// Client-scoped (<c>vrfk_</c>) keys are accepted by the v8 API only. Fail before sending
        /// a v7 request with such a key, instead of letting the server reject it.
        /// </summary>
        /// <exception cref="NotSupportedException">A v7 method was called with a client-scoped key.</exception>
        private static void EnsureKeySupportsApiVersion(
            HttpClient client,
            HttpRequestMessage request,
            string url)
        {
            var authorization = request.Headers.Authorization ?? client.DefaultRequestHeaders.Authorization;
            if (authorization == null ||
                !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                authorization.Parameter == null ||
                !authorization.Parameter.StartsWith(ClientScopedKeyPrefix, StringComparison.Ordinal))
            {
                return;
            }

            var path = Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.AbsolutePath : url;
            if (path.IndexOf("/api/v7/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                throw new NotSupportedException(
                    "Client-scoped (vrfk_) API keys only work with the v8 API. " +
                    "Use the v8 methods (DocumentsAsync, Documents2Async, Documents3Async, Documents4Async, " +
                    "Documents5Async and the line-item methods without the V7 suffix), " +
                    "or a standard API key with your username for the v7 methods.");
            }
        }
    }
}