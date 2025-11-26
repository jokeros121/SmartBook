using SmartBook.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SmartBook.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Task AddAsync(Usuario usuario);
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario?> GetByEmailVerificationTokenAsync(string token);
        Task<Usuario?> GetByResetTokenAsync(string token);
        IQueryable<Usuario> Queryable();
        Task<IEnumerable<Usuario>> SearchAsync(string? nombres, int? rol);
        Task SaveChangesAsync();
    }
}
