using WebApplication4.Domain;

namespace WebApplication4.Infrastructure;

public interface IBookService
{
    public Task<int> AddBookAsync(Book book);
    public Task<int> DeleteBookAsync(int id);
    public Task<int> UpdateBookAsync(Book book);
    public Task<Book> GetBookAsync(int id);
    public Task<List<Book>> GetBookAsync();
}