using Inventory.Core.Entities.DTOs.Book;

namespace Inventory.Core.Interfaces.Repository
{
    public interface IBookRepository
    {
        List<BookDto> GetBookList();
        BookDto? GetBookById(int id);
        BookDto AddBook(CreateBookDto dto);
        BookDto? UpdateBook(UpdateBookDto dto);
        bool DeleteBook(int id);

        List<PublisherDto> GetPublishers();
        PublisherDto? GetPublisherById(int id);
        PublisherDto AddPublisher(CreatePublisherDto dto);
        PublisherDto? UpdatePublisher(UpdatePublisherDto dto);
    }
}
