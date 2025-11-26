using AutoMapper;
using SmartBook.Application.DTOs.Ingresos;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class IngresoService : IIngresoService
    {
        private readonly IIngresoRepository _repo;
        private readonly ILibroRepository _libroRepo;
        private readonly IMapper _mapper;
        private readonly ILoteCodeGenerator _loteGenerator;

        public IngresoService(IIngresoRepository repo, ILibroRepository libroRepo, IMapper mapper, ILoteCodeGenerator loteGenerator)
        {
            _repo = repo;
            _libroRepo = libroRepo;
            _mapper = mapper;
            _loteGenerator = loteGenerator;
        }

        public async Task<IngresoResultDto> RegistrarAsync(CreateIngresoDto dto)
        {
            if (dto.ValorCompra <= 0 || dto.ValorVentaPublico <= 0)
                throw new ArgumentException("Los valores deben ser mayores que cero.");

            var libro = await _libroRepo.GetByIdAsync(dto.LibroId);
            if (libro is null)
                throw new KeyNotFoundException("Libro no encontrado.");

            string codigoLote = await _loteGenerator.GenerateAsync();

            var lote = new Lote
            {
                Codigo = codigoLote,
                LibroId = dto.LibroId,
                StockDisponible = dto.Unidades,
                FechaIngreso = DateTime.UtcNow
            };

            var ingreso = new Ingreso
            {
                Fecha = DateTime.UtcNow,
                Lote = lote,
                LibroId = dto.LibroId,
                Unidades = dto.Unidades,
                ValorCompra = dto.ValorCompra,
                ValorVentaPublico = dto.ValorVentaPublico
            };

            await _repo.AddAsync(ingreso);
            await _repo.SaveChangesAsync();

            return new IngresoResultDto
            {
                Id = ingreso.Id,
                Fecha = ingreso.Fecha,
                CodigoLote = lote.Codigo,
                Unidades = ingreso.Unidades,
                ValorCompra = ingreso.ValorCompra,
                ValorVentaPublico = ingreso.ValorVentaPublico
            };
        }

        public Task<IngresoDetalleDto?> GetByIdAsync(int id)
        {
            var ingreso = _repo.Queryable().Where(i => i.Id == id).Select(i => new IngresoDetalleDto
            {
                Id = i.Id,
                CodigoLote = i.Lote.Codigo,
                Fecha = i.Fecha,
                LibroNombre = i.Libro.Nombre,
                Nivel = i.Libro.Nivel,
                Tipo = i.Libro.Tipo.ToString(),
                Unidades = i.Unidades,
                ValorCompra = i.ValorCompra,
                ValorVentaPublico = i.ValorVentaPublico
            }).FirstOrDefault();

            return Task.FromResult(ingreso);
        }

        public Task<IEnumerable<IngresoResultDto>> BuscarAsync(DateTime? desde, DateTime? hasta, string? lote)
        {
            var query = _repo.Queryable();

            if (desde.HasValue)
                query = query.Where(i => i.Fecha >= desde.Value);

            if (hasta.HasValue)
                query = query.Where(i => i.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(lote))
                query = query.Where(i => i.Lote.Codigo.Contains(lote));

            var resultados = query.OrderByDescending(i => i.Fecha)
                .Select(i => new IngresoResultDto
                {
                    Id = i.Id,
                    Fecha = i.Fecha,
                    CodigoLote = i.Lote.Codigo,
                    Unidades = i.Unidades,
                    ValorCompra = i.ValorCompra,
                    ValorVentaPublico = i.ValorVentaPublico
                })
                .ToList();

            return Task.FromResult((IEnumerable<IngresoResultDto>)resultados);
        }
    }
}
