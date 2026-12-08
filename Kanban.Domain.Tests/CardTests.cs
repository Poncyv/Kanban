namespace Kanban.Domain.Tests;

public class CardTests
{
    [Fact]
    public void Card_is_blocked_when_it_has_a_blocker()
    {
        var a = new Card("A");
        var b = new Card("B");

        b.BlockedBy(a);
        
        Assert.True(b.IsBlocked);
    }

    [Fact]
    public void Card_is_not_blocked_when_its_blocker_is_done()
    {
        var a = new Card("A");
        var b = new Card("B");
        
        b.BlockedBy(a);

        a.MarkAsDone();
        
        Assert.False(b.IsBlocked);
    }

    [Fact]
    public void Blocking_creates_a_cycle_throws()
    {
        var a = new Card("A");
        var b = new Card("B");
        
        b.BlockedBy(a);
        
        Assert.Throws<InvalidOperationException>(() => a.BlockedBy(b));
    }

    [Fact]
    public void Card_cannot_block_itself()
    {
        var a = new Card("A");
        
        Assert.Throws<InvalidOperationException>(() => a.BlockedBy(a));
    }
    
    [Fact]
    public void Card_cannot_create_an_indirect_cycle()
    {
        var a = new Card("A");
        var b = new Card("B");
        var c = new Card("C");
        var d = new Card("D");
        
        b.BlockedBy(a);
        c.BlockedBy(b);
        d.BlockedBy(c);
        
        Assert.Throws<InvalidOperationException>(() => a.BlockedBy(d));
    }

    [Fact]
    public void Card_cannot_be_blocked_twice_by_the_same_card()
    {
        var a = new Card("A");
        var b = new Card("B");
        
        b.BlockedBy(a);
        
        Assert.Throws<InvalidOperationException>(() => b.BlockedBy(a));
    }

    [Fact]
    public void A_blocker_is_listed_in_the_blockers_of_the_card()
    {
        var a = new Card("A");
        var b = new Card("B");
        
        b.BlockedBy(a);
        
        Assert.Contains(a, b.Blockers);
    }

    [Fact]
    public void A_card_cannot_have_an_empty_title()
    {
        Assert.Throws<ArgumentException>(() => new Card(""));
    }
}