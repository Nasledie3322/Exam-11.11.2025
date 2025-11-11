using System.Data.Common;
using Dapper;
using Npgsql;
using WebApplication4.Domain;
using WebApplication4.Infrastructure;

namespace DefaultNamespace;

public class BookService : IBookService
{
    DbContext _conn;
    public BookService()
    {
        _conn = new DbContext();
    }
    public async Task<int> AddBookAsync(Book book)
    {
        using var conn = _conn.GetConnect();
        string query = "insert into book(Title,PublishedYear,Genre, AuthorId) values(@Title,@PublishedYear,@Genre,@AuthorId)";
        var result = await conn.ExecuteAsync(query, new { book.Title, book.PublishedYear, book.Genre, book.AuthorId });
        return result;
    }

    public async Task<int> DeleteBookAsync(int id)
    {
        using var conn = _conn.GetConnect();
        string query = "delete from book where id = @id";
        var result = await conn.ExecuteAsync(query, new { id});
        return result;    }

    public async Task<List<Book>> GetBookAsync()
    {
        using var conn = _conn.GetConnect();
        string query = "select * from book ";
        var result = (await conn.QueryAsync<Book>(query)).ToList();
        return result;
    }

    public async Task<Author> GetBookByIdAsync(int id)
    {
        using var conn = _conn.GetConnect();
        string query = "select * from book where id = @id";
        var result = (await conn.QueryFirstOrDefaultAsync<Book>(query,new{id}));
        return result;
    }

    public async Task<int> UpdateBookAsync(Book book)
    {
        using var conn = _conn.GetConnect();
        string query = "update book set title = @title,publishedyear = @publishedyear,genre = @genre, publishedyear = @publishedyear where id = @id";
        var result = await conn.ExecuteAsync(query, new { book.Title, book.Genre, book.PublishedYear, book.Id });
        return result;
    }
}