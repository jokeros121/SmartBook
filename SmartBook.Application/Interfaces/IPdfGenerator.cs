using SmartBook.Domain.Entities;

namespace SmartBook.Application.Interfaces
{
    public interface IPdfGenerator
    {
        byte[] GenerarFacturaPdf(Venta venta);
    }
}
