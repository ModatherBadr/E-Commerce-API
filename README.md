# E-Commerce REST API

A backend e-commerce REST API built with **ASP.NET Core 8**, **C#**, and **SQL Server**. The project focuses on clean separation of concerns, secure authentication and authorization, and database operations implemented with **ADO.NET** and **T-SQL stored procedures**.

## Tech Stack

- **Framework:** ASP.NET Core Web API (.NET 8)
- **Language:** C#
- **Database:** Microsoft SQL Server
- **Data access:** ADO.NET, Microsoft.Data.SqlClient, stored procedures
- **Authentication:** JWT Bearer Authentication
- **API documentation:** Swagger / OpenAPI
- **Architecture:** Three-Tier Architecture (API, Business, Data Access)

## Features

### Authentication and Authorization
- User registration and login
- Password hashing
- JWT token generation and validation
- Role-based authorization for Admin, Employee, and Customer
- Customer ownership checks for order-related operations

### Products
- Product management endpoints
- Pagination, filtering, searching, and sorting
- Soft deletion

### Orders
- Create and retrieve orders
- Customer and order ownership validation
- Order status transition validation
- Order cancellation with stock restoration where applicable

### Payments
- Payment creation and retrieval
- Duplicate payment prevention
- Payment confirmation
- Simulated payment workflow (no external payment gateway is integrated)

### API Reliability
- Global exception-handling middleware
- Request model validation
- Application logging
- Dependency injection

## API Preview

The Swagger UI documents the API endpoints grouped by feature:

![Swagger API overview](https://raw.githubusercontent.com/ModatherBadr/E-Commerce-API/main/assets/swagger-overview.png)

> The screenshot above shows the Auth, Orders, Payments, and Products endpoint groups.

## Architecture

The solution is separated into three projects:

| Project | Responsibility |
| --- | --- |
| `E-CommerceApiProject` | HTTP endpoints, controllers, middleware, and application configuration |
| `E-CommerceBusinessLayer` | Business rules, validation, services, DTOs, and interfaces |
| `E-CommerceDataAccessLayer` | SQL Server access, connection factory, and stored-procedure execution |

### Request Flow

```mermaid
flowchart TD
    A[HTTP Request] --> B[API Layer]
    B --> C[Business Layer]
    C --> D[Data Access Layer]
    D --> E[(SQL Server)]
    E --> D
    D --> C
    C --> B
    B --> F[HTTP Response]
```

Controllers handle HTTP concerns, the Business Layer enforces application rules, and the Data Access Layer communicates with SQL Server. Database operations are performed through stored procedures.

## Database

The SQL Server database setup script is available at:

[`Database/ECommerceDB.sql`](Database/ECommerceDB.sql)

Run this script in SQL Server Management Studio (SSMS) to create the database objects required by the API.

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server
- SQL Server Management Studio (SSMS), or another SQL client

### 1. Clone the repository

```bash
git clone https://github.com/ModatherBadr/E-Commerce-API.git
cd E-Commerce-API
```

### 2. Create the database

Open `Database/ECommerceDB.sql` in SSMS and execute the script.

### 3. Configure local secrets

The API reads its connection string and JWT settings from configuration. Keep machine-specific connection strings and the JWT signing key out of source control.

From the API project directory, initialize .NET User Secrets:

```bash
dotnet user-secrets init
```

Set your SQL Server connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_SERVER_CONNECTION_STRING"
```

Set a strong JWT signing key (use a securely generated key; do not commit it):

```bash
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_LONG_RANDOM_SECRET_KEY"
```

The issuer and audience are configured in `appsettings.json`. Adjust them if your local configuration requires it.

### 4. Restore packages and build

```bash
dotnet restore E-CommerceApiProject.slnx
dotnet build E-CommerceApiProject.slnx
```

### 5. Run the API

```bash
dotnet run --project E-CommerceApiProject.csproj
```

When the application starts, open the Swagger UI at:

`https://localhost:<port>/swagger` or `http://localhost:<port>/swagger`

Use the local URL and port printed by the application.

## API Usage

Use Swagger to explore the available endpoints.

For protected endpoints:
1. Register a user and log in.
2. Copy the JWT token returned by the login endpoint.
3. Select **Authorize** in Swagger.
4. Enter the token using the Bearer authentication scheme.
5. Call the authorized endpoints permitted for that user's role.

## Project Structure

```text
E-Commerce-API/
├── Controller/
├── Middleware/
├── Database/
│   └── ECommerceDB.sql
├── assets/
│   └── swagger-overview.png
├── E-CommerceApiProject.csproj
├── E-CommerceApiProject.slnx
├── Program.cs
├── E-CommerceBusinessLayer/
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Interfaces/
│   ├── Security/
│   ├── Services/
│   └── Settings/
└── E-CommerceDataAccessLayer/
    ├── Data/
    └── SqlConnectionFactory.cs
```

## Notes

- This project is a learning and portfolio project demonstrating backend API development patterns.
- Payment processing is simulated; it is not connected to a real payment provider.
- Configure your own SQL Server connection string and JWT signing key before running the API.
- Never commit passwords, connection-string credentials, JWT signing keys, or other secrets.

## Author

**Mudathir Badreldin Adam**

- GitHub: [@ModatherBadr](https://github.com/ModatherBadr)
- LinkedIn: [Modathir Badr](https://www.linkedin.com/in/modather-badr-50015b43b/)

---

If you find this project useful, feel free to explore the code and provide feedback.
