
using Microsoft.EntityFrameworkCore;
using GymPro.Domain;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gympro.Persistence.Configurations.Entities;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.DurationDays)
            .IsRequired();

        
        builder.HasMany(p => p.Memberships)
            .WithOne(m => m.Plan)
            .HasForeignKey(m => m.PlanId)
            .OnDelete(DeleteBehavior.Restrict);   
    }


}
