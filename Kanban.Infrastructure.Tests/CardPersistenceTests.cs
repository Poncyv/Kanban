using Kanban.Domain;

namespace Kanban.Infrastructure.Tests;

public class CardPersistenceTests : DatabaseTestBase
{
    [Fact]
    public void A_saved_card_can_be_read_back_with_the_same_title()
    {
        var card = new Card("A");

        using (var context = CreateKanbanDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            context.Cards.Add(card);
            context.SaveChanges();
        }

        using (var context = CreateKanbanDbContext())
        {
            Assert.Equal("A", context.Cards.Single(c => c.Id == card.Id).Title);
        }
    }
}