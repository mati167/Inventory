using Inventory.Core.Entities.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Inventory.Infrastructure.Data.Configurations.LIBROS.GENERAL
{
    public class bookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> entity)
        {
            entity.HasKey(e => e.Idbook).HasName("book_pkey");

            entity.ToTable("book");

            entity.Property(e => e.Idbook)
                .HasColumnName("idbook")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.BookName)
                .HasColumnName("bookname");

            entity.Property(e => e.OriginalName)
                .HasColumnName("originalname");

            entity.Property(e => e.OriginalLanguage)
                .HasColumnName("original_language");

            entity.HasMany(d => d.idauthors).WithMany(p => p.Idbooks)
                .UsingEntity<Dictionary<string, object>>(
                    "book_author",
                    r => r.HasOne<Person>().WithMany()
                        .HasForeignKey("idperson")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_author_idperson_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("idbook")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_author_idbook_fkey"),
                    j =>
                    {
                        j.HasKey("idbook", "idperson").HasName("book_author_pkey");
                        j.ToTable("book_author");
                        j.IndexerProperty<int>("idbook").HasColumnName("idbook");
                        j.IndexerProperty<int>("idperson").HasColumnName("idperson");
                    });

            entity.HasMany(d => d.idgenres).WithMany(p => p.idbooks)
                .UsingEntity<Dictionary<string, object>>(
                    "book_genre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("idgenre")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_genre_idgenre_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("idbook")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_genre_idbook_fkey"),
                    j =>
                    {
                        j.HasKey("idbook", "idgenre").HasName("book_genre_pkey");
                        j.ToTable("book_genre");
                        j.IndexerProperty<int>("idbook").HasColumnName("idbook");
                        j.IndexerProperty<int>("idgenre").HasColumnName("idgenre");
                    });

            entity.HasMany(d => d.idcountries).WithMany(p => p.idbooks)
                .UsingEntity<Dictionary<string, object>>(
                    "book_country",
                    r => r.HasOne<Country>().WithMany()
                        .HasForeignKey("idcountry")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_country_idcountry_fkey"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("idbook")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("book_country_idbook_fkey"),
                    j =>
                    {
                        j.HasKey("idbook", "idcountry").HasName("book_country_pkey");
                        j.ToTable("book_country");
                        j.IndexerProperty<int>("idbook").HasColumnName("idbook");
                        j.IndexerProperty<int>("idcountry").HasColumnName("idcountry");
                    });
        }
    }
}
