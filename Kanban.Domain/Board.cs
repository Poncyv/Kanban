namespace Kanban.Domain;

public class Board
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; }

    private readonly List<Column> _columns = new();
    public IReadOnlyList<Column> Columns => _columns;
    
    private bool HasColumns =>  _columns.Count > 0;
    public Board(string title, string[] columns)
    {
        Title = title;

        foreach (var column in columns)
        {
            _columns.Add(new Column(column));
        }
    }
    
    public void AddCard(Card card)
    {
        if (!HasColumns)
            throw new InvalidOperationException("Cannot add a card to an empty board");
        
        _columns[0].Add(card);
    }

    public void MoveCard(Card card, string destination)
    {
        if (card.IsBlocked && destination == "In Progress")
            throw new InvalidOperationException("Cannot move a card who has blockers");
        
        var sourceColumn = ColumnOf(card);
        var destinationColumn = _columns.SingleOrDefault(c => c.Title == destination) ?? throw new InvalidOperationException($"Column '{destination}' not found");

        sourceColumn.Remove(card);
        destinationColumn.Add(card);
        
        if (sourceColumn == _columns.Last())
            card.Reopen();

        if (destinationColumn == _columns.Last())
            card.MarkAsDone();
    }

    public void RemoveCard(Card card)
    {
        ColumnOf(card).Remove(card);

        foreach (var c in _columns.SelectMany(c => c.Cards))
            c.RemoveBlocker(card);
    }

    public Column ColumnOf(Card card) =>
        _columns.Single(c => c.Cards.Contains(card));
}