using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Domain.Interfaces
{
    public interface ILibroRepository
    {
        Task AddAsync(Libro libro);
        Task<Libro?> GetByIdAsync(int id);
        Task<bool> AnyDuplicateAsync(string nombre, string nivel, TipoLibro tipo, string edicion, int? exceptId = null);
        IQueryable<Libro> Queryable();
        Task SaveChangesAsync();
    }
}
