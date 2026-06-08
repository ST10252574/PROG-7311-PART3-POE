using System.Text.Json;

namespace SabeinGLMS.API.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public CurrencyService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            var baseUrl = _configuration["CurrencyApi:BaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("Currency API base URL is not configured.");

            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}USD");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var result = doc.RootElement.GetProperty("result").GetString();
                if (result != "success")
                {
                    var errorType = doc.RootElement.TryGetProperty("error-type", out var errorProp)
                        ? errorProp.GetString()
                        : "unknown";
                    throw new InvalidOperationException($"Currency API returned error: {errorType}");
                }

                var rates = doc.RootElement.GetProperty("conversion_rates");
                return rates.GetProperty("ZAR").GetDecimal();
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Failed to reach currency API: {ex.Message}", ex);
            }
        }

        public decimal ConvertUsdToZar(decimal usdAmount, decimal rate)
        {
            if (rate <= 0) throw new ArgumentException("Exchange rate must be greater than zero.");
            if (usdAmount < 0) throw new ArgumentException("Amount cannot be negative.");
            return Math.Round(usdAmount * rate, 2);
        }
    }
}
