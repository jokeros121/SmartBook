using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SmartBookDbContext _db;
        public ClienteRepository(SmartBookDbContext db) => _db = db;

        public async Task AddAsync(Cliente cliente)
        {
            await _db.Clientes.AddAsync(cliente);
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _db.Clientes.FindAsync(id);
        }

        public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        {
            return await _db.Clientes.FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> AnyByIdentificacionAsync(string identificacion)
        {
            return await _db.Clientes.AnyAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> AnyByEmailAsync(string email)
        {
            return await _db.Clientes.AnyAsync(c => c.Email == email);
        }

        public async Task<bool> AnyByCelularAsync(string celular)
        {
            return await _db.Clientes.AnyAsync(c => c.Celular == celular);
        }

        public async Task<IEnumerable<Cliente>> SearchByNombresAsync(string? nombres)
        {
            var q = _db.Clientes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nombres))
                q = q.Where(c => c.Nombres.Contains(nombres));

            return await q.ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
