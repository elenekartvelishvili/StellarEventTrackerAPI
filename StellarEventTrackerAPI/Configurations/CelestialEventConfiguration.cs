using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StellarEventTrackerAPI.Models;

namespace StellarEventTrackerAPI.Configurations
{
    public class CelestialEventConfiguration : IEntityTypeConfiguration<CelestialEvent>
    {
        public void Configure(EntityTypeBuilder<CelestialEvent> builder)
        {
            builder.HasKey(x => x.id);

            builder.ToTable("CelestialEvents");

            builder.Property(x => x.Title)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.EventDate)
                .IsRequired();

           
            builder.Property(x => x.UserId)
                .IsRequired();
        }
    }
}
