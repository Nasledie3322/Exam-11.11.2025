using WebApplication4.Domain;

namespace WebApplication4.Infrastructure;

public interface IBookLoanService
{
    public Task<int> AddBookLoanAsync(BookLoan bookloan);
    public Task<int> DeleteBookLoanAsync(int id);
    public Task<int> UpdateBookLoanAsync(BookLoan bookloan);
    public Task<BookLoan> GetBookLoanAsync(int id);
    public Task<List<BookLoan>> GetBookLoanAsync();
}