using HandMadeMarket.Models;
using System.Text.Json;

namespace HandMadeMarket.Services
{
    public class UserService : IUserService
    {
        private readonly string _dataFilePath = "Data/users.json";
        private List<User> _users = new List<User>();

        public UserService()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (File.Exists(_dataFilePath))
            {
                var json = File.ReadAllText(_dataFilePath);
                _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            else
            {
                _users = new List<User>();
                SaveUsersAsync().Wait();
            }
        }

        public async Task<bool> SaveUsersAsync()
        {
            try
            {
                var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_dataFilePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email == email && u.Password == password);
            return await Task.FromResult(user);
        }

        public async Task<User?> RegisterAsync(RegisterModel model)
        {
            if (_users.Any(u => u.Email == model.Email))
            {
                return null;
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password,
                FullName = model.FullName,
                Phone = model.Phone,
                Address = model.Address
            };

            _users.Add(user);
            await SaveUsersAsync();
            return user;
        }

        public async Task<User?> GetUserByIdAsync(string userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            return await Task.FromResult(user);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                existingUser.FullName = user.FullName;
                existingUser.Phone = user.Phone;
                existingUser.Address = user.Address;
                await SaveUsersAsync();
                return true;
            }
            return false;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await Task.FromResult(_users);
        }

        public async Task<bool> AddOrderAsync(string userId, Cart cart)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                var order = new UserOrder
                {
                    TotalAmount = cart.TotalPrice,
                    Items = cart.Items.Select(item => new UserOrderItem // Преобразуем CartItem в UserOrderItem
                    {
                        ProductName = item.Product?.Title ?? "Товар",
                        Quantity = item.Quantity,
                        Price = item.Product?.Price ?? 0
                    }).ToList()
                };

                user.Orders.Add(order);
                await SaveUsersAsync();
                return true;
            }
            return false;
        }
    }
}