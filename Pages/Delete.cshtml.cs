using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DeleteModel : PageModel
{
    // Connection
    private readonly AppDbContext _context;
    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
        public Orders Order { get; set; }
  

        public void OnGet(int id)
        {
            Order = _context.Orderstbl.Find(id);
        }

        public IActionResult OnPost()
        {

            _context.Orderstbl.Remove(Order);
            _context.SaveChanges();
            return RedirectToPage("Index");

        }
        }