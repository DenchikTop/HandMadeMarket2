using HandMadeMarket.Models;
using HandMadeMarket.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HandMadeMarket.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public HomeController(IProductService productService, ICartService cartService,
                             IUserService userService)
        {
            _productService = productService;
            _cartService = cartService;
            _userService = userService;
        }

        public IActionResult Index(string category = "all", string sortBy = "default")
        {
            var products = _productService.GetAllProducts();

            if (category != "all")
            {
                products = products.Where(p => p.Category == category).ToList();
            }

            products = _productService.SortProducts(products, sortBy);

            ViewBag.Categories = new List<string>
            {
                "all", "ceramics", "clothing", "wood", "candles", "jewelry", "toys"
            };

            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSort = sortBy;

            return View(products);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Необходимо авторизоваться";
                return RedirectToAction("Login", "Account");
            }

            var user = await _userService.GetUserByIdAsync(userId);
            return View(user);
        }

        // Остальные методы остаются без изменений...
        public IActionResult Masters() => View();
        public IActionResult Buyers() => View();
        public IActionResult Contacts() => View();
        public IActionResult Cart() => View(_cartService.GetCart(HttpContext.Session));

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            _cartService.AddToCart(HttpContext.Session, productId, quantity);
            TempData["Message"] = "Товар добавлен в корзину!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            _cartService.RemoveFromCart(HttpContext.Session, productId);
            return RedirectToAction("Cart");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.Session.Id });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
