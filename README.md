# 🚀 Library Management System — ASP.NET Core API

A RESTful API that powers a library management system, converted from a Console App to a full Web API using ASP.NET Core 8.

## 🔗 Related Project

Console App version → [LibrarySystem-ConsoleApp](https://github.com/EslamMagdy33/LibrarySystem-ConsoleApp)

## ✨ API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Branch` | Get branch information |
| GET | `/api/Members` | Get all members |
| GET | `/api/Members/{id}` | Get member by ID |
| POST | `/api/Members` | Register new member |
| GET | `/api/Copies` | Get all book copies |
| GET | `/api/Copies/available` | Get available copies |
| POST | `/api/Borrow` | Borrow a book |
| POST | `/api/Borrow/return/{copyId}` | Return a book |
| GET | `/api/Borrow/history/{memberId}` | Get member borrowing history |

## 🏗️ Architecture
LibrarySystemAPI/
├── Controllers/      # API endpoints
├── Contracts/        # Interfaces
├── Data/             # DataSeeder
├── DTOs/             # Request & Response models
├── Middleware/       # Global error handling
└── Models/           # Domain models

## 💡 Key Concepts Applied

- **RESTful Design** — proper HTTP methods and status codes
- **DTO Pattern** — separating API contracts from domain models
- **Global Error Handling** — via custom Middleware
- **Dependency Injection** — LibraryBranch registered as Singleton
- **Swagger UI** — interactive API documentation

## ⚙️ How to Run

1. Clone the repository
2. Open `LibrarySystemAPISolution.sln` in Visual Studio
3. Press `F5` to run
4. Navigate to `https://localhost:{port}/swagger`

## 🛠️ Tech Stack

- **Framework:** ASP.NET Core 8
- **Language:** C#
- **Documentation:** Swagger / OpenAPI
- **Architecture:** REST API

## 🔜 Next Step

EF Core + SQL Server integration for persistent data storage.
