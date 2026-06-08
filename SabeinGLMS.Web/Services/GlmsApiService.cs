using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SabeinGLMS.Web.Enums;
using SabeinGLMS.Web.Models;

namespace SabeinGLMS.Web.Services
{
    public class GlmsApiService : IGlmsApiService
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _accessor;
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public GlmsApiService(HttpClient http, IHttpContextAccessor accessor)
        {
            _http = http;
            _accessor = accessor;
        }

        private void AttachToken()
        {
            var token = _accessor.HttpContext?.Session.GetString("JwtToken");
            _http.DefaultRequestHeaders.Authorization = token != null
                ? new AuthenticationHeaderValue("Bearer", token)
                : null;
        }

        private static StringContent ToJson(object obj) =>
            new(JsonSerializer.Serialize(obj, JsonOpts), Encoding.UTF8, "application/json");

        public async Task<string?> LoginAsync(string username, string password)
        {
            var response = await _http.PostAsync("api/auth/login",
                ToJson(new { username, password }));

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("token", out var t) ? t.GetString() : null;
        }

        public async Task<List<ClientDto>> GetClientsAsync()
        {
            AttachToken();
            var response = await _http.GetAsync("api/clients");
            response.EnsureSuccessStatusCode();
            return JsonSerializer.Deserialize<List<ClientDto>>(await response.Content.ReadAsStringAsync(), JsonOpts)
                   ?? new List<ClientDto>();
        }

        public async Task<ClientDto?> GetClientAsync(int id)
        {
            AttachToken();
            var response = await _http.GetAsync($"api/clients/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ClientDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ClientDto?> CreateClientAsync(ClientDto client)
        {
            AttachToken();
            var response = await _http.PostAsync("api/clients", ToJson(client));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ClientDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ClientDto?> UpdateClientAsync(int id, ClientDto client)
        {
            AttachToken();
            var response = await _http.PutAsync($"api/clients/{id}", ToJson(client));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ClientDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            AttachToken();
            var response = await _http.DeleteAsync($"api/clients/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ContractDto>> GetContractsAsync(DateTime? startDate = null, DateTime? endDate = null, ContractStatus? status = null)
        {
            AttachToken();
            var query = new List<string>();
            if (startDate.HasValue) query.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue) query.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            if (status.HasValue) query.Add($"status={status.Value}");
            var url = "api/contracts" + (query.Any() ? "?" + string.Join("&", query) : "");
            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return JsonSerializer.Deserialize<List<ContractDto>>(await response.Content.ReadAsStringAsync(), JsonOpts)
                   ?? new List<ContractDto>();
        }

        public async Task<ContractDto?> GetContractAsync(int id)
        {
            AttachToken();
            var response = await _http.GetAsync($"api/contracts/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ContractDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ContractDto?> CreateContractAsync(ContractDto contract)
        {
            AttachToken();
            var response = await _http.PostAsync("api/contracts", ToJson(contract));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ContractDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ContractDto?> UpdateContractAsync(int id, ContractDto contract)
        {
            AttachToken();
            var response = await _http.PutAsync($"api/contracts/{id}", ToJson(contract));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ContractDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ContractDto?> UpdateContractStatusAsync(int id, string status)
        {
            AttachToken();
            var response = await _http.PatchAsync($"api/contracts/{id}/status", ToJson(new { status }));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ContractDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<bool> DeleteContractAsync(int id)
        {
            AttachToken();
            var response = await _http.DeleteAsync($"api/contracts/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<string?> UploadContractAgreementAsync(int contractId, IFormFile file)
        {
            AttachToken();
            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            using var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            content.Add(streamContent, "file", file.FileName);
            var response = await _http.PostAsync($"api/contracts/{contractId}/upload", content);
            if (!response.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.TryGetProperty("filePath", out var p) ? p.GetString() : null;
        }

        public async Task<byte[]?> DownloadContractAgreementAsync(int contractId)
        {
            AttachToken();
            var response = await _http.GetAsync($"api/contracts/{contractId}/download");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<List<ServiceRequestDto>> GetServiceRequestsAsync()
        {
            AttachToken();
            var response = await _http.GetAsync("api/servicerequests");
            response.EnsureSuccessStatusCode();
            return JsonSerializer.Deserialize<List<ServiceRequestDto>>(await response.Content.ReadAsStringAsync(), JsonOpts)
                   ?? new List<ServiceRequestDto>();
        }

        public async Task<ServiceRequestDto?> GetServiceRequestAsync(int id)
        {
            AttachToken();
            var response = await _http.GetAsync($"api/servicerequests/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ServiceRequestDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<ServiceRequestDto?> CreateServiceRequestAsync(CreateServiceRequestPayload payload)
        {
            AttachToken();
            var response = await _http.PostAsync("api/servicerequests", ToJson(payload));
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<ServiceRequestDto>(await response.Content.ReadAsStringAsync(), JsonOpts);
        }

        public async Task<bool> DeleteServiceRequestAsync(int id)
        {
            AttachToken();
            var response = await _http.DeleteAsync($"api/servicerequests/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<decimal?> GetExchangeRateAsync()
        {
            AttachToken();
            var response = await _http.GetAsync("api/servicerequests/exchange-rate");
            if (!response.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.TryGetProperty("rate", out var r) ? r.GetDecimal() : null;
        }
    }
}
