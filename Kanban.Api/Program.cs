using Kanban.Domain;
using Kanban.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<KanbanDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("KanbanConnection")));
builder.Services.AddScoped<BoardRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/boards", (BoardRepository repository) =>
{
    var board = new Board("Mon Board", new[] { "Backlog", "Todo", "In Progress", "Done" });

    repository.Save(board);

    return Results.Created($"/boards/{board.Id}", new { board.Id });
});
    
app.UseHttpsRedirection();

app.Run();