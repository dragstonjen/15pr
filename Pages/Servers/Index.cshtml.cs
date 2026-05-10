using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Servers
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public List<GameServer> Servers { get; set; } = new();

        public IndexModel(AppDbContext db) => _db = db;

        public void OnGet()
        {
            Servers = _db.GameServers.ToList();
        }
    }
}