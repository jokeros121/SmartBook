namespace SmartBook.Application.DTOs.Libros
{
    public class StockDto
    {
        public string Libro { get; set; } = default!;
        public string Nivel { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public int StockTotal { get; set; }
    }
}
