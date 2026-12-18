using Dapper;
using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DbConnectionFactory>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("Frontend");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GET: Semua buku
app.MapGet("/api/books", async (DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();
    const string sql = """
        SELECT Id, ISBN, Title, Author, Publisher,
               PublishedYear, Category, Stock,
               CreatedAt, UpdatedAt
        FROM dbo.Books
        ORDER BY Id DESC
        """;

    var books = await connection.QueryAsync<Book>(sql);
    return Results.Ok(books);
});

// GET: Buku berdasarkan Id
app.MapGet("/api/books/{id:int}", async (int id, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();
    const string sql = """
        SELECT Id, ISBN, Title, Author, Publisher,
               PublishedYear, Category, Stock,
               CreatedAt, UpdatedAt
        FROM dbo.Books
        WHERE Id = @Id
        """;

    var book = await connection.QuerySingleOrDefaultAsync<Book>(sql, new { Id = id });
    return book is null
        ? Results.NotFound(new { message = "Book not found." })
        : Results.Ok(book);
});

// POST: Tambah buku
app.MapPost("/api/books", async (Book book, DbConnectionFactory factory) =>
{
    if (string.IsNullOrWhiteSpace(book.ISBN) ||
        string.IsNullOrWhiteSpace(book.Title) ||
        string.IsNullOrWhiteSpace(book.Author) ||
        string.IsNullOrWhiteSpace(book.Category) ||
        book.Stock < 0)
    {
        return Results.BadRequest(new { message = "Please check the required fields." });
    }

    using var connection = factory.CreateConnection();
    const string sql = """
        INSERT INTO dbo.Books
            (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
        OUTPUT INSERTED.Id
        VALUES
            (@ISBN, @Title, @Author, @Publisher, @PublishedYear, @Category, @Stock)
        """;

    try
    {
        var id = await connection.ExecuteScalarAsync<int>(sql, book);
        return Results.Created($"/api/books/{id}", new { id });
    }
    catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
    {
        return Results.Conflict(new { message = "ISBN already exists." });
    }
});

// PUT: Ubah buku
app.MapPut("/api/books/{id:int}", async (int id, Book book, DbConnectionFactory factory) =>
{
    if (string.IsNullOrWhiteSpace(book.ISBN) ||
        string.IsNullOrWhiteSpace(book.Title) ||
        string.IsNullOrWhiteSpace(book.Author) ||
        string.IsNullOrWhiteSpace(book.Category) ||
        book.Stock < 0)
    {
        return Results.BadRequest(new { message = "Please check the required fields." });
    }

    using var connection = factory.CreateConnection();
    const string sql = """
        UPDATE dbo.Books
        SET ISBN = @ISBN,
            Title = @Title,
            Author = @Author,
            Publisher = @Publisher,
            PublishedYear = @PublishedYear,
            Category = @Category,
            Stock = @Stock,
            UpdatedAt = SYSDATETIME()
        WHERE Id = @Id
        """;

    try
    {
        var affected = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            book.ISBN,
            book.Title,
            book.Author,
            book.Publisher,
            book.PublishedYear,
            book.Category,
            book.Stock
        });

        return affected == 0
            ? Results.NotFound(new { message = "Book not found." })
            : Results.NoContent();
    }
    catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
    {
        return Results.Conflict(new { message = "ISBN already exists." });
    }
});

// DELETE: Hapus buku
app.MapDelete("/api/books/{id:int}", async (int id, DbConnectionFactory factory) =>
{
    using var connection = factory.CreateConnection();
    var affected = await connection.ExecuteAsync(
        "DELETE FROM dbo.Books WHERE Id = @Id",
        new { Id = id });

    return affected == 0
        ? Results.NotFound(new { message = "Book not found." })
        : Results.NoContent();
});

// Health check
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
