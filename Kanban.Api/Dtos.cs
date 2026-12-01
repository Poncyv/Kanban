namespace Kanban.Api;

public class Dtos
{
    
}

public record BoardDto(Guid Id, string Title, List<ColumnDto> Columns);
public record ColumnDto(string Title, List<CardDto> Cards);
public record CardDto(Guid Id, string Title, bool IsDone, bool Isblocked);
public record CreateCardRequest(string Title);
public record MoveCardRequest(string Destination);
public record AddBlockerRequest(Guid BlockerId);