using Kanban.Domain;
using Microsoft.EntityFrameworkCore;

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

    [Fact]
    public void A_saved_card_with_blockers_can_get_back_his_blockers_after_reading()
    {
        var a = new Card("A");
        var b = new Card("B");
        
        b.BlockedBy(a);
        
        using (var context = CreateKanbanDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            context.Cards.Add(a);
            context.Cards.Add(b);
            context.SaveChanges();
        }

        using (var context = CreateKanbanDbContext())
        {
            var loadedCard = context.Cards.Include("_blockers").Single(c => c.Id == b.Id);
            
            Assert.True(loadedCard.IsBlocked);
        }
    }
}