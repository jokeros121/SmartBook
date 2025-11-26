using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Interfaces;
using System.Threading.Tasks;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class InventariosController : ControllerBase
    {
        private readonly IInventarioService _service;

        public InventariosController(IInventarioService service)
        {
            _service = service;
        }

        [HttpGet("{loteId:int}")]
        public async Task<IActionResult> GetInventario(int loteId)
        {
            var inventario = await _service.GetInventarioAsync(loteId);
            return inventario is null
                ? NotFound(new { mensaje = "Lote no encontrado." })
                : Ok(inventario);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            var lote = await _service.GetInventarioByCodigoAsync(codigo);

            return lote is null
                ? NotFound(new { mensaje = $"No existe el lote con código '{codigo}'." })
                : Ok(lote);
        }

        [HttpGet("semestre/{codigoBase}")]
        public async Task<IActionResult> GetBySemestre(string codigoBase)
        {
            var lotes = await _service.GetLotesBySemestreAsync(codigoBase);

            if (lotes == null || !lotes.Any())
                return NotFound(new { mensaje = $"No existen lotes para el semestre '{codigoBase}'." });

            return Ok(lotes);
        }
    }
}
