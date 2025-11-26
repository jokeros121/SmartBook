using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class IngresoRepository : IIngresoRepository
    {
        private readonly SmartBookDbContext _db;
        public IngresoRepository(SmartBookDbContext db) => _db = db;

        public async Task AddAsync(Ingreso ingreso)
        {
            await _db.Ingresos.AddAsync(ingreso);
        }

        public async Task<Ingreso?> GetByIdAsync(int id)
        {
            return await _db.Ingresos.FindAsync(id);
        }

        public IQueryable<Ingreso> Queryable() => _db.Ingresos.AsQueryable();

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
