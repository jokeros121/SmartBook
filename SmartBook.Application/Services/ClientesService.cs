using AutoMapper;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Globalization;
using System.Text;

namespace SmartBook.Application.Services
{
    public class ClientesService : IClientesService
    {
        private readonly IClienteRepository _repo;
        private readonly IMapper _mapper;

        public ClientesService(IClienteRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ClienteDto> CreateAsync(CreateClienteDto dto)
        {
            if (await _repo.AnyByIdentificacionAsync(dto.Identificacion))
                throw new InvalidOperationException("Identificación ya registrada");

            if (await _repo.AnyByEmailAsync(dto.Email))
                throw new InvalidOperationException("Email ya registrado");

            if (await _repo.AnyByCelularAsync(dto.Celular))
                throw new InvalidOperationException("Celular ya registrado");

            var entity = new Cliente
            {
                Identificacion = dto.Identificacion,
                Nombres = StringSanitizer.WithoutDiacritics(dto.Nombres.Trim()),
                FechaNacimiento = dto.FechaNacimiento,
                Email = dto.Email.ToLowerInvariant(),
                Celular = dto.Celular
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return _mapper.Map<ClienteDto>(entity);
        }

        public async Task<ClienteDto?> GetByIdentificacionAsync(string identificacion)
        {
            var c = await _repo.GetByIdentificacionAsync(identificacion);
            return c is null ? null : _mapper.Map<ClienteDto>(c);
        }

        public async Task<IEnumerable<ClienteDto>> SearchAsync(string? nombres)
        {
            var items = await _repo.SearchByNombresAsync(nombres);
            return _mapper.Map<IEnumerable<ClienteDto>>(items);
        }

        public async Task UpdateAsync(string identificacion, UpdateClienteDto dto)
        {
            var c = await _repo.GetByIdentificacionAsync(identificacion);
            if (c is null)
                throw new KeyNotFoundException("Cliente no encontrado");

            c.Nombres = StringSanitizer.WithoutDiacritics(dto.Nombres.Trim());
            c.Email = dto.Email.ToLowerInvariant();
            c.Celular = dto.Celular;
            c.FechaNacimiento = dto.FechaNacimiento;
            c.FechaActualizacion = DateTime.UtcNow;

            await _repo.SaveChangesAsync();
        }
    }

    public static class StringSanitizer
    {
        public static string WithoutDiacritics(string input)
        {
            var normalized = input.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}