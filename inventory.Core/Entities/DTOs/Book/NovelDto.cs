namespace Inventory.Core.Entities.DTOs.Book
{
    public class NovelDto
    {
        public int Idnovel { get; set; }
        public string? Isbn { get; set; }
        public short? PublicationYear { get; set; }
        public int? Pages { get; set; }
        public short? Edition { get; set; }
        public string? Language { get; set; }
        public PublisherDto? Publisher { get; set; }
    }
}
