using Kanban.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure;

public class KanbanDbContext : DbContext
{
    public KanbanDbContext(DbContextOptions<KanbanDbContext> options) : base(options)
    {}

    public DbSet<Card> Cards => Set<Card>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>()
            .HasMany<Card>("_blockers")
            .WithMany()
            .UsingEntity(j => j.ToTable("CardBlockers"));
    }
}