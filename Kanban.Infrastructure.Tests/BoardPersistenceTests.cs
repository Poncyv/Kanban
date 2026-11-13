using Kanban.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Tests;

public class BoardPersistenceTests : DatabaseTestBase
{
    [Fact]
    public void A_saved_board_keeps_its_columns_in_order_with_their_cards()
    {
        var board = new Board("Board", new[] {"Todo", "In Progress", "Done"});
        var a = new Card("A");
        
        board.AddCard(a);

        using (var context = CreateKanbanDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            context.Boards.Add(board);
            context.SaveChanges();
        }

        using (var context = CreateKanbanDbContext())
        {
            var loaded = context.Boards
                .Include(b => b.Columns.OrderBy(c => c.Position))
                .ThenInclude(c => c.Cards)
                .Single(b => b.Id == board.Id);
            
            Assert.Equal(new[] {"Todo", "In Progress", "Done"}, loaded.Columns.Select(c => c.Title));
            Assert.Contains(loaded.Columns[0].Cards, c => c.Title == "A");
        }
    }
}