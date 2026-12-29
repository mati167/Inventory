namespace Inventory.Core.Entities.DTOs.Book
{
    public class BookCoverResponse
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string ContentType { get; set; } = "image/jpeg";
    }
}
