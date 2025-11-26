using SmartBook.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Domain.Interfaces
{
    public interface IIngresoRepository
    {
        Task AddAsync(Ingreso ingreso);
        Task<Ingreso?> GetByIdAsync(int id);
        IQueryable<Ingreso> Queryable();
        Task SaveChangesAsync();
    }
}
