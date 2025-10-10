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
