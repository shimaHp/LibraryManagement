# Library Management API

A RESTful API for managing library books and borrowers, built with ASP.NET Core and Entity Framework Core.

## 🎯 Features

- **Book Management**: CRUD operations for books with validation
- **Borrower Management**: Register and manage library members
- **Borrowing System**: Borrow and return books with automatic due date calculation
- **Search & Filter**: Find books by title, author, or year
- **Overdue Tracking**: Identify and list overdue borrowings

## 🛠️ Technologies

- ASP.NET Core 8 Web API
- Entity Framework Core
- SQL Server
- C# 12
- RESTful API design principles

## 📋 API Endpoints

### Books
- `GET /api/books` - Get all books
- `GET /api/books/{id}` - Get book by ID
- `POST /api/books` - Create new book
- `PUT /api/books/{id}` - Update book
- `DELETE /api/books/{id}` - Delete book
- `GET /api/books/search?title={title}` - Search books

### Borrowers
- `GET /api/borrower` - Get all borrowers
- `GET /api/borrower/{id}` - Get borrower by ID
- `POST /api/borrower` - Register new borrower
- `PUT /api/borrower/{id}` - Update borrower
- `DELETE /api/borrower/{id}` - Delete borrower


### Borrowings
- `POST /api/borrowings` - Borrow a book
- `PUT /api/borrowings/{id}/return` - Return a book
- `GET /api/borrowings/overdue` - Get overdue borrowings

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (or SQL Server Express)
- Visual Studio 2022 / VS Code / Rider

### Installation

1. Clone the repository
```bash
git clone https://github.com/shimaHp/library-management-api.git
cd library-management-api

2.Update connection string in appsettings.json

json"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

Run migrations

bashdotnet ef database update

Run the application

bashdotnet run


📚 What I Learned

Entity Framework Core relationships (One-to-Many)
RESTful API design and HTTP status codes
Data validation with Data Annotations
Business logic implementation (borrowing rules)
Database migrations and seeding


🎓 Project Context
This project is part of my preparation for junior .NET developer positions. It demonstrates:

Clean code organization (Controllers, Services, Models, DTOs)
Proper separation of concerns
Database design with relationships
Business rule implementation
📧 Contact
Shima Hosseini - Shimahp0@gmail.com
LinkedIn: www.linkedin.com/in/shima-hosseini-54b31629a
