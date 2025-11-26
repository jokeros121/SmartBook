using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly SmartBookDbContext _db;
        public VentaRepository(SmartBookDbContext db) => _db = db;

        public async Task AddAsync(Venta venta)
        {
            await _db.Ventas.AddAsync(venta);
        }

        public async Task<Venta?> GetByIdWithDetailsAsync(int id)
        {
            return await _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Items).ThenInclude(i => i.Libro)
                .Include(v => v.Items).ThenInclude(i => i.Lote)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public IQueryable<Venta> QueryableWithDetails()
        {
            return _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Items)
                    .ThenInclude(i => i.Libro)
                .Include(v => v.Items)
                    .ThenInclude(i => i.Lote)
                .AsQueryable();
        }

        public IQueryable<Venta> Queryable() => _db.Ventas.AsQueryable();

        public async Task<int> CountAsync()
        {
            return await _db.Ventas.CountAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
