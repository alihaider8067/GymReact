using GymPro.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gympro.Persistence.Configurations.Entities;

public class MembershipsConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("Memberships");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.StartDate);
        builder.Property(m => m.EndDate);

       

        builder.HasMany(m => m.Payments)
            .WithOne(p => p.Membership)
            .HasForeignKey(p => p.MembershipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.UserId)
                   .HasFilter("[Status] = 'Active'")
                   .IsUnique();
    }


}
