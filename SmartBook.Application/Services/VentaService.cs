using SmartBook.Application.DTOs.Ventas;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IIngresoRepository _ingresoRepo;
        private readonly IInventarioRepository _inventarioRepo;
        private readonly IPdfGenerator _pdf;
        private readonly IEmailService _email;

        public VentaService(
            IVentaRepository ventaRepo,
            IClienteRepository clienteRepo,
            IUsuarioRepository usuarioRepo,
            IIngresoRepository ingresoRepo,
            IInventarioRepository inventarioRepo,
            IPdfGenerator pdf,
            IEmailService email)
        {
            _ventaRepo = ventaRepo;
            _clienteRepo = clienteRepo;
            _usuarioRepo = usuarioRepo;
            _ingresoRepo = ingresoRepo;
            _inventarioRepo = inventarioRepo;
            _pdf = pdf;
            _email = email;
        }

        private async Task<string> GenerarNumeroReciboAsync()
        {
            int count = await _ventaRepo.CountAsync();
            int next = count + 1;
            return $"FAC-{DateTime.UtcNow.Year}-{next.ToString("D6")}";
        }

        public async Task<VentaResultDto> CreateVentaAsync(CreateVentaDto dto, int usuarioId)
        {

            var usuario = await _usuarioRepo.GetByIdAsync(usuarioId);
            if (usuario is null)
                throw new UnauthorizedAccessException("Usuario no válido.");

            var cliente = await _clienteRepo.GetByIdentificacionAsync(dto.IdentificacionCliente);
            if (cliente is null)
                throw new ArgumentException("Cliente no existe.");

            if (string.IsNullOrWhiteSpace(dto.NumeroComprobante))
                throw new ArgumentException("Debe ingresar el número de comprobante.");

            if (!dto.NumeroComprobante.All(char.IsDigit) || dto.NumeroComprobante.Length != 6)
                throw new ArgumentException("El comprobante debe tener 6 dígitos numéricos.");

            if (dto.Items == null || dto.Items.Count == 0)
                throw new ArgumentException("Debe incluir al menos un libro.");

            foreach (var item in dto.Items)
            {
                var lote = await _inventarioRepo.GetByCodigoAndLibroAsync(item.CodigoLote, item.LibroId);

                if (lote is null)
                    throw new ArgumentException($"No existe lote '{item.CodigoLote}' para el libro {item.LibroId}.");

                if (item.Cantidad <= 0)
                    throw new ArgumentException("Cantidad inválida.");

                if (lote.StockDisponible < item.Cantidad)
                    throw new ArgumentException($"Stock insuficiente en lote {lote.Codigo}.");
            }


            var venta = new Venta
            {
                NumeroRecibo = await GenerarNumeroReciboAsync(),
                NumeroComprobante = dto.NumeroComprobante,
                ClienteId = cliente.Id,
                UsuarioId = usuario.Id,
                Observaciones = dto.Observaciones,
                Fecha = DateTime.UtcNow
            };

            decimal total = 0;

           
            foreach (var item in dto.Items)
            {
                var lote = await _inventarioRepo.GetByCodigoAndLibroAsync(item.CodigoLote, item.LibroId);

                var ingreso = _ingresoRepo.Queryable()
                    .Where(i => i.LoteId == lote!.Id)
                    .OrderByDescending(i => i.Fecha)
                    .FirstOrDefault();

                if (ingreso is null)
                    throw new ArgumentException($"No existe ingreso registrado para el lote {lote!.Codigo}.");

       
                var precio = ingreso.ValorVentaPublico;

                var subtotal = precio * item.Cantidad;
                total += subtotal;

                lote.StockDisponible -= item.Cantidad;


                venta.Items.Add(new VentaItem
                {
                    LibroId = item.LibroId,
                    LoteId = lote.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precio
                });
            }

            venta.Total = total;

            await _ventaRepo.AddAsync(venta);
            await _ventaRepo.SaveChangesAsync();

            var ventaCompleta = await _ventaRepo.GetByIdWithDetailsAsync(venta.Id);

            if (ventaCompleta != null)
            {
                var pdfBytes = _pdf.GenerarFacturaPdf(ventaCompleta);

                await _email.SendEmailWithAttachmentAsync(
                    cliente.Email,
                    $"Factura - {ventaCompleta.NumeroRecibo}",
                    "<p>Gracias por su compra.</p>",
                    pdfBytes,
                    $"Factura_{ventaCompleta.NumeroRecibo}.pdf"
                );
            }

            return new VentaResultDto
            {
                Id = venta.Id,
                NumeroRecibo = venta.NumeroRecibo,
                NumeroComprobante = venta.NumeroComprobante,
                Total = venta.Total,
                Fecha = venta.Fecha,
                ClienteNombre = cliente.Nombres
            };
        }

        public async Task<VentaDetalleDto?> GetByIdAsync(int id)
        {
            var v = await _ventaRepo.GetByIdWithDetailsAsync(id);
            if (v == null) return null;

            return new VentaDetalleDto
            {
                Id = v.Id,
                NumeroRecibo = v.NumeroRecibo,
                NumeroComprobante = v.NumeroComprobante,
                Total = v.Total,
                Fecha = v.Fecha,
                ClienteNombre = v.Cliente.Nombres
            };
        }

        public Task<IEnumerable<VentaListDto>> SearchAsync(DateTime? desde, DateTime? hasta, string? cliente, int? libro)
        {
            var q = _ventaRepo.QueryableWithDetails();

            if (desde.HasValue)
                q = q.Where(v => v.Fecha >= desde.Value);

            if (hasta.HasValue)
                q = q.Where(v => v.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(cliente))
                q = q.Where(v => v.Cliente.Identificacion.Contains(cliente));

            if (libro.HasValue)
                q = q.Where(v => v.Items.Any(i => i.LibroId == libro.Value));

            var list = q.ToList();

            var result = list.Select(v => new VentaListDto
            {
                Id = v.Id,
                NumeroRecibo = v.NumeroRecibo,
                NumeroComprobante = v.NumeroComprobante,
                Total = v.Total,
                Fecha = v.Fecha,
                ClienteNombre = v.Cliente.Nombres
            });

            return Task.FromResult(result);
        }
    }
}
