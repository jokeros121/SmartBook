using SmartBook.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Domain.Interfaces
{
    public interface IInventarioRepository
    {
        Task<Lote?> GetLoteWithLibroAsync(int loteId);
        Task<int> SumIngresosByLoteAsync(int loteId);
        Task<int> SumVentasByLoteAsync(int loteId);

        Task<Lote?> GetByCodigoExactoAsync(string codigo);

        Task<Lote?> GetByCodigoAndLibroAsync(string codigoBase, int libroId);

        Task<IEnumerable<Lote>> GetLotesBySemestreAsync(string codigoBase);
    }
}
