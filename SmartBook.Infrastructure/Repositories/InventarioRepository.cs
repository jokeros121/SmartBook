using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly SmartBookDbContext _db;

        public InventarioRepository(SmartBookDbContext db)
        {
            _db = db;
        }


        public async Task<Lote?> GetLoteWithLibroAsync(int loteId)
        {
            return await _db.Lotes
                .Include(l => l.Libro)
                .FirstOrDefaultAsync(l => l.Id == loteId);
        }


        public async Task<int> SumIngresosByLoteAsync(int loteId)
        {
            return await _db.Ingresos
                .Where(i => i.LoteId == loteId)
                .SumAsync(i => i.Unidades);
        }


        public async Task<int> SumVentasByLoteAsync(int loteId)
        {
            return await _db.VentaItems
                .Where(v => v.LoteId == loteId)
                .SumAsync(v => v.Cantidad);
        }


        public async Task<Lote?> GetByCodigoExactoAsync(string codigo)
        {
            return await _db.Lotes
                .Include(l => l.Libro)
                .FirstOrDefaultAsync(l => l.Codigo == codigo);
        }


        public async Task<Lote?> GetByCodigoAndLibroAsync(string codigoBase, int libroId)
        {
            return await _db.Lotes
                .Include(l => l.Libro)
                .Where(l => l.Codigo.StartsWith(codigoBase)) 
                .Where(l => l.LibroId == libroId)
                .OrderBy(l => l.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Lote>> GetLotesBySemestreAsync(string codigoBase)
        {
            return await _db.Lotes
                .Include(l => l.Libro)
                .Where(l => l.Codigo.StartsWith(codigoBase))
                .OrderBy(l => l.Codigo)
                .ToListAsync();
        }
    }
}
