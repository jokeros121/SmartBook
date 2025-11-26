using SmartBook.Application.DTOs.Inventario;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _repo;

        public InventarioService(IInventarioRepository repo)
        {
            _repo = repo;
        }


        public async Task<InventarioDto?> GetInventarioAsync(int loteId)
        {
            var lote = await _repo.GetLoteWithLibroAsync(loteId);
            if (lote is null) return null;

            var cantidadComprada = await _repo.SumIngresosByLoteAsync(loteId);
            var cantidadVendida = await _repo.SumVentasByLoteAsync(loteId);

            return new InventarioDto
            {
                Nivel = lote.Libro.Nivel,
                NombreLibro = lote.Libro.Nombre,
                CantidadComprada = cantidadComprada,
                CantidadVendida = cantidadVendida,
                CantidadFisico = lote.StockDisponible,
                LoteCodigo = lote.Codigo
            };
        }


        public async Task<InventarioDto?> GetInventarioByCodigoAsync(string codigo)
        {
            var lote = await _repo.GetByCodigoExactoAsync(codigo);
            if (lote is null) return null;

            var cantidadComprada = await _repo.SumIngresosByLoteAsync(lote.Id);
            var cantidadVendida = await _repo.SumVentasByLoteAsync(lote.Id);

            return new InventarioDto
            {
                Nivel = lote.Libro.Nivel,
                NombreLibro = lote.Libro.Nombre,
                CantidadComprada = cantidadComprada,
                CantidadVendida = cantidadVendida,
                CantidadFisico = lote.StockDisponible,
                LoteCodigo = lote.Codigo
            };
        }

        public async Task<IEnumerable<InventarioDto>> GetLotesBySemestreAsync(string codigoBase)
        {
            var lotes = await _repo.GetLotesBySemestreAsync(codigoBase);

            return lotes.Select(lote => new InventarioDto
            {
                Nivel = lote.Libro.Nivel,
                NombreLibro = lote.Libro.Nombre,
                CantidadComprada = _repo.SumIngresosByLoteAsync(lote.Id).Result,
                CantidadVendida = _repo.SumVentasByLoteAsync(lote.Id).Result,
                CantidadFisico = lote.StockDisponible,
                LoteCodigo = lote.Codigo
            })
            .ToList();
        }
    }
}
