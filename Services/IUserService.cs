using HandMadeMarket.Models;

namespace HandMadeMarket.Services
{
    public interface IUserService
    {
        Task<User?> LoginAsync(string email, string password);
        Task<User?> RegisterAsync(RegisterModel model);
        Task<User?> GetUserByIdAsync(string userId);
        Task<bool> UpdateUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> SaveUsersAsync();
        Task<bool> AddOrderAsync(string userId, Cart cart); // Изменил сигнатуру
    }
}