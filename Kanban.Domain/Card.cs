namespace Kanban.Domain;

public class Card
{
    private readonly List<Card> _blockers = new();
    
    public string Title { get; }
    public bool IsDone { get; private set; }
    public bool IsBlocked => _blockers.Any(x => !x.IsDone);
    
    public Card(string title) => Title = title;
    
    public void MarkAsDone() => IsDone = true;

    public void BlockedBy(Card blocker)
    {
        if (blocker == this)
            throw new InvalidOperationException("Cannot block itself");
            
        if (blocker._blockers.Contains(this))
            throw new InvalidOperationException("Card is already blocked");
        
        _blockers.Add(blocker);
    }
}