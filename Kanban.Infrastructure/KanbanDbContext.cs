using Kanban.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure;

public class KanbanDbContext : DbContext
{
    public KanbanDbContext(DbContextOptions<KanbanDbContext> options) : base(options)
    {}

    public DbSet<Card> Cards => Set<Card>();
}