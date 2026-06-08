using Microsoft.EntityFrameworkCore;
using SabeinGLMS.API.Data;
using SabeinGLMS.API.Enums;
using SabeinGLMS.API.Models;

namespace SabeinGLMS.API.Services
{
    public class ContractRepository : IContractRepository
    {
        private readonly ApplicationDbContext _context;

        public ContractRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Contract>> GetAllAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            return await query.OrderBy(c => c.ContractId).ToListAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.ContractId == id);
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<Contract?> UpdateAsync(int id, Contract updated)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return null;

            contract.ClientId = updated.ClientId;
            contract.StartDate = updated.StartDate;
            contract.EndDate = updated.EndDate;
            contract.Status = updated.Status;
            contract.ServiceLevel = updated.ServiceLevel;

            if (!string.IsNullOrWhiteSpace(updated.SignedAgreementFilePath))
                contract.SignedAgreementFilePath = updated.SignedAgreementFilePath;

            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<Contract?> UpdateStatusAsync(int id, ContractStatus status)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return null;

            contract.Status = status;
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return false;

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
