using StockHistory.Enum;
using StockHistory.Helper.Interface;
using System.Text.Json;

namespace StockHistory.Helper
{
    public class HttpHelper : IHttpHelper
    {
        public HttpHelper()
        {

        }

        public async Task<T> GetResponse<T>(string url, Provider provider)
        {
            using (var client = new HttpClient())
            {

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(provider == Provider.FPM ? $"https://financialmodelingprep.com/api/v3{url}?apikey=9CeNoGtR4A7b2ISgG25TPVMYDiFFgppb" :
                                                                    $"https://api.polygon.io/v1{url}&apiKey=I9cN96tJVFhxdNbhnWaJbGkBluBV1MhF")
                };

                try
                {
                    var response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var body = await response.Content.ReadAsStringAsync();
                       
                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };
                        
                        var getResponseObject = JsonSerializer.Deserialize<T>(body,options);
                        return getResponseObject;

                    }
                }
                catch (Exception ex)
                {
                    return default(T);
                }
            }
            return default(T);

        }
    }
}
