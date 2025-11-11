using WebApplication4.Domain;

namespace WebApplication4.Infrastructure;

public interface IUserService
{
    public Task<int> AddUserAsync(User user);
    public Task<int> DeleteUserAsync(int id);
    public Task<int> UpdateUserAsync(User user);
    public Task<User> GetUserAsync(int id);
    public Task<List<User>> GetUserAsync();
}