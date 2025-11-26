using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.Interfaces;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuariosService _service;

        public UsuariosController(IUsuariosService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegistrarUsuario([FromBody] RegisterUsuarioDto dto)
        {
            try
            {
                await _service.RegisterAsync(dto);
                return Ok(new { mensaje = "Usuario registrado. Revisa tu correo para verificar tu cuenta." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BuscarUsuarios([FromQuery] string? nombres, [FromQuery] int? rol)
        {
            var usuarios = await _service.SearchAsync(nombres, rol);
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await _service.GetByIdAsync(id);
            return usuario is null ? NotFound(new { mensaje = "Usuario no encontrado." }) : Ok(usuario);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UpdateUsuarioDto dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);
                return Ok(new { mensaje = "Usuario actualizado correctamente." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { mensaje = "Usuario no encontrado." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }


        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            try
            {
                await _service.ChangeStateAsync(id, activo);
                var estado = activo ? "activado" : "inactivado";
                return Ok(new { mensaje = $"Usuario {estado} correctamente." });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { mensaje = "Usuario no encontrado." });
            }
        }
    }
}
