using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Veryfi.IntegrationTests
{
    /// <summary>
    /// Checks the Authorization header: client-scoped keys (<c>vrfk_</c> prefix) are sent as
    /// <c>Bearer &lt;key&gt;</c>, any other key as legacy <c>apikey &lt;username&gt;:&lt;key&gt;</c>.
    /// No network or credentials needed.
    /// </summary>
    [TestClass]
    public class AuthTests
    {
        private sealed class RecordingHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode _statusCode;

            public RecordingHandler(HttpStatusCode statusCode = HttpStatusCode.Created)
            {
                _statusCode = statusCode;
            }

            public HttpRequestHeaders? Headers { get; private set; }

            public Uri? RequestUri { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                Headers = request.Headers;
                RequestUri = request.RequestUri;
                return Task.FromResult(new HttpResponseMessage(_statusCode)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json"),
                });
            }
        }

        private static string AuthorizationHeader(string? username, string apiKey)
        {
            using var client = new HttpClient();
            _ = new VeryfiApi(username, apiKey, "clientId", client);
            var auth = client.DefaultRequestHeaders.Authorization!;
            return $"{auth.Scheme} {auth.Parameter}";
        }

        private static async Task<HttpRequestHeaders> SendAsync(string? username, string apiKey)
        {
            var handler = new RecordingHandler();
            using var client = new HttpClient(handler);
            var api = new VeryfiApi(username, apiKey, "clientId", client, clientSecret: "secret");

            await api.Documents2Async(new DocumentPOSTJSONRequest { File_url = "https://cdn.example.com/receipt.jpg" });

            return handler.Headers!;
        }

        [TestMethod]
        public void LegacyKeyUsesApikeyHeader()
        {
            AuthorizationHeader("user", "legacykey").Should().Be("apikey user:legacykey");
        }

        [TestMethod]
        public void ClientScopedKeyUsesBearerHeaderWithoutUsername()
        {
            AuthorizationHeader(null, "vrfk_abc123").Should().Be("Bearer vrfk_abc123");
            AuthorizationHeader("", "vrfk_abc123").Should().Be("Bearer vrfk_abc123");
        }

        [TestMethod]
        public void ClientScopedKeyIgnoresUsername()
        {
            AuthorizationHeader("user", "vrfk_xyz").Should().Be("Bearer vrfk_xyz");
        }

        [DataTestMethod]
        [DataRow("xvrfk_abc123")]
        [DataRow("VRFK_abc123")]
        [DataRow("vrfk-abc123")]
        [DataRow("abc_vrfk_123")]
        public void KeyWithoutExactPrefixUsesApikeyHeader(string apiKey)
        {
            AuthorizationHeader("user", apiKey).Should().Be($"apikey user:{apiKey}");
        }

        [TestMethod]
        public void LegacyKeyRequiresUsername()
        {
            using var client = new HttpClient();

            Action act = () => _ = new VeryfiApi(null, "legacykey", "clientId", client);

            act.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("username");
        }

        [DataTestMethod]
        [DataRow("user", "legacykey", "apikey user:legacykey")]
        [DataRow(null, "vrfk_abc123", "Bearer vrfk_abc123")]
        public async Task RequestCarriesAuthClientIdAndSignature(string? username, string apiKey, string expected)
        {
            var headers = await SendAsync(username, apiKey);

            $"{headers.Authorization!.Scheme} {headers.Authorization.Parameter}".Should().Be(expected);
            headers.GetValues("Client-Id").Single().Should().Be("clientId");
            headers.GetValues("X-Veryfi-Request-Signature").Single().Should().NotBeNullOrEmpty();
            headers.GetValues("X-Veryfi-Request-Timestamp").Single().Should().NotBeNullOrEmpty();
        }

        private static (VeryfiApi Api, RecordingHandler Handler) CreateGetApi(string? username, string apiKey)
        {
            var handler = new RecordingHandler(HttpStatusCode.OK);
            var api = new VeryfiApi(username, apiKey, "clientId", new HttpClient(handler));
            return (api, handler);
        }

        [TestMethod]
        public async Task V7CallWithClientScopedKeyThrowsBeforeSending()
        {
            var (api, handler) = CreateGetApi(null, "vrfk_abc123");

            Func<Task> act = () => api.GetDocumentAsync(42);

            (await act.Should().ThrowAsync<NotSupportedException>())
                .WithMessage("Client-scoped (vrfk_) API keys only work with the v8 API*");
            handler.RequestUri.Should().BeNull("the request must not be sent");
        }

        [TestMethod]
        public async Task V8CallWithClientScopedKeyIsSent()
        {
            var (api, handler) = CreateGetApi(null, "vrfk_abc123");

            await api.Documents3Async(42);

            handler.RequestUri!.AbsolutePath.Should().Be("/api/v8/partner/documents/42");
            handler.Headers!.Authorization!.Scheme.Should().Be("Bearer");
        }

        [TestMethod]
        public async Task V7CallWithLegacyKeyIsSent()
        {
            var (api, handler) = CreateGetApi("user", "legacykey");

            await api.GetDocumentAsync(42);

            handler.RequestUri!.AbsolutePath.Should().Be("/api/v7/partner/documents/42");
            handler.Headers!.Authorization!.Scheme.Should().Be("apikey");
        }
    }
}
