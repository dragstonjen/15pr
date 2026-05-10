using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Pages.Servers
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;

        [BindProperty]
        public CreateServerDto Input { get; set; }

        public CreateModel(AppDbContext db) => _db = db;

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page(); 
            }

            var server = new GameServer { Name = Input.Name, IpAddress = Input.IpAddress };
            _db.GameServers.Add(server);
            _db.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}