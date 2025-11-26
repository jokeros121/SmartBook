using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly SmartBookDbContext _db;
        public LibroRepository(SmartBookDbContext db) => _db = db;

        public async Task AddAsync(Libro libro)
        {
            await _db.Libros.AddAsync(libro);
        }

        public async Task<Libro?> GetByIdAsync(int id)
        {
            return await _db.Libros.FindAsync(id);
        }

        public IQueryable<Libro> Queryable()
        {
            return _db.Libros.AsQueryable();
        }

        public async Task<bool> AnyDuplicateAsync(string nombre, string nivel, TipoLibro tipo, string edicion, int? exceptId = null)
        {
            var q = _db.Libros.AsQueryable();
            if (exceptId.HasValue)
                q = q.Where(l => l.Id != exceptId.Value);

            return await q.AnyAsync(l => l.Nombre == nombre && l.Nivel == nivel && l.Tipo == tipo && l.Edicion == edicion);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
