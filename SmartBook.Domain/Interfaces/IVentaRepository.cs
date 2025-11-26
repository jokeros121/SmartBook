using SmartBook.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Domain.Interfaces
{
    public interface IVentaRepository
    {
        Task AddAsync(Venta venta);

        Task<Venta?> GetByIdWithDetailsAsync(int id);
        IQueryable<Venta> Queryable();
        IQueryable<Venta> QueryableWithDetails();

        Task<int> CountAsync();

        Task SaveChangesAsync();
    }
}
