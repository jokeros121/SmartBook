using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Infrastructure.Repositories;
using SmartBook.Infrastructure.Email;
using SmartBook.Infrastructure.PDF;
using SmartBook.Infrastructure.Security;
using SmartBook.Infrastructure.Utils;

namespace SmartBook.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SmartBookDbContext>(opt =>
                opt.UseMySql(
                    configuration.GetConnectionString("MySql"),
                    ServerVersion.AutoDetect(configuration.GetConnectionString("MySql"))
                )
            );

            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<ILibroRepository, LibroRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IIngresoRepository, IngresoRepository>();
            services.AddScoped<IInventarioRepository, InventarioRepository>();

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPdfGenerator, PdfGenerator>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<ILoteCodeGenerator, LoteCodeGenerator>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            return services;
        }
    }
}
