# E-Commerce REST API Example (.NET 8)

This project is a fully-featured REST API for a simple e-commerce platform, built with ASP.NET Core 8. It serves as a practical example of building a robust and maintainable backend service using modern .NET technologies and best practices.

The API provides endpoints for managing core e-commerce entities: **Products, Categories, Clients, and Orders**.

## Key Architectural Concepts

This project is built with a focus on clean architecture and maintainability:

*   **Repository Pattern:** The data access logic is abstracted away from the business logic using repositories (`IProductRepository`, `IOrderRepository`, etc.). This makes the application easier to test and maintain.
*   **Dependency Injection:** Services and repositories are registered in the DI container and injected into controllers, ensuring a loosely coupled design.
*   **Entity Framework Core:** Used as the ORM for interacting with the SQL Server database, featuring code-first migrations.
*   **Layered Architecture: The project is organized into distinct layers (Controllers, Database, Models), which separates concerns and improves maintainability.

## Technologies Used

*   **.NET 8**
*   **ASP.NET Core Web API**
*   **Entity Framework Core** with **SQL Server**
*   **Code-First Migrations**
*   **JSON Patch** for partial resource updates (`HTTP PATCH`)

## Features

*   **CRUD operations** for Products, Categories, and Clients.
*   **Order Management:**
    *   Creating new orders.
    *   Retrieving order details.
*   **Repository Pattern** implementation for all data access.
*   **Database Migrations** to manage schema changes.
*   **Partial Updates:** Example of using `JsonPatch` for efficient partial updates of resources.

## How to Run Locally

1.  **Configure the database connection:**
    *   Open the `appsettings.json` file.
    *   Modify the `DefaultConnection` string to point to your local SQL Server instance.

2.  **Apply database migrations:**
    *   Open a terminal in the project's root directory.
    *   Run the command: `dotnet ef database update`

3.  **Run the application:**
    *   Run the command: `dotnet run`

The API will be available at `https://localhost:5001` (or a similar port). Use a tool like Postman or Swagger to interact with the endpoints.