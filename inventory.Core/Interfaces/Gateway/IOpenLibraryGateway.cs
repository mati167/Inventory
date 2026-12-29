using Inventory.Core.Entities.DTOs.Book;

namespace Inventory.Core.Interfaces.Gateway
{
    public interface IOpenLibraryGateway
    {
        Task<BookCoverResponse?> GetCoverByIsbnAsync(string isbn, string size = "S");
    }
}
