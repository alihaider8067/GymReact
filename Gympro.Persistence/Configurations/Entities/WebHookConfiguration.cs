using GymPro.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gympro.Persistence.Configurations.Entities;

public class WebHookConfiguration : IEntityTypeConfiguration<WebhookEvent>
{
    public void Configure(EntityTypeBuilder<WebhookEvent> builder)
    {
        builder.ToTable("WebhookEvents");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.EventId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.Payload);   

        builder.HasIndex(w => w.EventId).IsUnique();
    }
}
