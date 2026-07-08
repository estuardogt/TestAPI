using TelusAPI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var data = new Data();       
var quotes = data.Quotes;

// Get all quotes
app.MapGet("api/quotes", () => Results.Ok(quotes));

// Get quote by ID
app.MapGet("api/quotes/{id}", (int id) =>
{
    var quote = quotes.FirstOrDefault(q => q.Id == id);
    if (quote == null)
        return Results.NotFound();

    return Results.Ok(quote); // 
});

// Get quote by author
app.MapGet("api/quotes/author/{author}", (string author) =>
{
    var quote = quotes.FirstOrDefault(q => q.Author == author);
    if (quote == null)
        return Results.NotFound();

    return Results.Ok(quote);
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();