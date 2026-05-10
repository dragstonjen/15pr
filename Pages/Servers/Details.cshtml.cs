using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Servers
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _db;
        public GameServer Server { get; set; }

        public DetailsModel(AppDbContext db) => _db = db;

        public IActionResult OnGet(int id)
        {
            Server = _db.GameServers.Find(id);
            if (Server == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}