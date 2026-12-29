using System;
using System.Collections.Generic;

namespace Inventory.Core.Entities.DAO;

public partial class Book
{
    public int Idbook { get; set; }

    public string? BookName { get; set; }

    public string? OriginalName { get; set; }

    public string? OriginalLanguage { get; set; }

    public virtual Novel? Novel { get; set; }

    public virtual ICollection<Person> idauthors { get; set; } = new List<Person>();

    public virtual ICollection<Genre> idgenres { get; set; } = new List<Genre>();

    public virtual ICollection<Country> idcountries { get; set; } = new List<Country>();

    public virtual ICollection<Comic> Comics { get; set; } = new List<Comic>();

    public virtual ICollection<Literature> Literatures { get; set; } = new List<Literature>();

    public virtual ICollection<Manga> Mangas { get; set; } = new List<Manga>();
}
