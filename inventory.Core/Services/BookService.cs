using Inventory.Core.Entities.DTOs.Book;
using Inventory.Core.Interfaces.Gateway;
using Inventory.Core.Interfaces.Repository;
using Inventory.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Inventory.Core.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IOpenLibraryGateway _openLibraryGateway;
        private readonly ILogger<BookService> _log;

        public BookService(IBookRepository bookRepository, IOpenLibraryGateway openLibraryGateway, ILogger<BookService> log)
        {
            _bookRepository = bookRepository;
            _openLibraryGateway = openLibraryGateway;
            _log = log;
        }

        public List<BookDto> GetBooks()
        {
            return _bookRepository.GetBookList();
        }

        public BookDto? GetBookById(int id)
        {
            return _bookRepository.GetBookById(id);
        }

        public BookDto AddBook(CreateBookDto dto)
        {
            _log.LogInformation("Agregando libro: {BookName}", dto.BookName);
            return _bookRepository.AddBook(dto);
        }

        public BookDto? UpdateBook(UpdateBookDto dto)
        {
            _log.LogInformation("Actualizando libro ID: {Idbook}", dto.Idbook);
            return _bookRepository.UpdateBook(dto);
        }

        public bool DeleteBook(int id)
        {
            _log.LogInformation("Eliminando libro ID: {Idbook}", id);
            return _bookRepository.DeleteBook(id);
        }

        public List<PublisherDto> GetPublishers()
        {
            return _bookRepository.GetPublishers();
        }

        public PublisherDto? GetPublisherById(int id)
        {
            return _bookRepository.GetPublisherById(id);
        }

        public PublisherDto AddPublisher(CreatePublisherDto dto)
        {
            _log.LogInformation("Agregando editorial: {PublisherName}", dto.PublisherName);
            return _bookRepository.AddPublisher(dto);
        }

        public PublisherDto? UpdatePublisher(UpdatePublisherDto dto)
        {
            _log.LogInformation("Actualizando editorial ID: {Idpublisher}", dto.Idpublisher);
            return _bookRepository.UpdatePublisher(dto);
        }

        public Task<BookCoverResponse?> GetBookCoverAsync(string isbn, string size = "S")
        {
            return _openLibraryGateway.GetCoverByIsbnAsync(isbn, size);
        }
    }
}
