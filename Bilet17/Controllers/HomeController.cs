using System.Diagnostics;
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController (AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Worker> workers = await _context.workers.Include(w=> w.Designation).ToListAsync();
            return View(workers);
        }
    }
}
