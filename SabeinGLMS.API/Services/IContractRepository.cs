using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;

namespace SabeinGLMS.API.Services
{
    public interface IContractRepository
    {
        Task<List<Contract>> GetAllAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status);
        Task<Contract?> GetByIdAsync(int id);
        Task<Contract> CreateAsync(Contract contract);
        Task<Contract?> UpdateAsync(int id, Contract contract);
        Task<Contract?> UpdateStatusAsync(int id, ContractStatus status);
        Task<bool> DeleteAsync(int id);
    }
}
