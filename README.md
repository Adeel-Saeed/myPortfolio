# 🚀 Muhammad Adeel Saeed — Portfolio Website
### Built with ASP.NET Core MVC | Glassmorphism UI | Admin Panel

---

## 📋 Project Overview

A modern, full-featured portfolio website showcasing **Muhammad Adeel Saeed's** work as a Full Stack ASP.NET Developer. Built with ASP.NET Core MVC following clean layered architecture with a stunning glassmorphism dark-mode design.

---

## ✨ Features

### Public Portfolio
| Page | Description |
|------|-------------|
| **Home** | Hero section, tech stack strip, featured projects, skills preview, CTA |
| **About** | Bio, profile card, education, service cards |
| **Skills** | Animated skill bars grouped by category |
| **Projects** | Full project cards with features, tech tags, links |
| **Contact** | Contact form with validation + contact info |

### Admin Panel (`/Admin`)
| Feature | Description |
|---------|-------------|
| **Dashboard** | Stats overview, quick actions, recent messages |
| **Projects CRUD** | Add / Edit / Delete portfolio projects |
| **Skills CRUD** | Add / Edit / Delete technical skills |
| **Messages** | View, read, and delete contact form submissions |
| **Authentication** | Cookie-based secure login |

### Design & UX
- 🌗 **Dark / Light Mode Toggle** — persisted via localStorage
- 💎 **Glassmorphism UI** — backdrop blur, translucent cards
- ✨ **Scroll Animations** — IntersectionObserver reveal effects
- 📊 **Animated Skill Bars** — fill on scroll into view
- ⌨️ **Typing Effect** — animated role titles in hero
- 📱 **Fully Responsive** — mobile-first Bootstrap 5 grid
- 🎨 **Custom Color Scheme** — cyan `#00d4ff` + violet `#7c3aed`

---

## 🏗️ Project Structure

```
PortfolioApp/
├── Controllers/
│   ├── HomeController.cs        # Public pages
│   └── AdminController.cs       # Admin panel + CRUD
├── Models/
│   └── Models.cs                # Project, Skill, ContactMessage, AdminUser
├── Data/
│   └── PortfolioContext.cs      # EF Core DbContext + seeding
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml       # Public layout (navbar, footer)
│   │   └── _AdminLayout.cshtml  # Admin layout (sidebar)
│   ├── Home/
│   │   ├── Index.cshtml         # Home page
│   │   ├── About.cshtml         # About page
│   │   ├── Skills.cshtml        # Skills page
│   │   ├── Projects.cshtml      # Projects page
│   │   └── Contact.cshtml       # Contact page
│   └── Admin/
│       ├── Login.cshtml         # Admin login
│       ├── Dashboard.cshtml     # Admin dashboard
│       ├── Projects.cshtml      # Manage projects
│       ├── CreateProject.cshtml
│       ├── EditProject.cshtml
│       ├── Skills.cshtml        # Manage skills
│       ├── CreateSkill.cshtml
│       ├── EditSkill.cshtml
│       ├── Messages.cshtml      # View messages
│       └── ViewMessage.cshtml
├── wwwroot/
│   ├── css/site.css             # All custom styles (700+ lines)
│   └── js/site.js               # Animations, theme toggle, etc.
├── Database/
│   └── setup.sql                # Manual SQL setup script
├── appsettings.json             # Connection string config
└── Program.cs                   # App bootstrap + DI config
```

---

## ⚙️ Setup & Installation

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

### Step 1 — Clone & Open
```bash
# Open the PortfolioApp folder in Visual Studio
# Or use VS Code with the C# extension
```

### Step 2 — Configure Database
Edit `appsettings.json` with your SQL Server connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDb;Trusted_Connection=True;"
  }
}
```

**Option A — Automatic (Recommended)**
The app uses `db.Database.EnsureCreated()` on startup — the database and seed data are created automatically.

**Option B — Manual SQL Script**
Run `Database/setup.sql` in SQL Server Management Studio.

**Option C — EF Migrations**
```bash
cd PortfolioApp
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Step 3 — Run
```bash
dotnet run
# Or press F5 in Visual Studio
```

### Step 4 — Access
| URL | Description |
|-----|-------------|
| `https://localhost:5001` | Portfolio homepage |
| `https://localhost:5001/Admin` | Admin panel |

---

## 🔐 Admin Credentials

| Field | Value |
|-------|-------|
| Username | `admin` |
| Password | `Admin@123` |

> ⚠️ **Change the password** in production by updating the `PasswordHash` in the database or modifying the seed in `PortfolioContext.cs`.

---

## 🎨 Tech Stack

| Layer | Technology |
|-------|-----------|
| **Framework** | ASP.NET Core MVC 8.0 |
| **ORM** | Entity Framework Core 8.0 |
| **Database** | SQL Server / LocalDB |
| **Auth** | Cookie Authentication |
| **UI** | Bootstrap 5.3 |
| **Icons** | Bootstrap Icons + Devicons |
| **Fonts** | Syne (display) + DM Sans (body) |
| **Animations** | CSS3 + IntersectionObserver API |

---

## 🔧 Customization

### Change Developer Info
Edit the Views directly — name, bio, social links are in:
- `Views/Shared/_Layout.cshtml` (navbar, footer)
- `Views/Home/Index.cshtml` (hero)
- `Views/Home/About.cshtml` (bio)

### Add Projects / Skills Dynamically
Use the **Admin Panel** at `/Admin/Login` to add/edit/delete content without touching code.

### Change Colors
Edit CSS variables in `wwwroot/css/site.css`:
```css
:root {
  --primary: #00d4ff;     /* Cyan accent */
  --secondary: #7c3aed;   /* Violet */
  --accent: #f59e0b;      /* Amber */
}
```

---

## 📦 NuGet Packages

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.Cookies" Version="8.0.0" />
```

---

## 👨‍💻 Developer

**Muhammad Adeel Saeed**
- 📧 adeelsaeed.877@gmail.com
- 📱 +92 311 9088554
- 🐙 [GitHub](https://github.com/AdeelSaeed)

---

*Built with ❤️ using ASP.NET Core MVC*
