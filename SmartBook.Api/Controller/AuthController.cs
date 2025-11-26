using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.Interfaces;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeguridadController : ControllerBase
    {
        private readonly IUsuariosService _usuariosService;

        public SeguridadController(IUsuariosService usuariosService)
        {
            _usuariosService = usuariosService;
        }

        [HttpGet("verificar-correo")]
        [AllowAnonymous]
        public async Task<IActionResult> VerificarCorreo([FromQuery] string token)
        {
            try
            {
                await _usuariosService.VerifyEmailAsync(token);
                return Ok(new { mensaje = "Correo verificado correctamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("iniciar-sesion")]
        [AllowAnonymous]
        public async Task<IActionResult> IniciarSesion(LoginUsuarioDto dto)
        {
            try
            {
                var result = await _usuariosService.LoginAsync(dto);
                return Ok(new { token = result.Token, usuario = result.Usuario });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
        }

        [HttpPost("solicitar-restablecimiento")]
        [AllowAnonymous]
        public async Task<IActionResult> SolicitarRestablecimiento(RequestPasswordResetDto dto)
        {
            try
            {
                await _usuariosService.RequestPasswordResetAsync(dto);
                return Ok(new { mensaje = "Se ha enviado un enlace de recuperación a tu correo." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }

        [HttpPost("restablecer-contrasena")]
        [AllowAnonymous]
        public async Task<IActionResult> RestablecerContrasena(ResetPasswordDto dto)
        {
            try
            {
                await _usuariosService.ResetPasswordAsync(dto);
                return Ok(new { mensaje = "Contraseña restablecida correctamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("perfil")]
        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;

            if (string.IsNullOrEmpty(idClaim))
                return Unauthorized(new { mensaje = "Token inválido." });

            if (!int.TryParse(idClaim, out int userId))
                return BadRequest(new { mensaje = "ID de usuario inválido." });

            var perfil = await _usuariosService.GetProfileAsync(userId);
            if (perfil is null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(perfil);
        }
    }
}
