using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SabeinGLMS.API.Data;
using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;
using Xunit;

namespace SabeinGLMS.Tests.Integration
{
    public class ContractsApiIntegrationTests : IClassFixture<GlmsApiWebFactory>
    {
        private readonly HttpClient _client;
        private readonly GlmsApiWebFactory _factory;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public ContractsApiIntegrationTests(GlmsApiWebFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private async Task<string> GetTokenAsync()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login",
                new { username = "admin", password = "GLMS@2026" });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("token").GetString()!;
        }

        private void AttachToken(string token) =>
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        [Fact]
        public async Task Login_ValidCredentials_Returns200WithToken()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login",
                new { username = "admin", password = "GLMS@2026" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
            Assert.Contains("token", content);
        }

        [Fact]
        public async Task Login_InvalidCredentials_Returns401()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login",
                new { username = "wrong", password = "bad" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetContracts_WithToken_Returns200OK()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var response = await _client.GetAsync("/api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task GetContracts_WithoutToken_Returns401()
        {
            _client.DefaultRequestHeaders.Authorization = null;
            var response = await _client.GetAsync("/api/contracts");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetClients_WithToken_Returns200AndNotNull()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var response = await _client.GetAsync("/api/clients");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task CreateClient_ValidData_Returns201Created()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var client = new { Name = "Test Corp", ContactDetails = "test@testcorp.com", Region = "Africa" };
            var response = await _client.PostAsJsonAsync("/api/clients", client);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Test Corp", content);
        }

        [Fact]
        public async Task CreateContract_ValidData_Returns201Created()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var client = new Client { Name = "Integration Client", ContactDetails = "it@test.com", Region = "ZA" };
            db.Clients.Add(client);
            await db.SaveChangesAsync();

            var contract = new
            {
                clientId = client.ClientId,
                startDate = DateTime.Today,
                endDate = DateTime.Today.AddYears(1),
                status = "Active",
                serviceLevel = "Premium"
            };

            var response = await _client.PostAsJsonAsync("/api/contracts", contract);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Premium", content);
        }

        [Fact]
        public async Task GetContractById_NotFound_Returns404()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var response = await _client.GetAsync("/api/contracts/999999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PatchContractStatus_ValidStatus_Returns200()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var client = new Client { Name = "Status Test Client", ContactDetails = "s@t.com", Region = "ZA" };
            db.Clients.Add(client);
            var contract = new Contract
            {
                Client = client,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = ContractStatus.Draft,
                ServiceLevel = "Basic"
            };
            db.Contracts.Add(contract);
            await db.SaveChangesAsync();

            var payload = new StringContent(
                JsonSerializer.Serialize(new { status = "Active" }),
                Encoding.UTF8, "application/json");

            var response = await _client.PatchAsync($"/api/contracts/{contract.ContractId}/status", payload);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Active", content);
        }

        [Fact]
        public async Task GetContracts_ReturnsJsonArray()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var response = await _client.GetAsync("/api/contracts");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var contracts = JsonSerializer.Deserialize<List<object>>(content, JsonOpts);
            Assert.NotNull(contracts);
        }

        [Fact]
        public async Task DeleteContract_NotFound_Returns404()
        {
            var token = await GetTokenAsync();
            AttachToken(token);

            var response = await _client.DeleteAsync("/api/contracts/888888");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
