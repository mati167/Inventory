namespace Inventory.Core.Entities.DTOs.Book
{
    public class CreateBookDto
    {
        public string BookName { get; set; } = string.Empty;
        public string? OriginalName { get; set; }
        public string? OriginalLanguage { get; set; }

        // Datos de la tabla novel (opcionales si solo se carga el registro base en book)
        public string? Isbn { get; set; }
        public short? PublicationYear { get; set; }
        public int? Pages { get; set; }
        public short? Edition { get; set; }
        public string? Language { get; set; }
        public int? Idpublisher { get; set; }

        // Relaciones N:N (book_author, book_genre, book_country)
        public List<int> AuthorIds { get; set; } = new();
        public List<int> GenreIds { get; set; } = new();
        public List<int> CountryIds { get; set; } = new();
    }
}
