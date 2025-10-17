
using System.Net.Http.Json;
using Polly;
using Polly.Retry;
using Gac.Wms.Domain.DTOs;
using Microsoft.Extensions.Configuration;

namespace Gac.Wms.Infrastructure.Services
{
    public class WmsClient : IWmsClient
    {
        private readonly HttpClient _http;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;
        private readonly string _baseUrl;

        public WmsClient(HttpClient http, IConfiguration config)
        {
            _http = http;
            _baseUrl = config.GetValue<string>("Wms:BaseUrl")?.TrimEnd('/') ?? string.Empty;

            _retryPolicy = Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()
                .OrResult(r => !r.IsSuccessStatusCode)
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        }

        public Task<HttpResponseMessage> PushOrderAsync(OrderCreateDto orderDto, CancellationToken ct = default)
        {
            var url = string.IsNullOrWhiteSpace(_baseUrl) ? "/api/orders" : $"{_baseUrl}/orders";
            return _retryPolicy.ExecuteAsync(() => _http.PostAsJsonAsync(url, orderDto, ct));
        }
    }
}
