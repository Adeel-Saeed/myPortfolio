using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Data;
using PortfolioApp.Models;

namespace PortfolioApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolioContext _context;

        public HomeController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredProjects = await _context.Projects
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.CreatedAt)
                .Take(2)
                .ToListAsync();

            var skills = await _context.Skills
                .OrderBy(s => s.SortOrder)
                .ToListAsync();

            ViewBag.FeaturedProjects = featuredProjects;
            ViewBag.Skills = skills;
            return View();
        }

        public async Task<IActionResult> About()
        {
            var skills = await _context.Skills.OrderBy(s => s.SortOrder).ToListAsync();
            ViewBag.Skills = skills;
            return View();
        }

        public async Task<IActionResult> Skills()
        {
            var skills = await _context.Skills.OrderBy(s => s.SortOrder).ToListAsync();
            var grouped = skills.GroupBy(s => s.Category).ToDictionary(g => g.Key, g => g.ToList());
            return View(grouped);
        }

        public async Task<IActionResult> Projects()
        {
            var projects = await _context.Projects
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(projects);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage message)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(message);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Your message has been sent successfully! I'll get back to you soon.";
                return RedirectToAction("Contact");
            }
            return View(message);
        }

        public IActionResult DownloadResume()
        {
            // In production, return actual resume file
            TempData["Info"] = "Resume download would be triggered here.";
            return RedirectToAction("Index");
        }
    }
}
