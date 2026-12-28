-- =============================================
-- Library Management System - Phase 2 Database
-- Run this script in SQL Server Management Studio (SSMS)
-- =============================================

IF DB_ID('LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

-- Delete old tables (so the script can be run again)
IF OBJECT_ID('ActivityLog') IS NOT NULL DROP TABLE ActivityLog;
IF OBJECT_ID('Books') IS NOT NULL DROP TABLE Books;
IF OBJECT_ID('Authors') IS NOT NULL DROP TABLE Authors;
IF OBJECT_ID('Categories') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users') IS NOT NULL DROP TABLE Users;
GO

-- ---------- Table 1: Users ----------
CREATE TABLE Users
(
    UserID   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL
);

-- ---------- Table 2: Authors ----------
CREATE TABLE Authors
(
    AuthorID   INT IDENTITY(1,1) PRIMARY KEY,
    AuthorName NVARCHAR(100) NOT NULL UNIQUE
);

-- ---------- Table 3: Categories ----------
CREATE TABLE Categories
(
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);

-- ---------- Table 4: Books ----------
CREATE TABLE Books
(
    BookID      INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(150) NOT NULL,
    ISBN        NVARCHAR(13)  NOT NULL UNIQUE,
    AuthorID    INT NOT NULL FOREIGN KEY REFERENCES Authors(AuthorID),
    CategoryID  INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryID),
    PublishYear INT NOT NULL CHECK (PublishYear BETWEEN 1000 AND 2100),
    Quantity    INT NOT NULL CHECK (Quantity >= 0),
    CONSTRAINT CK_Books_ISBN CHECK (LEN(ISBN) = 10 OR LEN(ISBN) = 13)
);

-- ---------- Table 5: ActivityLog (saved in the same transaction as the book) ----------
CREATE TABLE ActivityLog
(
    LogID      INT IDENTITY(1,1) PRIMARY KEY,
    ActionType NVARCHAR(20)  NOT NULL,      -- Add / Edit / Delete
    BookTitle  NVARCHAR(150) NOT NULL,
    Username   NVARCHAR(50)  NOT NULL,
    ActionDate DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ---------- Sample data ----------
INSERT INTO Users (Username, Password, FullName) VALUES
('admin', 'admin123', 'Administrator'),
('librarian', 'lib123', 'Librarian');

INSERT INTO Categories (CategoryName) VALUES
('Programming'), ('Science'), ('Novel'), ('History'), ('Self-Development');

INSERT INTO Authors (AuthorName) VALUES
('Robert C. Martin'), ('Andrew Hunt'), ('Stephen Hawking'), ('George Orwell'),
('Yuval Noah Harari'), ('James Clear'), ('Carl Sagan');

INSERT INTO Books (Title, ISBN, AuthorID, CategoryID, PublishYear, Quantity) VALUES
('Clean Code',               '9780132350884', 1, 1, 2008, 3),
('The Clean Coder',          '9780137081073', 1, 1, 2011, 2),
('The Pragmatic Programmer', '9780201616224', 2, 1, 1999, 4),
('A Brief History of Time',  '9780553380163', 3, 2, 1988, 5),
('1984',                     '9780451524935', 4, 3, 1949, 6),
('Animal Farm',              '9780451526342', 4, 3, 1945, 2),
('Sapiens',                  '9780062316097', 5, 4, 2011, 3),
('Atomic Habits',            '9780735211292', 6, 5, 2018, 7),
('Cosmos',                   '9780345539434', 7, 2, 1980, 1);
GO

-- ---------- Test ----------
SELECT b.BookID, b.Title, a.AuthorName, c.CategoryName, b.PublishYear, b.Quantity
FROM Books b
JOIN Authors a    ON b.AuthorID = a.AuthorID
JOIN Categories c ON b.CategoryID = c.CategoryID;