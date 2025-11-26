using SmartBook.Application.DTOs.Ingresos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Application.Interfaces
{
    public interface IIngresoService
    {
        Task<IngresoResultDto> RegistrarAsync(CreateIngresoDto dto);
        Task<IngresoDetalleDto?> GetByIdAsync(int id);
        Task<IEnumerable<IngresoResultDto>> BuscarAsync(System.DateTime? desde, System.DateTime? hasta, string? lote);
    }
}
