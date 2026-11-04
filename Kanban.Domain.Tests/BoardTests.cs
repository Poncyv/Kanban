namespace Kanban.Domain.Tests;

public class BoardTests
{
    [Fact]
    public void Card_added_to_the_board_comes_in_first_column()
    {
        var board = new Board("Board", new [] { "Backlog", "Todo", "In Progress", "Done" });
        var card = new Card("A");

        board.AddCard(card);

        Assert.Contains(card, board.Columns[0].Cards);
    }

    [Fact]
    public void Cannot_add_a_card_to_empty_board()
    {
        var board = new Board("Board", Array.Empty<string>());
        
        Assert.Throws<InvalidOperationException>(() => board.AddCard(new Card("A")));
    }
}