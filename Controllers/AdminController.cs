using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Data;
using PortfolioApp.Models;
using System.Security.Claims;

namespace PortfolioApp.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly PortfolioContext _context;

        public AdminController(PortfolioContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Dashboard");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user != null && BCryptNet.Verify(password, user.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, "Admin")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.ProjectCount = await _context.Projects.CountAsync();
            ViewBag.SkillCount = await _context.Skills.CountAsync();
            ViewBag.MessageCount = await _context.ContactMessages.CountAsync();
            ViewBag.UnreadCount = await _context.ContactMessages.CountAsync(m => !m.IsRead);
            ViewBag.RecentMessages = await _context.ContactMessages
                .OrderByDescending(m => m.SentAt).Take(5).ToListAsync();
            return View();
        }

        // === PROJECTS CRUD ===
        public async Task<IActionResult> Projects()
        {
            var projects = await _context.Projects.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(projects);
        }

        public IActionResult CreateProject() => View(new Project());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject(Project project)
        {
            if (ModelState.IsValid)
            {
                project.CreatedAt = DateTime.Now;
                _context.Projects.Add(project);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Project created successfully!";
                return RedirectToAction("Projects");
            }
            return View(project);
        }

        public async Task<IActionResult> EditProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProject(Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Projects.Update(project);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Project updated successfully!";
                return RedirectToAction("Projects");
            }
            return View(project);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Project deleted.";
            }
            return RedirectToAction("Projects");
        }

        // === SKILLS CRUD ===
        public async Task<IActionResult> Skills()
        {
            var skills = await _context.Skills.OrderBy(s => s.SortOrder).ToListAsync();
            return View(skills);
        }

        public IActionResult CreateSkill() => View(new Skill());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSkill(Skill skill)
        {
            if (ModelState.IsValid)
            {
                _context.Skills.Add(skill);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Skill added successfully!";
                return RedirectToAction("Skills");
            }
            return View(skill);
        }

        public async Task<IActionResult> EditSkill(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSkill(Skill skill)
        {
            if (ModelState.IsValid)
            {
                _context.Skills.Update(skill);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Skill updated!";
                return RedirectToAction("Skills");
            }
            return View(skill);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Skills");
        }

        // === MESSAGES ===
        public async Task<IActionResult> Messages()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.SentAt).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> ViewMessage(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg == null) return NotFound();
            msg.IsRead = true;
            await _context.SaveChangesAsync();
            return View(msg);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                _context.ContactMessages.Remove(msg);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Messages");
        }
    }
}
