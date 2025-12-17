using HandMadeMarket.Models;
using HandMadeMarket.Services;
using Microsoft.AspNetCore.Mvc;

namespace HandMadeMarket.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICartService _cartService;

        public AccountController(IUserService userService, ICartService cartService)
        {
            _userService = userService;
            _cartService = cartService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            var user = await _userService.LoginAsync(model.Email, model.Password);
            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                TempData["Success"] = $"Добро пожаловать, {user.Username}!";
                return RedirectToAction("Profile", "Home");
            }

            TempData["Error"] = "Неверный email или пароль";
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                TempData["Error"] = "Пароли не совпадают";
                return View(model);
            }

            var user = await _userService.RegisterAsync(model);
            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                TempData["Success"] = $"Регистрация успешна! Добро пожаловать, {user.Username}!";
                return RedirectToAction("Profile", "Home");
            }

            TempData["Error"] = "Пользователь с таким email уже существует";
            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Вы успешно вышли из системы";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderFromCart()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Необходимо авторизоваться";
                return RedirectToAction("Login");
            }

            var cart = _cartService.GetCart(HttpContext.Session);
            if (!cart.Items.Any())
            {
                TempData["Error"] = "Корзина пуста";
                return RedirectToAction("Cart", "Home");
            }

            // Передаем корзину напрямую
            await _userService.AddOrderAsync(userId, cart);
            _cartService.ClearCart(HttpContext.Session);

            TempData["Success"] = $"Заказ успешно оформлен!";
            return RedirectToAction("Profile", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(User user)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var existingUser = await _userService.GetUserByIdAsync(userId);
            if (existingUser != null)
            {
                existingUser.FullName = user.FullName;
                existingUser.Phone = user.Phone;
                existingUser.Address = user.Address;
                await _userService.UpdateUserAsync(existingUser);
                TempData["Success"] = "Профиль обновлен!";
            }

            return RedirectToAction("Profile", "Home");
        }
    }
}
