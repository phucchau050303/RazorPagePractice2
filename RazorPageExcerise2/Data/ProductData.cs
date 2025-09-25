using RazorPageExcerise2.Models;

namespace RazorPageExcerise2.Data
{
    public static class ProductData
    {
        public static List<Product> GetProducts() => new()
        {
            new Product { Id = 1, Name = "Laptop", Description = "Powerful laptop", Price = 1000, ImageUrl = "https://tanphat.com.vn/media/product/3115_acer_aspire_a514_56p_gray_a8.jpg", Stock = 5 },
            new Product { Id = 2, Name = "Smartphone", Description = "Latest model", Price = 800, ImageUrl = "https://cdn2.cellphones.com.vn/insecure/rs:fill:358:358/q:90/plain/https://cellphones.com.vn/media/catalog/product/i/p/iphone-16-pro.png", Stock = 10 },
            new Product { Id = 3, Name = "Headphones", Description = "Noise cancelling", Price = 150, ImageUrl = "https://images.philips.com/is/image/philipsconsumer/491e2dd5e0d1466f8ee5b0cd010451ae?wid=700&hei=700&$pnglarge$", Stock = 15 },
        };
    }
}
