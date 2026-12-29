namespace Inventory.Core.Entities.DAO;

public partial class Novel
{
    public int Idnovel { get; set; }

    public int Idbook { get; set; }

    public string? Isbn { get; set; }

    public short? PublicationYear { get; set; }

    public int? Pages { get; set; }

    public short? Edition { get; set; }

    public string? Language { get; set; }

    public int? Idpublisher { get; set; }

    public virtual Book BookNavigation { get; set; } = null!;

    public virtual Publisher? PublisherNavigation { get; set; }
}
