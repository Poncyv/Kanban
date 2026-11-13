using Kanban.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure;

public class KanbanDbContext : DbContext
{
    public KanbanDbContext(DbContextOptions<KanbanDbContext> options) : base(options)
    {}

    public DbSet<Board> Boards => Set<Board>();
    public DbSet<Card> Cards => Set<Card>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Board>()
            .HasMany(b => b.Columns)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Board>()
            .Navigation(b => b.Columns)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<Column>()
            .HasMany(c => c.Cards)
            .WithOne();
        
        modelBuilder.Entity<Column>()
            .Navigation(c => c.Cards)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
            
        modelBuilder.Entity<Card>()
            .HasMany<Card>("_blockers")
            .WithMany()
            .UsingEntity(j => j.ToTable("CardBlockers"));
    }
}