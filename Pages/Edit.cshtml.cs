using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditModel : PageModel
{
    // Connection
    private readonly AppDbContext _context;
    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
        public Orders Order {get;set;}


        public void OnGet(int id)
        {
            Order = _context.Orderstbl.Find(id);
        }

        public IActionResult OnPost()
        {

            _context.Orderstbl.Update(Order);
            _context.SaveChanges();
            return RedirectToPage("Index");
        }
}