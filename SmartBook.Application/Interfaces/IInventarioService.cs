using SmartBook.Application.DTOs.Inventario;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Application.Interfaces
{
    public interface IInventarioService
    {
        Task<InventarioDto?> GetInventarioAsync(int loteId);
        Task<InventarioDto?> GetInventarioByCodigoAsync(string codigo);
        Task<IEnumerable<InventarioDto>> GetLotesBySemestreAsync(string codigoBase);
    }
}
