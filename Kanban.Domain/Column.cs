namespace Kanban.Domain;

public class Column
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; }

    private readonly List<Card> _cards = new();
    public IReadOnlyList<Card> Cards => _cards;

    public Column(string title) => Title = title;
    
    public void Add(Card card) => _cards.Add(card);
    public void Remove(Card card) => _cards.Remove(card);
}