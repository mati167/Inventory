using Inventory.Core.Entities.DTOs.Country;
using Inventory.Core.Entities.DTOs.General;

namespace Inventory.Core.Entities.DTOs.Book
{
    public class BookDto
    {
        public int Idbook { get; set; }
        public string? BookName { get; set; }
        public string? OriginalName { get; set; }
        public string? OriginalLanguage { get; set; }
        public NovelDto? Novel { get; set; }
        public List<idDescriptionDTO> Authors { get; set; } = new();
        public List<idDesciptionCountryDTO> Countries { get; set; } = new();
        public List<idDescriptionDTO> Genres { get; set; } = new();
    }
}
