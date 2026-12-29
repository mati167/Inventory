using Inventory.Core.Entities.DTOs.Book;

namespace Inventory.Core.Interfaces.Services
{
    public interface IBookService
    {
        List<BookDto> GetBooks();
        BookDto? GetBookById(int id);
        BookDto AddBook(CreateBookDto dto);
        BookDto? UpdateBook(UpdateBookDto dto);
        bool DeleteBook(int id);

        List<PublisherDto> GetPublishers();
        PublisherDto? GetPublisherById(int id);
        PublisherDto AddPublisher(CreatePublisherDto dto);
        PublisherDto? UpdatePublisher(UpdatePublisherDto dto);

        Task<BookCoverResponse?> GetBookCoverAsync(string isbn, string size = "S");
    }
}
