using AutoMapper;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Application.DTOs.Ingresos;
using SmartBook.Application.DTOs.Libros;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.DTOs.Ventas;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;

namespace SmartBook.Application.Mapping
{
    public class DomainToDtoProfile : Profile
    {
        public DomainToDtoProfile()
        {
            CreateMap<Cliente, ClienteDto>().ReverseMap();

            CreateMap<Libro, LibroDto>().ReverseMap();

            CreateMap<CreateLibroDto, Libro>()
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre != null ? src.Nombre.Trim() : src.Nombre))
                .ForMember(dest => dest.Nivel, opt => opt.MapFrom(src => src.Nivel != null ? src.Nivel.Trim() : src.Nivel))
                .ForMember(dest => dest.Editorial, opt => opt.MapFrom(src => src.Editorial != null ? src.Editorial.Trim() : src.Editorial))
                .ForMember(dest => dest.Edicion, opt => opt.MapFrom(src => src.Edicion != null ? src.Edicion.Trim() : src.Edicion))
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => (TipoLibro)src.Tipo));

            CreateMap<UpdateLibroDto, Libro>()
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre != null ? src.Nombre.Trim() : src.Nombre))
                .ForMember(dest => dest.Nivel, opt => opt.MapFrom(src => src.Nivel != null ? src.Nivel.Trim() : src.Nivel))
                .ForMember(dest => dest.Editorial, opt => opt.MapFrom(src => src.Editorial != null ? src.Editorial.Trim() : src.Editorial))
                .ForMember(dest => dest.Edicion, opt => opt.MapFrom(src => src.Edicion != null ? src.Edicion.Trim() : src.Edicion))
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => (TipoLibro)src.Tipo));

            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));
            CreateMap<Usuario, UsuarioListDto>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));
            CreateMap<Usuario, UserProfileDto>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));

            CreateMap<Ingreso, IngresoDetalleDto>()
                .ForMember(dest => dest.CodigoLote, opt => opt.MapFrom(src => src.Lote.Codigo))
                .ForMember(dest => dest.LibroNombre, opt => opt.MapFrom(src => src.Libro.Nombre))
                .ForMember(dest => dest.Nivel, opt => opt.MapFrom(src => src.Libro.Nivel))
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Libro.Tipo.ToString()));
            CreateMap<Ingreso, IngresoListDto>();
            CreateMap<IngresoDto, Ingreso>();
            CreateMap<IngresoRegistroDto, Ingreso>();

            CreateMap<Venta, VentaResultDto>();
            CreateMap<Venta, VentaDetalleDto>();
            CreateMap<Venta, VentaListDto>();
        }
    }
}
