using SmartBook.Application.DTOs.Libros;
using SmartBook.Application.DTOs.Inventario;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Application.Interfaces
{
    public interface ILibroService
    {
        Task<LibroDto> CreateAsync(CreateLibroDto dto);
        Task<LibroDto?> GetByIdAsync(int id);
        Task<IEnumerable<LibroDto>> SearchAsync(string? nombre, string? nivel, int? tipo, string? editorial, string? edicion);
        Task UpdateAsync(int id, UpdateLibroDto dto);
        Task<IEnumerable<StockDto>> GetStockGroupedAsync();
    }
}
