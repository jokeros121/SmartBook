using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Entities;

public class Lote
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;

    public int StockDisponible { get; set; }
    public DateTime FechaIngreso { get; set; }
}
 