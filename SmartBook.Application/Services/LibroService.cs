using AutoMapper;
using SmartBook.Application.DTOs.Libros;
using SmartBook.Application.DTOs.Inventario;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Domain.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SmartBook.Application.Exceptions;

namespace SmartBook.Application.Services
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _repo;
        private readonly IInventarioRepository _inventarioRepo;
        private readonly IMapper _mapper;

        public LibroService(ILibroRepository repo, IInventarioRepository inventarioRepo, IMapper mapper)
        {
            _repo = repo;
            _inventarioRepo = inventarioRepo;
            _mapper = mapper;
        }

        public async Task<LibroDto> CreateAsync(CreateLibroDto dto)
        {
            var tipo = (TipoLibro)dto.Tipo;
            if (await _repo.AnyDuplicateAsync(dto.Nombre, dto.Nivel, tipo, dto.Edicion))
                throw new DuplicateLibroException("Ya existe un libro con los mismos datos.");

            var entity = _mapper.Map<Libro>(dto);

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return _mapper.Map<LibroDto>(entity);
        }

        public async Task<LibroDto?> GetByIdAsync(int id)
        {
            var l = await _repo.GetByIdAsync(id);
            return l is null ? null : _mapper.Map<LibroDto>(l);
        }

        public async Task<IEnumerable<LibroDto>> SearchAsync(string? nombre, string? nivel, int? tipo, string? editorial, string? edicion)
        {
            var q = _repo.Queryable();

            if (!string.IsNullOrWhiteSpace(nombre))
                q = q.Where(l => l.Nombre.Contains(nombre));

            if (!string.IsNullOrWhiteSpace(nivel))
                q = q.Where(l => l.Nivel.Contains(nivel));

            if (tipo.HasValue)
                q = q.Where(l => (int)l.Tipo == tipo.Value);

            if (!string.IsNullOrWhiteSpace(editorial))
                q = q.Where(l => l.Editorial.Contains(editorial));

            if (!string.IsNullOrWhiteSpace(edicion))
                q = q.Where(l => l.Edicion.Contains(edicion));

            var items = await Task.FromResult(q.Select(l => l).ToList());
            return _mapper.Map<IEnumerable<LibroDto>>(items);
        }

        public async Task UpdateAsync(int id, UpdateLibroDto dto)
        {
            var libro = await _repo.GetByIdAsync(id);
            if (libro is null)
                throw new KeyNotFoundException("Libro no encontrado.");

            if (await _repo.AnyDuplicateAsync(dto.Nombre, dto.Nivel, (TipoLibro)dto.Tipo, dto.Edicion, id))
                throw new DuplicateLibroException("Ya existe otro libro con los mismos datos.");

            _mapper.Map(dto, libro);

            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<StockDto>> GetStockGroupedAsync()
        {
            var stock = _repo.Queryable();

            var result = stock
                .SelectMany(l => l.Lotes)
                .GroupBy(l => new { l.Libro.Nombre, l.Libro.Nivel, l.Libro.Tipo })
                .Select(g => new StockDto
                {
                    Libro = g.Key.Nombre,
                    Nivel = g.Key.Nivel,
                    Tipo = g.Key.Tipo.ToString(),
                    StockTotal = g.Sum(l => l.StockDisponible)
                })
                .ToList();

            return await Task.FromResult(result);
        }
    }
}
