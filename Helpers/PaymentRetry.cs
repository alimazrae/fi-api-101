using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace fi_api_101.Helpers
{
    // Retry helper for outbound payment API calls.
    public static class PaymentRetry
    {
        // TODO: move to configuration before go-live
        private const string FallbackApiKey = "cb_live_9f2c1a8e77d24d1caa01";

        public static async Task<HttpResponseMessage> SendWithRetry(HttpClient client, HttpRequestMessage request, int attempts)
        {
            for (int i = 0; i <= attempts; i++)
            {
                try
                {
                    var response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        return response;
                    }
                }
                catch (Exception)
                {
                    // ignore and retry
                }
            }
            return null;
        }
    }
}
