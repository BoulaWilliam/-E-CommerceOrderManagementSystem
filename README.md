# E-Commerce Order Management System

A RESTful E-Commerce Order Management System built with **ASP.NET Core Web API, Entity Framework Core, and SQL Server**.

The application provides product and category management, customer accounts, order processing, inventory control, simulated payments, and discount management.

The project demonstrates backend development fundamentals, including Object-Oriented Programming, SOLID principles, layered architecture, dependency injection, asynchronous programming, database relationships, and role-based authorization.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Features](#features)
- [Technologies](#technologies)
- [Project Architecture](#project-architecture)
- [Authentication and Authorization](#authentication-and-authorization)
- [Database Design](#database-design)
- [Business Rules](#business-rules)
- [Getting Started](#getting-started)
- [Database Setup and Migrations](#database-setup-and-migrations)
- [Running the Application](#running-the-application)
- [Using the API](#using-the-api)
- [API Testing with Postman](#api-testing-with-postman)
- [Error Handling and Logging](#error-handling-and-logging)
- [Project Structure](#project-structure)

---

## Project Overview

The E-Commerce Order Management System provides a backend solution for managing an online shopping workflow.

It supports two types of users:

**Administrators**
- Manage product categories.
- Create, update, activate, and deactivate products.
- Manage discounts.
- View and manage orders.
- Access administrative operations.

**Customers**
- Register and authenticate.
- Browse available products and categories.
- Manage their own profile.
- Place orders containing multiple products.
- Make simulated payments.
- View their own orders and payment history.

The application enforces business rules on the server side to protect data integrity and prevent unauthorized operations.

---

## Features

### 1. Authentication and Authorization
- JWT-based authentication.
- Role-based authorization.
- Admin and Customer roles.
- Customer registration and login.
- Secure password hashing.
- Protected API endpoints.

### 2. Category Management
- Create categories.
- Update category information.
- Retrieve categories by ID.
- Retrieve all categories.
- Activate and deactivate categories.
- Prevent duplicate category names.

### 3. Product Management
- Create, update, and delete products.
- Retrieve products by ID.
- Retrieve all products.
- Search products by name.
- Filter products by category.
- Filter products by price range.
- Pagination and sorting.
- Activate and deactivate products.
- Unique SKU validation.
- Stock and price validation.

### 4. Customer Management
- Register customers.
- Update customer information.
- Retrieve customer details.
- Retrieve customer order history.
- Unique email validation.
- Input validation.

### 5. Order Management
- Create orders containing multiple products.
- Retrieve order details.
- Retrieve customer orders.
- Retrieve all orders for administrators.
- Filter orders by status.
- Cancel eligible orders.
- Calculate order totals on the server.
- Automatically reduce product stock when an order is created.
- Restore stock when an eligible order is cancelled.
- Apply discounts during order creation.

### 6. Order Status Management

The system supports the following order statuses:

- Pending
- Confirmed
- Shipped
- Delivered
- Cancelled

Valid status transitions are enforced to prevent invalid order operations.

### 7. Payment Management
- Process payments.
- Support Cash, Credit Card (simulated), and Wallet (simulated).
- Record successful and failed payment attempts.
- Retrieve payment details.
- Retrieve order payment history.
- Prevent payments exceeding the outstanding amount.
- Prevent order confirmation before payment requirements are satisfied.

**Note:** Payments are simulated. No external payment gateway is integrated.

### 8. Discount Management
- Create and update discounts.
- Retrieve discounts by ID and code.
- Activate and deactivate discounts.
- Delete discounts.
- Percentage-based discounts.
- Fixed-amount discounts.
- Unique discount codes.
- Start and expiration date validation.
- Maximum usage enforcement.
- Server-side discount calculation.

---

## Technologies

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core Web API | RESTful API development |
| Entity Framework Core | ORM and database access |
| SQL Server | Relational database |
| LINQ | Data querying |
| JWT | Authentication |
| ASP.NET Core Identity | User and password management |
| AutoMapper | Object mapping |
| Fluent API | Entity configuration |
| Dependency Injection | Service registration and dependency management |
| Swagger / OpenAPI | API documentation |
| Postman | API testing |
| Git / GitHub | Version control |

---

## Project Architecture

The solution follows a layered architecture to separate responsibilities and improve maintainability.

### APIs Layer
Responsible for:
- Exposing RESTful endpoints.
- Handling HTTP requests and responses.
- Authentication and authorization.
- Request validation.
- Centralized exception handling.

### Service Layer
Responsible for:
- Business logic.
- Business rule validation.
- Processing application operations.
- Mapping between entities and DTOs.

### Repository Layer
Responsible for:
- Database access.
- Repository implementations.
- Entity Framework Core operations.
- Unit of Work implementation.

### Core Layer
Responsible for:
- Domain entities.
- Enumerations.
- Interfaces.
- Core application abstractions.

---

## Authentication and Authorization

The application uses JWT Bearer Authentication.

Two roles are supported:

| Role | Permissions |
|---|---|
| Admin | Administrative management operations |
| Customer | Shopping and personal account operations |

### Authentication Workflow

1. Register a customer or use an existing account.
2. Log in using valid credentials.
3. Receive a JWT access token.
4. Include the token in protected API requests.

Use the following HTTP header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

Administrative endpoints require the Admin role. Customers are restricted to accessing their own protected resources.

---

## Database Design

The application uses SQL Server with the Code First approach.

### Main Entities

- Category
- Product
- Customer
- Order
- OrderItem
- Payment
- Discount

### Entity Relationships

- One Category has many Products.
- One Customer has many Orders.
- One Order has many OrderItems.
- One Product can exist in many OrderItems.
- One Order can have multiple Payment records.
- One Discount can be applied to multiple Orders, subject to its usage rules.

Entity relationships and database constraints are configured using Entity Framework Core Fluent API.

---

## Business Rules

The application enforces important business rules, including:

**Products**
- SKU must be unique.
- Product price must be greater than zero.
- Stock quantity cannot be negative.
- Products cannot be created or activated under inactive categories.

**Orders**
- Customers must exist.
- Products must be active and available.
- Quantities must be valid.
- Prices and totals are calculated on the server.
- Available stock is reduced when orders are created.
- Eligible cancellations restore product stock.

**Payments**
- Payment amounts cannot exceed the outstanding order amount.
- Failed payments do not mark orders as paid.
- Successful payment attempts are recorded.
- Orders cannot be confirmed before satisfying payment requirements.

**Discounts**
- Discount codes must be unique.
- Discounts must be active and within their validity period.
- Usage cannot exceed the maximum allowed.
- Both percentage and fixed-amount discounts are supported.
- The final order amount cannot be negative.

---

## Getting Started

### Prerequisites

Install the following before running the application:

- Visual Studio 2022 or later.
- .NET SDK version compatible with the project.
- SQL Server.
- SQL Server Management Studio (SSMS), recommended.
- Git.

### Clone the Repository

```bash
git clone YOUR_GITHUB_REPOSITORY_URL
```

Navigate to the project directory:

```bash
cd E-CommerceOrderManagement
```

Open the solution file in Visual Studio.

### Restore Dependencies

Using the terminal:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

---

## Database Setup and Migrations

### 1. Configure SQL Server

Open the API project's `appsettings.json` and configure the connection string for your SQL Server instance.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ECommerceOrderManagementDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance name.

If you use SQL Server authentication, configure the connection string accordingly.

**Security Note:** Never commit database passwords, JWT secrets, or other sensitive configuration values to GitHub.

### 2. Apply Existing Migrations

Open the Package Manager Console in Visual Studio.

Select the project containing your EF Core migrations as the Default Project and the API project as the Startup Project.

Run:

```powershell
Update-Database
```

Alternatively, use the .NET CLI with the appropriate project paths:

```bash
dotnet ef database update --project PATH_TO_MIGRATIONS_PROJECT --startup-project PATH_TO_API_PROJECT
```

The database will be created or updated using the existing migrations.

---

## Running the Application

1. Open the solution in Visual Studio.
2. Configure the SQL Server connection string.
3. Apply the database migrations.
4. Set the API project as the Startup Project.
5. Run the application using HTTPS.
6. Open the Swagger interface.

Swagger is used to explore available endpoints and interact with the API.

---

## Using the API

The application exposes endpoints for the following modules:

| Module | Main Operations |
|---|---|
| Authentication | Register, Login |
| Categories | Create, Update, Get, Activate, Deactivate |
| Products | Create, Update, Get, Search, Filter, Activate, Deactivate |
| Customers | Register, Update, Get, Order History |
| Orders | Create, Get, Filter, Cancel, Status Management |
| Payments | Process Payment, Get Payment, Payment History |
| Discounts | Create, Update, Get, Delete, Activate, Deactivate |

For the exact endpoint routes, HTTP methods, request bodies, and response formats, refer to the Swagger documentation.

---

## API Testing with Postman

The project includes an organized Postman collection containing requests for the main API modules.

The Postman files are available in:

```text
E-CommerceOrderManagement.APIs/
└── Postman/
    ├── collections/
    └── globals/
```

### Running Postman Requests

1. Start the API.
2. Open Postman.
3. Import the collection from the project's `Postman/collections` folder.
4. Configure the required variables, including the API base URL and authentication tokens.
5. Register or log in to obtain the required JWT tokens.
6. Execute the requests for each module.

### Tested Modules

- Authentication and authorization.
- Category management.
- Product management.
- Customer management.
- Order creation and management.
- Payment processing and validation.
- Discount creation and application.
- Role-based access restrictions.
- Customer resource ownership.
- Business rule validation and error responses.

The collection helps verify the API workflows and expected HTTP responses.

---

## Error Handling and Logging

The application uses centralized exception handling to provide consistent API error responses.

Important application events are logged using `ILogger`, including authentication-related operations such as registration and login.

The API returns appropriate HTTP status codes and meaningful error messages while avoiding exposing internal exception details to consumers.

---

## Project Structure

The solution is organized into the following projects:

```text
E-CommerceOrderManagement/
│
├── E-CommerceOrderManagement.APIs/
│   ├── Controllers/
│   ├── Errors/
│   ├── Middleware/
│   ├── Postman/
│   │   ├── collections/
│   │   └── globals/
│   ├── Program.cs
│   └── appsettings.json
│
├── E-CommerceOrderManagement.Core/
│   ├── Entities/
│   ├── Enums/
│   └── Interfaces/
│
├── E-CommerceOrderManagement.Repository/
│   ├── Data/
│   ├── Configurations/
│   ├── Repositories/
│   └── Migrations/
│
├── E-CommerceOrderManagement.Service/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Mapping/
│
└── E-CommerceOrderManagement.sln
```

*The folder structure above illustrates the intended separation of responsibilities. Individual folder names may differ depending on the actual implementation.*

---

## Author

**E-Commerce Order Management System**

Developed as a backend development assessment project using ASP.NET Core Web API, Entity Framework Core, and SQL Server.
