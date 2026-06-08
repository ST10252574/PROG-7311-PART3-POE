using Microsoft.EntityFrameworkCore;
using SabeinGLMS.API.Data;
using SabeinGLMS.API.Models;

namespace SabeinGLMS.API.Services
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllAsync()
        {
            return await _context.Clients.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Client?> GetByIdAsync(int id)
        {
            return await _context.Clients.Include(c => c.Contracts).FirstOrDefaultAsync(c => c.ClientId == id);
        }

        public async Task<Client> CreateAsync(Client client)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<Client?> UpdateAsync(int id, Client updated)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return null;

            client.Name = updated.Name;
            client.ContactDetails = updated.ContactDetails;
            client.Region = updated.Region;
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
