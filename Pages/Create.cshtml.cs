using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegisterModel(AppDbContext context) : PageModel
{
    private readonly AppDbContext _context = context;


    [BindProperty]
    public int ID { get; set; }
    [BindProperty]
    public string CustomerName  { get; set; }
    [BindProperty]
    public string ProductName { get; set; }
    [BindProperty]
    public int Quantity { get; set; }
    [BindProperty]
    public decimal Price { get; set; }
    [BindProperty]
    public DateTime OrderDate { get; set; }

    public IActionResult OnPost()
    {
         var OrderedNow = new Orders{
            CustomerName = CustomerName,
            ProductName = ProductName,
            Quantity = Quantity,
            Price = Price,
            OrderDate = OrderDate
        };
        _context.Orderstbl.Add(OrderedNow);
        _context.SaveChanges();
        return RedirectToPage("Index");
      
     
    }
}