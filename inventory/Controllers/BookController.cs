using Inventory.Core.Entities.DTOs.Book;
using Inventory.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BookController> _log;

        public BookController(IBookService bookService, ILogger<BookController> log)
        {
            _bookService = bookService;
            _log = log;
        }

        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(List<BookDto>))]
        [HttpGet("GetBooks")]
        public IActionResult GetBooks()
        {
            return Ok(_bookService.GetBooks());
        }

        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BookDto))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpGet("GetBookById")]
        public IActionResult GetBookById(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound($"No se encontró el libro con ID {id}");
            }
            return Ok(book);
        }

        [Authorize]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BookDto))]
        [HttpPost("addBook")]
        public IActionResult AddBook(CreateBookDto dto)
        {
            _log.LogInformation("addBook: {BookName}", dto.BookName);
            return Ok(_bookService.AddBook(dto));
        }

        [Authorize]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BookDto))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpPut("updateBook")]
        public IActionResult UpdateBook(UpdateBookDto dto)
        {
            var updated = _bookService.UpdateBook(dto);
            if (updated == null)
            {
                return NotFound($"No se encontró el libro con ID {dto.Idbook}");
            }
            return Ok(updated);
        }

        [Authorize]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpDelete("deleteBook")]
        public IActionResult DeleteBook(int id)
        {
            var deleted = _bookService.DeleteBook(id);
            if (!deleted)
            {
                return NotFound($"No se encontró el libro con ID {id}");
            }
            return Ok(new { deleted = true, idbook = id });
        }

        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(List<PublisherDto>))]
        [HttpGet("GetPublishers")]
        public IActionResult GetPublishers()
        {
            return Ok(_bookService.GetPublishers());
        }

        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(PublisherDto))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpGet("GetPublisherById")]
        public IActionResult GetPublisherById(int id)
        {
            var publisher = _bookService.GetPublisherById(id);
            if (publisher == null)
            {
                return NotFound($"No se encontró la editorial con ID {id}");
            }
            return Ok(publisher);
        }

        [Authorize]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(PublisherDto))]
        [HttpPost("addPublisher")]
        public IActionResult AddPublisher(CreatePublisherDto dto)
        {
            return Ok(_bookService.AddPublisher(dto));
        }

        [Authorize]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(PublisherDto))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpPut("updatePublisher")]
        public IActionResult UpdatePublisher(UpdatePublisherDto dto)
        {
            var updated = _bookService.UpdatePublisher(dto);
            if (updated == null)
            {
                return NotFound($"No se encontró la editorial con ID {dto.Idpublisher}");
            }
            return Ok(updated);
        }

        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [HttpGet("GetBookCover")]
        public async Task<IActionResult> GetBookCover(string isbn, string size = "S")
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return BadRequest("El ISBN es requerido.");
            }

            try
            {
                var cover = await _bookService.GetBookCoverAsync(isbn, size);
                if (cover == null)
                {
                    return NotFound($"No se encontró portada para ISBN: {isbn}");
                }

                Response.Headers.CacheControl = "public, max-age=86400";
                return File(cover.Content, cover.ContentType);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error al obtener portada de Open Library para ISBN {Isbn}", isbn);
                return StatusCode((int)HttpStatusCode.InternalServerError, "Error al obtener la portada desde Open Library.");
            }
        }
    }
}
