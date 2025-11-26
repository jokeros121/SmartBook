using SmartBook.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task AddAsync(Cliente cliente);
        Task<Cliente?> GetByIdAsync(int id);
        Task<Cliente?> GetByIdentificacionAsync(string identificacion);
        Task<bool> AnyByIdentificacionAsync(string identificacion);
        Task<bool> AnyByEmailAsync(string email);
        Task<bool> AnyByCelularAsync(string celular);
        Task<IEnumerable<Cliente>> SearchByNombresAsync(string? nombres);
        Task SaveChangesAsync();
    }
}
