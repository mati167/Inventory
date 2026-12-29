using Inventory.Core.Entities.DAO;
using Inventory.Core.Entities.DTOs.Book;
using Inventory.Core.Entities.DTOs.Country;
using Inventory.Core.Entities.DTOs.General;
using Inventory.Core.Interfaces.Repository;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Inventory.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly DatabaseContext _dbContext;
        private readonly ILogger<BookRepository> _logger;

        public BookRepository(DatabaseContext dbContext, ILogger<BookRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public List<BookDto> GetBookList()
        {
            _logger.LogTrace("Obteniendo lista de libros");
            return _dbContext.Books
                .Include(b => b.idauthors)
                .Include(b => b.idgenres)
                .Include(b => b.idcountries)
                .Include(b => b.Novel)
                    .ThenInclude(n => n!.PublisherNavigation)
                .AsSplitQuery()
                .Select(b => new BookDto
                {
                    Idbook = b.Idbook,
                    BookName = b.BookName,
                    OriginalName = b.OriginalName,
                    OriginalLanguage = b.OriginalLanguage,
                    Novel = b.Novel == null
                        ? null
                        : new NovelDto
                        {
                            Idnovel = b.Novel.Idnovel,
                            Isbn = b.Novel.Isbn,
                            PublicationYear = b.Novel.PublicationYear,
                            Pages = b.Novel.Pages,
                            Edition = b.Novel.Edition,
                            Language = b.Novel.Language,
                            Publisher = b.Novel.PublisherNavigation == null
                                ? null
                                : new PublisherDto
                                {
                                    Idpublisher = b.Novel.PublisherNavigation.Idpublisher,
                                    PublisherName = b.Novel.PublisherNavigation.PublisherName
                                }
                        },
                    Authors = b.idauthors
                        .Select(a => new idDescriptionDTO { Id = a.idpersona, description = (a.lastname ?? "") + "," + (a.name ?? "") })
                        .ToList(),
                    Countries = b.idcountries
                        .Select(c => new idDesciptionCountryDTO { Id = c.idcountry, description = c.countryname, isoCode = c.ISOCode ?? string.Empty })
                        .ToList(),
                    Genres = b.idgenres
                        .Select(g => new idDescriptionDTO { Id = g.idgenre, description = g.description ?? "S/D" })
                        .ToList()
                })
                .OrderBy(b => b.BookName)
                .ToList();
        }

        public BookDto? GetBookById(int id)
        {
            _logger.LogTrace("Obteniendo libro por ID: {Id}", id);
            var book = _dbContext.Books
                .Include(b => b.idauthors)
                .Include(b => b.idgenres)
                .Include(b => b.idcountries)
                .Include(b => b.Novel)
                    .ThenInclude(n => n!.PublisherNavigation)
                .AsSplitQuery()
                .FirstOrDefault(b => b.Idbook == id);

            return book == null ? null : MapToDto(book);
        }

        public BookDto AddBook(CreateBookDto dto)
        {
            var authors = _dbContext.Person.Where(p => dto.AuthorIds.Contains(p.idpersona)).ToList();
            var genres = _dbContext.Genres.Where(g => dto.GenreIds.Contains(g.idgenre)).ToList();
            var countries = _dbContext.Countries.Where(c => dto.CountryIds.Contains(c.idcountry)).ToList();

            var book = new Book
            {
                BookName = dto.BookName,
                OriginalName = dto.OriginalName,
                OriginalLanguage = dto.OriginalLanguage,
                idauthors = authors,
                idgenres = genres,
                idcountries = countries
            };

            var normalizedIsbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim();
            var hasNovelData = normalizedIsbn != null
                || dto.PublicationYear.HasValue
                || dto.Pages.HasValue
                || dto.Edition.HasValue
                || !string.IsNullOrWhiteSpace(dto.Language)
                || dto.Idpublisher.HasValue;

            if (hasNovelData)
            {
                var publisher = dto.Idpublisher.HasValue
                    ? _dbContext.Publishers.FirstOrDefault(p => p.Idpublisher == dto.Idpublisher.Value)
                    : null;

                book.Novel = new Novel
                {
                    Isbn = normalizedIsbn,
                    PublicationYear = dto.PublicationYear,
                    Pages = dto.Pages,
                    Edition = dto.Edition,
                    Language = dto.Language,
                    Idpublisher = publisher?.Idpublisher,
                    PublisherNavigation = publisher
                };
            }

            _dbContext.Books.Add(book);
            _dbContext.SaveChanges();

            return MapToDto(book);
        }

        public BookDto? UpdateBook(UpdateBookDto dto)
        {
            var book = _dbContext.Books
                .Include(b => b.idauthors)
                .Include(b => b.idgenres)
                .Include(b => b.idcountries)
                .Include(b => b.Novel)
                    .ThenInclude(n => n!.PublisherNavigation)
                .AsSplitQuery()
                .FirstOrDefault(b => b.Idbook == dto.Idbook);

            if (book == null)
            {
                return null;
            }

            book.BookName = dto.BookName;
            book.OriginalName = dto.OriginalName;
            book.OriginalLanguage = dto.OriginalLanguage;

            book.idauthors = _dbContext.Person.Where(p => dto.AuthorIds.Contains(p.idpersona)).ToList();
            book.idgenres = _dbContext.Genres.Where(g => dto.GenreIds.Contains(g.idgenre)).ToList();
            book.idcountries = _dbContext.Countries.Where(c => dto.CountryIds.Contains(c.idcountry)).ToList();

            var normalizedIsbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim();
            var hasNovelData = normalizedIsbn != null
                || dto.PublicationYear.HasValue
                || dto.Pages.HasValue
                || dto.Edition.HasValue
                || !string.IsNullOrWhiteSpace(dto.Language)
                || dto.Idpublisher.HasValue;

            if (hasNovelData || book.Novel != null)
            {
                var publisher = dto.Idpublisher.HasValue
                    ? _dbContext.Publishers.FirstOrDefault(p => p.Idpublisher == dto.Idpublisher.Value)
                    : null;

                if (book.Novel == null)
                {
                    book.Novel = new Novel();
                }

                book.Novel.Isbn = normalizedIsbn;
                book.Novel.PublicationYear = dto.PublicationYear;
                book.Novel.Pages = dto.Pages;
                book.Novel.Edition = dto.Edition;
                book.Novel.Language = dto.Language;
                book.Novel.Idpublisher = publisher?.Idpublisher;
                book.Novel.PublisherNavigation = publisher;
            }

            _dbContext.SaveChanges();

            return MapToDto(book);
        }

        public bool DeleteBook(int id)
        {
            var book = _dbContext.Books
                .Include(b => b.idauthors)
                .Include(b => b.idgenres)
                .Include(b => b.idcountries)
                .Include(b => b.Novel)
                .FirstOrDefault(b => b.Idbook == id);

            if (book == null)
            {
                return false;
            }

            book.idauthors.Clear();
            book.idgenres.Clear();
            book.idcountries.Clear();

            if (book.Novel != null)
            {
                _dbContext.Novels.Remove(book.Novel);
            }

            _dbContext.Books.Remove(book);
            _dbContext.SaveChanges();
            return true;
        }

        public List<PublisherDto> GetPublishers()
        {
            return _dbContext.Publishers
                .Select(p => new PublisherDto
                {
                    Idpublisher = p.Idpublisher,
                    PublisherName = p.PublisherName
                })
                .OrderBy(p => p.PublisherName)
                .ToList();
        }

        public PublisherDto? GetPublisherById(int id)
        {
            return _dbContext.Publishers
                .Where(p => p.Idpublisher == id)
                .Select(p => new PublisherDto
                {
                    Idpublisher = p.Idpublisher,
                    PublisherName = p.PublisherName
                })
                .FirstOrDefault();
        }

        public PublisherDto AddPublisher(CreatePublisherDto dto)
        {
            var publisher = new Publisher
            {
                PublisherName = dto.PublisherName
            };

            _dbContext.Publishers.Add(publisher);
            _dbContext.SaveChanges();

            return new PublisherDto
            {
                Idpublisher = publisher.Idpublisher,
                PublisherName = publisher.PublisherName
            };
        }

        public PublisherDto? UpdatePublisher(UpdatePublisherDto dto)
        {
            var publisher = _dbContext.Publishers.FirstOrDefault(p => p.Idpublisher == dto.Idpublisher);
            if (publisher == null)
            {
                return null;
            }

            publisher.PublisherName = dto.PublisherName;
            _dbContext.SaveChanges();

            return new PublisherDto
            {
                Idpublisher = publisher.Idpublisher,
                PublisherName = publisher.PublisherName
            };
        }

        private static BookDto MapToDto(Book b)
        {
            return new BookDto
            {
                Idbook = b.Idbook,
                BookName = b.BookName,
                OriginalName = b.OriginalName,
                OriginalLanguage = b.OriginalLanguage,
                Novel = b.Novel == null
                    ? null
                    : new NovelDto
                    {
                        Idnovel = b.Novel.Idnovel,
                        Isbn = b.Novel.Isbn,
                        PublicationYear = b.Novel.PublicationYear,
                        Pages = b.Novel.Pages,
                        Edition = b.Novel.Edition,
                        Language = b.Novel.Language,
                        Publisher = b.Novel.PublisherNavigation == null
                            ? null
                            : new PublisherDto
                            {
                                Idpublisher = b.Novel.PublisherNavigation.Idpublisher,
                                PublisherName = b.Novel.PublisherNavigation.PublisherName
                            }
                    },
                Authors = b.idauthors
                    .Select(a => new idDescriptionDTO { Id = a.idpersona, description = (a.lastname ?? "") + "," + (a.name ?? "") })
                    .ToList(),
                Countries = b.idcountries
                    .Select(c => new idDesciptionCountryDTO { Id = c.idcountry, description = c.countryname, isoCode = c.ISOCode ?? string.Empty })
                    .ToList(),
                Genres = b.idgenres
                    .Select(g => new idDescriptionDTO { Id = g.idgenre, description = g.description ?? "S/D" })
                    .ToList()
            };
        }
    }
}
