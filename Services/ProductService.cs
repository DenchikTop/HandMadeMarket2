using HandMadeMarket.Models;

namespace HandMadeMarket.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products;

        public ProductService()
        {
            // Инициализируем список товаров
            _products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Category = "ceramics",
                    Title = "Ручная керамика",
                    Description = "Уникальная керамика, созданная вручную",
                    Price = 2500,
                    Artist = "Маргия К.",
                    DeliveryTime = "3-5 дней",
                    Rating = 4.8,
                    ReviewsCount = 24,
                    Location = "Москва",
                    ImageUrl = "/images/ceramics1.jpg"
                },
                new Product
                {
                    Id = 2,
                    Category = "clothing",
                    Title = "Вязаный свитер",
                    Description = "Теплый свитер ручной вязки из натуральной шерсти",
                    Price = 4200,
                    Artist = "Анна Б.",
                    DeliveryTime = "2-4 дня",
                    Rating = 4.9,
                    ReviewsCount = 42,
                    Location = "Санкт-Петербург",
                    ImageUrl = "/images/clothing1.jpg"
                },
                new Product
                {
                    Id = 3,
                    Category = "wood",
                    Title = "Деревянная шкатулка",
                    Description = "Изящная шкатулка из дуба с ручной резьбой",
                    Price = 3800,
                    Artist = "Иван Ц.",
                    DeliveryTime = "4-7 дней",
                    Rating = 4.7,
                    ReviewsCount = 18,
                    Location = "Екатеринбург",
                    ImageUrl = "/images/wood1.jpg"
                },
                new Product
                {
                    Id = 4,
                    Category = "candles",
                    Title = "Свечи ручной работы",
                    Description = "Ароматические свечи из соевого воска",
                    Price = 850,
                    Artist = "Елена К.",
                    DeliveryTime = "1-3 дня",
                    Rating = 4.7,
                    ReviewsCount = 16,
                    Location = "Новосибирск",
                    ImageUrl = "/images/candles1.jpg"
                },
                new Product
                {
                    Id = 5,
                    Category = "jewelry",
                    Title = "Серебряное кольцо",
                    Description = "Элегантное кольцо из серебра 925 пробы",
                    Price = 3200,
                    Artist = "Ольга М.",
                    DeliveryTime = "2-5 дней",
                    Rating = 4.9,
                    ReviewsCount = 31,
                    Location = "Казань",
                    ImageUrl = "/images/jewelry1.jpg"
                },
                new Product
                {
                    Id = 6,
                    Category = "toys",
                    Title = "Вязаный мишка",
                    Description = "Мягкая игрушка ручной работы из гипоаллергенной пряжи",
                    Price = 1800,
                    Artist = "Мария П.",
                    DeliveryTime = "3-6 дней",
                    Rating = 4.8,
                    ReviewsCount = 27,
                    Location = "Краснодар",
                    ImageUrl = "/images/toys1.jpg"
                },
                new Product
                {
                    Id = 7,
                    Category = "ceramics",
                    Title = "Чайный набор",
                    Description = "Комплект из 6 чашек и заварочного чайника",
                    Price = 5600,
                    Artist = "Дмитрий С.",
                    DeliveryTime = "5-8 дней",
                    Rating = 4.6,
                    ReviewsCount = 12,
                    Location = "Владивосток",
                    ImageUrl = "/images/ceramics2.jpg"
                },
                new Product
                {
                    Id = 8,
                    Category = "clothing",
                    Title = "Шелковый платок",
                    Description = "Ручная роспись по натуральному шелку",
                    Price = 2900,
                    Artist = "Светлана Л.",
                    DeliveryTime = "2-4 дня",
                    Rating = 4.7,
                    ReviewsCount = 19,
                    Location = "Сочи",
                    ImageUrl = "/images/clothing2.jpg"
                },
                new Product
                {
                    Id = 9,
                    Category = "wood",
                    Title = "Резная рамка для фото",
                    Description = "Дубовая рамка с тонкой ручной резьбой",
                    Price = 2200,
                    Artist = "Алексей В.",
                    DeliveryTime = "3-5 дней",
                    Rating = 4.5,
                    ReviewsCount = 15,
                    Location = "Нижний Новгород",
                    ImageUrl = "/images/wood2.jpg"
                },
                new Product
                {
                    Id = 10,
                    Category = "candles",
                    Title = "Набор ароматических свечей",
                    Description = "3 свечи с разными ароматами: ваниль, лаванда, цитрус",
                    Price = 1200,
                    Artist = "Татьяна Р.",
                    DeliveryTime = "1-2 дня",
                    Rating = 4.8,
                    ReviewsCount = 23,
                    Location = "Ростов-на-Дону",
                    ImageUrl = "/images/candles2.jpg"
                },
                new Product
                {
                    Id = 11,
                    Category = "jewelry",
                    Title = "Кулон из бисера",
                    Description = "Изысканный кулон ручной работы с натуральными камнями",
                    Price = 1800,
                    Artist = "Наталья З.",
                    DeliveryTime = "2-4 дня",
                    Rating = 4.6,
                    ReviewsCount = 14,
                    Location = "Уфа",
                    ImageUrl = "/images/jewelry2.jpg"
                },
                new Product
                {
                    Id = 12,
                    Category = "toys",
                    Title = "Текстильная кукла",
                    Description = "Уникальная кукла ручной работы с детальной проработкой",
                    Price = 3500,
                    Artist = "Екатерина Т.",
                    DeliveryTime = "4-6 дней",
                    Rating = 4.9,
                    ReviewsCount = 28,
                    Location = "Воронеж",
                    ImageUrl = "/images/toys2.jpg"
                }
            };
        }

        public List<Product> GetAllProducts()
        {
            return _products;
        }

        public List<Product> GetProductsByCategory(string category)
        {
            if (category == "all")
                return GetAllProducts();

            return _products.Where(p => p.Category == category).ToList();
        }

        public List<Product> SortProducts(List<Product> products, string sortBy)
        {
            return sortBy switch
            {
                "price-asc" => products.OrderBy(p => p.Price).ToList(),
                "price-desc" => products.OrderByDescending(p => p.Price).ToList(),
                "rating" => products.OrderByDescending(p => p.Rating).ToList(),
                "newest" => products.OrderByDescending(p => p.Id).ToList(),
                _ => products
            };
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}
