using Microsoft.Extensions.DependencyInjection;
using SmartBook.Application.Interfaces;
using SmartBook.Application.Mapping;
using SmartBook.Application.Services;

namespace SmartBook.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IClientesService, ClientesService>();
            services.AddScoped<IUsuariosService, UsuariosService>();
            services.AddScoped<ILibroService, LibroService>();
            services.AddScoped<IIngresoService, IngresoService>();
            services.AddScoped<IVentaService, VentaService>();
            services.AddScoped<IInventarioService, InventarioService>();

            services.AddAutoMapper(typeof(DomainToDtoProfile).Assembly);

            return services;
        }
    }
}
