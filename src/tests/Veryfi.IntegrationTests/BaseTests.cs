using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Veryfi.IntegrationTests
{
    internal static class BaseTests
    {
        /// <summary>
        /// Like <see cref="ApiTestAsync"/> for tests of the v7 methods. Client-scoped (vrfk_) keys
        /// only work with the v8 API, so these tests are skipped when VERYFI_API_KEY is one.
        /// </summary>
        public static Task ApiTestV7Async(Func<VeryfiApi, CancellationToken, Task> action)
        {
            var apiKey = Environment.GetEnvironmentVariable("VERYFI_API_KEY");
            if (apiKey != null && apiKey.StartsWith("vrfk_", StringComparison.Ordinal))
            {
                throw new AssertInconclusiveException(
                    "Skipped: v7 methods don't accept client-scoped (vrfk_) API keys.");
            }

            return ApiTestAsync(action);
        }

        public static async Task ApiTestAsync(Func<VeryfiApi, CancellationToken, Task> action)
        {
            using var source = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            var cancellationToken = source.Token;

            var apiKey =
                Environment.GetEnvironmentVariable("VERYFI_API_KEY") ??
                throw new AssertInconclusiveException("VERYFI_API_KEY environment variable is not found.");
            // Client-scoped keys (vrfk_...) need no username.
            var username =
                Environment.GetEnvironmentVariable("VERYFI_USERNAME") ??
                (apiKey.StartsWith("vrfk_", StringComparison.Ordinal)
                    ? (string?)null
                    : throw new AssertInconclusiveException("VERYFI_USERNAME environment variable is not found."));
            var clientId =
                Environment.GetEnvironmentVariable("VERYFI_CLIENT_ID") ??
                throw new AssertInconclusiveException("VERYFI_CLIENT_ID environment variable is not found.");
            var clientSecret = 
                Environment.GetEnvironmentVariable("VERYFI_CLIENT_SECRET");

            using var client = new HttpClient();
            var api = new VeryfiApi(username, apiKey, clientId, client, clientSecret);

            try
            {
                await action(api, cancellationToken).ConfigureAwait(false);
            }
            catch (ApiException<OperationStatus> exception)
            {
                Console.WriteLine($"Error: {exception.Result.Message ?? exception.Result.Error}");
                throw;
            }
        }
    }
}
