using Microsoft.EntityFrameworkCore;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Application.Interfaces;

namespace SmartBook.Infrastructure.Utils
{
    public class LoteCodeGenerator : ILoteCodeGenerator
    {
        private readonly SmartBookDbContext _db;
        public LoteCodeGenerator(SmartBookDbContext db) => _db = db;

        public async Task<string> GenerateAsync()
        {
            var now = DateTime.Now;
            int year = now.Year;
            int semestre = (now.Month <= 6) ? 1 : 2;
            string prefix = $"{year}-S{semestre}";

            var lastLote = await _db.Lotes
                .Where(l => l.Codigo.StartsWith(prefix))
                .OrderByDescending(l => l.Id)
                .FirstOrDefaultAsync();

            int next = 1;
            if (lastLote != null)
            {
                var parts = lastLote.Codigo.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int num))
                    next = num + 1;
            }

            return $"{prefix}-{next}";
        }
    }
}
