-- =====================================================
-- Portfolio Database Setup Script
-- Muhammad Adeel Saeed - ASP.NET Core MVC Portfolio
-- =====================================================

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PortfolioDb')
BEGIN
    CREATE DATABASE PortfolioDb;
END
GO

USE PortfolioDb;
GO

-- =====================================================
-- TABLES
-- =====================================================

-- AdminUsers Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AdminUsers')
BEGIN
    CREATE TABLE AdminUsers (
        Id          INT PRIMARY KEY IDENTITY(1,1),
        Username    NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL
    );
END

-- Projects Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
BEGIN
    CREATE TABLE Projects (
        Id          INT PRIMARY KEY IDENTITY(1,1),
        Title       NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Technologies NVARCHAR(500) NOT NULL,
        Features    NVARCHAR(MAX),
        GitHubUrl   NVARCHAR(500),
        LiveUrl     NVARCHAR(500),
        ImageUrl    NVARCHAR(500),
        IsFeatured  BIT NOT NULL DEFAULT 0,
        CreatedAt   DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END

-- Skills Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Skills')
BEGIN
    CREATE TABLE Skills (
        Id               INT PRIMARY KEY IDENTITY(1,1),
        Name             NVARCHAR(100) NOT NULL,
        Category         NVARCHAR(100) NOT NULL,
        ProficiencyLevel INT NOT NULL DEFAULT 50,
        IconClass        NVARCHAR(200),
        SortOrder        INT NOT NULL DEFAULT 0
    );
END

-- ContactMessages Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ContactMessages')
BEGIN
    CREATE TABLE ContactMessages (
        Id      INT PRIMARY KEY IDENTITY(1,1),
        Name    NVARCHAR(200) NOT NULL,
        Email   NVARCHAR(300) NOT NULL,
        Subject NVARCHAR(500) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        SentAt  DATETIME2 NOT NULL DEFAULT GETDATE(),
        IsRead  BIT NOT NULL DEFAULT 0
    );
END

GO

-- =====================================================
-- SEED DATA
-- =====================================================

-- Admin User (Password: Admin@123)
-- Hash is SHA256 of "Admin@123portfolio_salt" encoded as Base64
IF NOT EXISTS (SELECT * FROM AdminUsers WHERE Username = 'admin')
BEGIN
    INSERT INTO AdminUsers (Username, PasswordHash)
    VALUES ('admin', 'pJQv1G/GkjBEXVNbYj7VauvvqHKqJlhRxjbNVG0ViXM=');
END

-- Skills
IF NOT EXISTS (SELECT * FROM Skills)
BEGIN
    INSERT INTO Skills (Name, Category, ProficiencyLevel, IconClass, SortOrder) VALUES
    ('C#', 'Languages', 90, 'devicon-csharp-plain', 1),
    ('JavaScript', 'Languages', 80, 'devicon-javascript-plain', 2),
    ('HTML5', 'Languages', 92, 'devicon-html5-plain', 3),
    ('CSS3', 'Languages', 85, 'devicon-css3-plain', 4),
    ('ASP.NET Core MVC', 'Frameworks', 88, 'devicon-dotnetcore-plain', 5),
    ('ASP.NET MVC', 'Frameworks', 85, 'devicon-dot-net-plain', 6),
    ('Bootstrap 5', 'Frameworks', 85, 'devicon-bootstrap-plain', 7),
    ('Entity Framework', 'Frameworks', 82, 'devicon-dotnetcore-plain', 8),
    ('SQL Server', 'Databases', 78, 'devicon-microsoftsqlserver-plain', 9),
    ('Visual Studio', 'Tools', 90, 'devicon-visualstudio-plain', 10);
END

-- Projects
IF NOT EXISTS (SELECT * FROM Projects)
BEGIN
    INSERT INTO Projects (Title, Description, Technologies, Features, GitHubUrl, IsFeatured, CreatedAt) VALUES
    (
        'Internship Management Portal',
        'A comprehensive portal for managing internship programs, connecting students with companies, and streamlining the entire internship lifecycle from application to certification.',
        'ASP.NET Core MVC, Entity Framework, SQL Server',
        'Student dashboard, Company dashboard, Internship posting, Application tracking, Certificate generation',
        'https://github.com/AdeelSaeed',
        1,
        '2024-01-01'
    ),
    (
        'E-Commerce Website',
        'A full-featured e-commerce platform with product management, secure authentication, shopping cart functionality, and a powerful admin panel for store management.',
        'ASP.NET MVC, Entity Framework, SQL Server',
        'Product listing, Shopping cart, Authentication, Admin panel',
        'https://github.com/AdeelSaeed',
        1,
        '2024-06-01'
    );
END

GO
PRINT 'Database setup complete!';
