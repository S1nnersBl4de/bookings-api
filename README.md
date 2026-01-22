# 📅 Bookings API

A backend REST API built with **ASP.NET Core** for managing bookings with **JWT authentication**, **role-based authorization**, and a clean **layered architecture**.

This project was built as a real-world–style backend suitable for portfolio and production-like environments.

---

## 🚀 Features

* 🔐 **Authentication & Authorization**

  * JWT-based authentication
  * Roles: `User`, `Admin`
  * Secure password hashing (BCrypt)

* 👤 **User Management**

  * Register
  * Login
  * Email confirmation logic

* 📆 **Bookings Management (CRUD)**

  * Create booking
  * Read bookings
  * Update booking
  * Cancel / Approve / Reject bookings

* 🛡 **Admin Functionality**

  * Approve / Reject bookings
  * Role-based access control

* 🧱 **Clean Architecture**

  * Controllers
  * Services (business logic)
  * Interfaces (abstractions)
  * DTOs
  * Entity models

* 🗄 **Database**

  * SQL Server
  * Entity Framework Core
  * SQL scripts for schema & admin seeding

---

## 🛠 Tech Stack

* **ASP.NET Core Web API**
* **Entity Framework Core**
* **SQL Server**
* **JWT (JSON Web Tokens)**
* **BCrypt** for password hashing
* **Swagger** for API testing

---

## 📂 Project Structure

```
Bookings/
 ├── Controllers/
 ├── Services/
 │    ├── Interfaces/
 │    └── Implementations/
 ├── DTOs/
 ├── Entities/
 ├── Data/
 ├── SqlScripts/
 │    ├── 01_create_database.sql
 │    ├── 02_schema.sql
 │    └── 03_seed_admin.sql
 ├── Program.cs
 └── appsettings.json
```

---

## 🔑 Authentication Flow

1. User registers
2. Password is hashed using **BCrypt**
3. User logs in
4. API issues **JWT token**
5. Token is used to access protected endpoints

---

## 👑 Admin Seeding (No ASP.NET Identity)

Admin user is created using **SQL seed scripts** instead of hardcoding or ASP.NET Identity.

* Admin password is **already hashed**
* Admin is inserted only if not exists
* Safe to run multiple times

This approach avoids rebuilding authentication while staying production-ready.

---

## 🗃 SQL Scripts Usage

Run scripts in this order:

1. `01_create_database.sql`
2. `02_schema.sql`
3. `03_seed_admin.sql`

These scripts fully recreate the database.

---

## ▶ Running the Project

1. Clone the repository
2. Update `appsettings.json` connection string
3. Run SQL scripts in SSMS
4. Run the API
5. Open Swagger at:

   ```
   https://localhost:{port}/swagger
   ```

---

## 🧪 Testing

* Manual testing via Swagger
* Unit tests planned (xUnit + Moq)

---

## 📌 Notes

* No ASP.NET Identity is used
* Custom authentication system
* Clean, understandable codebase

---

## 📎 Author

Built as a learning & portfolio project to demonstrate backend fundamentals, authentication, and clean architecture.
﻿
