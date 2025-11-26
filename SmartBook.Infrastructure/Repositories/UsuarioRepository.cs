using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SmartBookDbContext _db;
        public UsuarioRepository(SmartBookDbContext db) => _db = db;

        public async Task AddAsync(Usuario usuario)
        {
            await _db.Usuarios.AddAsync(usuario);
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _db.Usuarios.FindAsync(id);
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario?> GetByEmailVerificationTokenAsync(string token)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
        }

        public async Task<Usuario?> GetByResetTokenAsync(string token)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(u => u.ResetToken == token);
        }

        public IQueryable<Usuario> Queryable() => _db.Usuarios.AsQueryable();

        public async Task<IEnumerable<Usuario>> SearchAsync(string? nombres, int? rol)
        {
            var q = _db.Usuarios.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nombres))
                q = q.Where(u => u.Nombres.Contains(nombres));

            if (rol.HasValue)
                q = q.Where(u => (int)u.Rol == rol.Value);

            return await q.ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
