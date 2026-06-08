using SabeinGLMS.Web.Enums;
using SabeinGLMS.Web.Models;

namespace SabeinGLMS.Web.Services
{
    public interface IGlmsApiService
    {
        Task<string?> LoginAsync(string username, string password);

        Task<List<ClientDto>> GetClientsAsync();
        Task<ClientDto?> GetClientAsync(int id);
        Task<ClientDto?> CreateClientAsync(ClientDto client);
        Task<ClientDto?> UpdateClientAsync(int id, ClientDto client);
        Task<bool> DeleteClientAsync(int id);

        Task<List<ContractDto>> GetContractsAsync(DateTime? startDate = null, DateTime? endDate = null, ContractStatus? status = null);
        Task<ContractDto?> GetContractAsync(int id);
        Task<ContractDto?> CreateContractAsync(ContractDto contract);
        Task<ContractDto?> UpdateContractAsync(int id, ContractDto contract);
        Task<ContractDto?> UpdateContractStatusAsync(int id, string status);
        Task<bool> DeleteContractAsync(int id);
        Task<string?> UploadContractAgreementAsync(int contractId, IFormFile file);
        Task<byte[]?> DownloadContractAgreementAsync(int contractId);

        Task<List<ServiceRequestDto>> GetServiceRequestsAsync();
        Task<ServiceRequestDto?> GetServiceRequestAsync(int id);
        Task<ServiceRequestDto?> CreateServiceRequestAsync(CreateServiceRequestPayload payload);
        Task<bool> DeleteServiceRequestAsync(int id);
        Task<decimal?> GetExchangeRateAsync();
    }

    public class CreateServiceRequestPayload
    {
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostUsd { get; set; }
        public ServiceRequestStatus Status { get; set; }
    }
}
