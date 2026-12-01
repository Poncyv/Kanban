using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Tests;

public abstract class DatabaseTestBase
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=kanban_test;Username=postgres;Password=dev";

    protected static KanbanDbContext CreateKanbanDbContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        
        return new KanbanDbContext(options);
    }
}