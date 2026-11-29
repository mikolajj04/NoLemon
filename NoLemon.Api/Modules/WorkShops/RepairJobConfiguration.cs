using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoLemon.Api.Modules.WorkShops;

namespace NoLemon.Api.Modules.Workshops;

public class RepairJobConfiguration : IEntityTypeConfiguration<RepairJob>
{
    public void Configure(EntityTypeBuilder<RepairJob> builder)
    {
        builder.ToTable("repair_jobs");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(j => j.Description)
            .HasMaxLength(2000);

        builder.Property(j => j.EstimatedCost)
            .HasPrecision(10, 2);

        builder.HasOne(j => j.Workshop)
            .WithMany(w => w.RepairJobs)
            .HasForeignKey(j => j.WorkshopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(j => j.Vehicle)
            .WithMany()
            .HasForeignKey(j => j.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}