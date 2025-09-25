// Pages/Products.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPageExcerise2.Models;

public class ProductsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public List<Product> Products { get; set; } = new List<Product>();

    [BindProperty(SupportsGet = true)]
    public string SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Category { get; set; }

    public ProductsModel(ShopEasyContext context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        IQueryable<Product> query = _context.Products;

        if (!string.IsNullOrEmpty(SearchTerm))
        {
            query = query.Where(p => p.Name.Contains(SearchTerm) ||
                             p.Description.Contains(SearchTerm));
        }

        if (!string.IsNullOrEmpty(Category))
        {
            query = query.Where(p => p.Category == Category);
        }

        Products = await query.ToListAsync();
    }
}