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
    
    
}