using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Core.Entities.DAO;

public partial class Country
{
    public int idcountry { get; set; }

    public string countryname { get; set; } = null!;

    public int? idcontinent { get; set; }
    [Column("isocode")]
    public string? ISOCode { get; set; }

    public virtual Continent? idcontinentNavigation { get; set; }

    public virtual ICollection<Film> idfilms { get; set; } = new List<Film>();

    public virtual ICollection<Person> idpeople { get; set; } = new List<Person>();

    public virtual ICollection<Book> idbooks { get; set; } = new List<Book>();
}
