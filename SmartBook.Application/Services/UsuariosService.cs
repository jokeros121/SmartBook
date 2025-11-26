using AutoMapper;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;
using System;

namespace SmartBook.Application.Services
{
    public class UsuariosService : IUsuariosService
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IEmailService _email;
        private readonly IJwtTokenService _jwt;
        private readonly IPasswordHasher _hasher;
        private readonly IMapper _mapper;

        public UsuariosService(IUsuarioRepository usuarioRepo, IEmailService email, IJwtTokenService jwt, IPasswordHasher hasher, IMapper mapper)
        {
            _usuarioRepo = usuarioRepo;
            _email = email;
            _jwt = jwt;
            _hasher = hasher;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UsuarioListDto>> SearchAsync(string? nombres, int? rol)
        {
            var users = await _usuarioRepo.SearchAsync(nombres, rol);
            return _mapper.Map<IEnumerable<UsuarioListDto>>(users);
        }

        public async Task<UsuarioDto?> GetByIdAsync(int id)
        {
            var u = await _usuarioRepo.GetByIdAsync(id);
            return u is null ? null : _mapper.Map<UsuarioDto>(u);
        }

        public async Task UpdateAsync(int id, UpdateUsuarioDto dto)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(id);
            if (usuario is null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            if (!dto.Email.EndsWith("@cecar.edu.co"))
                throw new ArgumentException("Solo se permiten correos institucionales (@cecar.edu.co).");

            if (usuario.Rol == RolUsuario.Admin)
                throw new UnauthorizedAccessException();

            usuario.Nombres = dto.Nombres;
            usuario.Email = dto.Email.ToLowerInvariant();
            usuario.Rol = (RolUsuario)dto.Rol;
            usuario.Activo = dto.Activo;

            await _usuarioRepo.SaveChangesAsync();
        }

        public async Task ChangeStateAsync(int id, bool activo)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(id);
            if (usuario is null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            usuario.Activo = activo;
            await _usuarioRepo.SaveChangesAsync();
        }

        public async Task<UserProfileDto?> GetProfileAsync(int id)
        {
            var u = await _usuarioRepo.GetByIdAsync(id);
            return u is null ? null : _mapper.Map<UserProfileDto>(u);
        }

        public async Task RegisterAsync(RegisterUsuarioDto dto)
        {
            if (await _usuarioRepo.GetByEmailAsync(dto.Email) != null)
                throw new ArgumentException("El correo ya está registrado.");

            var usuario = new Usuario
            {
                Identificacion = dto.Identificacion,
                Nombres = dto.Nombres,
                Email = dto.Email.ToLowerInvariant(),
                PasswordHash = _hasher.HashPassword(dto.Password),
                Rol = (RolUsuario)dto.Rol,
                EmailVerificationToken = Guid.NewGuid().ToString("N"),
                EmailTokenExpiresAt = DateTime.UtcNow.AddHours(1),
                Activo = false
            };

            await _usuarioRepo.AddAsync(usuario);
            await _usuarioRepo.SaveChangesAsync();

            var enlaceVerificacion = $"https://smartbook.runasp.net/api/seguridad/verificar-correo?token={usuario.EmailVerificationToken}";
            await _email.SendEmailAsync(usuario.Email, "Verificación de correo - SmartBook", $"<p>Hola {usuario.Nombres},</p><p>Haz clic <a href='{enlaceVerificacion}'>aquí</a> para verificar tu cuenta.</p>");
        }

        public async Task VerifyEmailAsync(string token)
        {
            var usuario = await _usuarioRepo.GetByEmailVerificationTokenAsync(token);
            if (usuario is null || usuario.EmailTokenExpiresAt < DateTime.UtcNow)
                throw new ArgumentException("El token es inválido o ha expirado.");

            usuario.EmailVerificationToken = null;
            usuario.EmailTokenExpiresAt = null;
            usuario.Activo = true;
            await _usuarioRepo.SaveChangesAsync();
        }

        public async Task<TokenResultDto> LoginAsync(LoginUsuarioDto dto)
        {
            var usuario = await _usuarioRepo.GetByEmailAsync(dto.Email.ToLowerInvariant());
            if (usuario is null || !_hasher.VerifyPassword(dto.Password, usuario.PasswordHash))
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            if (!usuario.Activo)
                throw new UnauthorizedAccessException("Cuenta inactiva o sin verificar.");

            var token = _jwt.GenerateToken(usuario.Id, usuario.Nombres, usuario.Rol.ToString());
            return new TokenResultDto
            {
                Token = token,
                Usuario = _mapper.Map<UsuarioDto>(usuario)
            };
        }

        public async Task RequestPasswordResetAsync(RequestPasswordResetDto dto)
        {
            var usuario = await _usuarioRepo.GetByEmailAsync(dto.Email.ToLowerInvariant());
            if (usuario is null)
                throw new KeyNotFoundException("No existe un usuario con ese correo.");

            usuario.ResetToken = Guid.NewGuid().ToString("N");
            usuario.ResetTokenExpiresAt = DateTime.UtcNow.AddHours(1);
            await _usuarioRepo.SaveChangesAsync();

            var enlace = $"http://127.0.0.1:5500/restablecer.html?token={usuario.ResetToken}";
            var html = $@"
                <h3>Recuperación de contraseña - SmartBook</h3>
                <p>Hola {usuario.Nombres},</p>
                <p>Has solicitado restablecer tu contraseña. Haz clic en el siguiente enlace:</p>
                <p><a href='{enlace}'>Restablecer contraseña</a></p>
                <p>Este enlace expirará en 1 hora.</p>
            ";

            await _email.SendEmailAsync(usuario.Email, "Recuperación de contraseña", html);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var usuario = await _usuarioRepo.GetByResetTokenAsync(dto.Token);
            if (usuario is null || usuario.ResetTokenExpiresAt < DateTime.UtcNow)
                throw new ArgumentException("El token es inválido o ha expirado.");

            usuario.PasswordHash = _hasher.HashPassword(dto.NewPassword);
            usuario.ResetToken = null;
            usuario.ResetTokenExpiresAt = null;
            await _usuarioRepo.SaveChangesAsync();
        }
    }
}
