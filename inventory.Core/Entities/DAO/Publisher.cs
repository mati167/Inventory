using System;
using System.Collections.Generic;

namespace Inventory.Core.Entities.DAO;

public partial class Publisher
{
    public int Idpublisher { get; set; }

    public string? PublisherName { get; set; }

    public virtual ICollection<Novel> Novels { get; set; } = new List<Novel>();
}
