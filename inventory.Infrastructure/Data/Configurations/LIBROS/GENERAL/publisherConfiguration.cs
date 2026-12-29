using Inventory.Core.Entities.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Data.Configurations.LIBROS.GENERAL
{
    public class publisherConfiguration : IEntityTypeConfiguration<Publisher>
    {
        public void Configure(EntityTypeBuilder<Publisher> entity)
        {
            entity.HasKey(e => e.Idpublisher).HasName("publisher_pkey");

            entity.ToTable("publisher");

            entity.Property(e => e.Idpublisher)
                .HasColumnName("idpublisher")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.PublisherName)
                .HasColumnName("publishername");
        }
    }
}
