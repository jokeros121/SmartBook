namespace SmartBook.Application.DTOs.Ventas
{
    public class CreateVentaItemDto
    {
        public int LibroId { get; set; }
        public string CodigoLote { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
