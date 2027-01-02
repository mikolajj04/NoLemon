using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace NoLemon.Api.Modules.Vehicles;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{ 
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Vin).IsRequired().HasMaxLength(17);
        builder.HasIndex(v => v.Vin).IsUnique();
        builder.Property(v => v.Make).IsRequired().HasMaxLength(60);
        builder.Property(v => v.Model).IsRequired().HasMaxLength(60);
        builder.Property(v => v.OwnerName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(v => v.Engine).HasMaxLength(80);
        builder.HasIndex(v => v.OwnerUserId);
        builder.HasOne(v => v.OwnerUser).WithMany().HasForeignKey(v => v.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
      
    }
}

