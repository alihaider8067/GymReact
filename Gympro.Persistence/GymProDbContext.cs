using GymPro.Domain;
using Microsoft.EntityFrameworkCore;

namespace Gympro.Persistence;

public class GymProDbContext : DbContext  
{
    public GymProDbContext(DbContextOptions<GymProDbContext> options) : base(options) { }

    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Membership> Membership => Set<Membership>();
    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
        => builder.ApplyConfigurationsFromAssembly(typeof(GymProDbContext).Assembly);
}