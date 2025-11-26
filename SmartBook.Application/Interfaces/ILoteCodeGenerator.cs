using System.Threading.Tasks;

namespace SmartBook.Application.Interfaces
{
    public interface ILoteCodeGenerator
    {
        Task<string> GenerateAsync();
    }
}
