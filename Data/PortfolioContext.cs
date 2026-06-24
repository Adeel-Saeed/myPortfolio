using Microsoft.EntityFrameworkCore;
using PortfolioApp.Models;

namespace PortfolioApp.Data
{
    public class PortfolioContext : DbContext
    {
        public PortfolioContext(DbContextOptions<PortfolioContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Skills
            modelBuilder.Entity<Skill>().HasData(
                new Skill { Id = 1, Name = "C#", Category = "Languages", ProficiencyLevel = 90, IconClass = "devicon-csharp-plain", SortOrder = 1 },
                new Skill { Id = 2, Name = "JavaScript", Category = "Languages", ProficiencyLevel = 80, IconClass = "devicon-javascript-plain", SortOrder = 2 },
                new Skill { Id = 3, Name = "ASP.NET Core MVC", Category = "Frameworks", ProficiencyLevel = 88, IconClass = "devicon-dotnetcore-plain", SortOrder = 3 },
                new Skill { Id = 4, Name = "ASP.NET MVC", Category = "Frameworks", ProficiencyLevel = 85, IconClass = "devicon-dot-net-plain", SortOrder = 4 },
                new Skill { Id = 5, Name = "Bootstrap 5", Category = "Frameworks", ProficiencyLevel = 85, IconClass = "devicon-bootstrap-plain", SortOrder = 5 },
                new Skill { Id = 6, Name = "Entity Framework", Category = "Frameworks", ProficiencyLevel = 82, IconClass = "devicon-dotnetcore-plain", SortOrder = 6 },
                new Skill { Id = 7, Name = "SQL Server", Category = "Databases", ProficiencyLevel = 78, IconClass = "devicon-microsoftsqlserver-plain", SortOrder = 7 },
                new Skill { Id = 8, Name = "Visual Studio", Category = "Tools", ProficiencyLevel = 90, IconClass = "devicon-visualstudio-plain", SortOrder = 8 },
                new Skill { Id = 9, Name = "HTML5", Category = "Languages", ProficiencyLevel = 92, IconClass = "devicon-html5-plain", SortOrder = 9 },
                new Skill { Id = 10, Name = "CSS3", Category = "Languages", ProficiencyLevel = 85, IconClass = "devicon-css3-plain", SortOrder = 10 }
            );

            // Seed Projects
            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    Id = 1,
                    Title = "Internship Management Portal",
                    Description = "A comprehensive portal for managing internship programs, connecting students with companies, and streamlining the entire internship lifecycle from application to certification.",
                    Technologies = "ASP.NET Core MVC, Entity Framework, SQL Server",
                    Features = "Student dashboard, Company dashboard, Internship posting, Application tracking, Certificate generation",
                    GitHubUrl = "https://github.com/AdeelSaeed",
                    IsFeatured = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Project
                {
                    Id = 2,
                    Title = "E-Commerce Website",
                    Description = "A full-featured e-commerce platform with product management, secure authentication, shopping cart functionality, and a powerful admin panel for store management.",
                    Technologies = "ASP.NET MVC, Entity Framework, SQL Server",
                    Features = "Product listing, Shopping cart, Authentication, Admin panel",
                    GitHubUrl = "https://github.com/AdeelSaeed",
                    IsFeatured = true,
                    CreatedAt = new DateTime(2024, 6, 1)
                }
            );

            // Seed Admin User (password: Admin@123)
            modelBuilder.Entity<AdminUser>().HasData(
                new AdminUser
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = BCryptNet.HashPassword("Admin@123")
                }
            );
        }
    }

    // Simple BCrypt-like hash for demo purposes
    public static class BCryptNet
    {
        public static string HashPassword(string password)
        {
            return Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(password + "portfolio_salt")
                )
            );
        }

        public static bool Verify(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}
