using Inventory.Core.Entities.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Data.Configurations.LIBROS.LITERATURE
{
    public class novelConfiguration : IEntityTypeConfiguration<Novel>
    {
        public void Configure(EntityTypeBuilder<Novel> entity)
        {
            entity.HasKey(e => e.Idnovel).HasName("novel_pkey");

            entity.ToTable("novel");

            entity.Property(e => e.Idnovel)
                .HasColumnName("idnovel")
                .UseIdentityAlwaysColumn();

            entity.Property(e => e.Idbook)
                .HasColumnName("idbook");

            entity.HasIndex(e => e.Idbook)
                .IsUnique();

            entity.Property(e => e.Isbn)
                .HasColumnName("isbn");

            entity.HasIndex(e => e.Isbn)
                .IsUnique();

            entity.Property(e => e.PublicationYear)
                .HasColumnName("publication_year");

            entity.Property(e => e.Pages)
                .HasColumnName("pages");

            entity.Property(e => e.Edition)
                .HasColumnName("edition");

            entity.Property(e => e.Language)
                .HasColumnName("language");

            entity.Property(e => e.Idpublisher)
                .HasColumnName("idpublisher");

            entity.HasOne(d => d.BookNavigation)
                .WithOne(p => p.Novel)
                .HasForeignKey<Novel>(d => d.Idbook)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("novel_idbook_fkey");

            entity.HasOne(d => d.PublisherNavigation)
                .WithMany(p => p.Novels)
                .HasForeignKey(d => d.Idpublisher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("novel_idpublisher_fkey");
        }
    }
}
