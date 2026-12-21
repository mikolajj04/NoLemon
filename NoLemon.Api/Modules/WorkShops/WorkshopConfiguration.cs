using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NoLemon.Api.Modules.Workshops;

public class WorkshopConfiguration : IEntityTypeConfiguration<Workshop>
{
    public void Configure(EntityTypeBuilder<Workshop> builder)
    {
        builder.ToTable("workshops");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Name).IsRequired().HasMaxLength(120);
        builder.HasIndex(w => new { w.Name, w.City, w.Address }).IsUnique();
        builder.Property(w => w.City).IsRequired().HasMaxLength(80);
        builder.HasIndex(w => w.City);
        builder.Property(w => w.Address).IsRequired().HasMaxLength(200);
        builder.Property(w => w.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.HasIndex(w => w.OwnerUserId);
        builder.HasOne(w => w.OwnerUser)
            .WithMany()
            .HasForeignKey(w => w.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
