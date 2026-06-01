# 🛒 E-Commerce API

A modern E-Commerce RESTful API built with ASP.NET Core Web API, Entity Framework Core, JWT Authentication, and Paymob Payment Integration.

---

## 🚀 Features

### Authentication & Authorization
- JWT Authentication
- Role-Based Authorization
- Customer Registration & Login
- Seller Registration & Login
- Admin Access Control

### Customer Features
- Manage Profile
- Shopping Cart
- Checkout Orders
- View Order History
- Cancel Orders
- Confirm Delivered Orders

### Seller Features
- Manage Products
- View Seller Products
- Ship Orders

### Product Features
- Product Catalog
- Product Details
- Category Filtering
- Pagination
- Product Approval Workflow

### Order Features
- Checkout System
- Inventory Management
- Order Status Tracking
- Stock Restoration on Cancellation

### Payment Features
- Paymob Integration
- Payment URL Generation
- Payment Webhook Handling
- Automatic Order Payment Confirmation

---

## 🏗️ Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI
- Paymob
- LINQ
- Dependency Injection

---

## 📂 Project Structure

```text
ECommerce
│
├── Controllers
├── Services
├── Models
├── Requests
├── Responses
├── Data
├── Extensions
├── Validators
├── Middleware
└── Migrations
```

---

## 🔐 Authentication

The API uses JWT Bearer Authentication.

### Login

```http
POST /api/auth/login
```

### Response

```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "expiresAt": "2026-05-30T20:00:00Z"
}
```

### Authorization Header

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

---

## 📖 API Documentation

Swagger UI:

```text
https://localhost:{port}/swagger
```

---

## 🛍️ Main Endpoints

### Authentication

```http
POST /api/auth/login
POST /api/auth/register-customer
POST /api/auth/register-seller
```

### Products

```http
GET /api/products
GET /api/products/{productId}
```

### Customer

```http
GET    /api/customers/me
PATCH  /api/customers/me
DELETE /api/customers/me
```

### Cart

```http
GET  /api/customers/me/cart/items
POST /api/customers/me/cart/items
```

### Orders

```http
GET  /api/customers/me/orders
GET  /api/customers/me/orders/{orderId}
POST /api/customers/me/orders/checkout
POST /api/customers/me/orders/{orderId}/pay
POST /api/customers/me/orders/{orderId}/cancelled
POST /api/customers/me/orders/{orderId}/delivered
```

### Seller

```http
GET    /api/sellers/me
PATCH  /api/sellers/me
DELETE /api/sellers/me

GET    /api/sellers/me/products
POST   /api/sellers/me/products

GET    /api/sellers/me/orders/{orderId}/shipped
```

---

## ⚙️ Configuration

Update your `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  },

  "JwtSettings": {
    "Issuer": "ECommerceApi",
    "Audience": "ECommerceApiUsers",
    "SecretKey": "YOUR_SECRET_KEY",
    "TokenExpirationInMinutes": 60
  },

  "Paymob": {
    "ApiKey": "YOUR_API_KEY",
    "IntegrationId": "YOUR_INTEGRATION_ID"
  }
}
```

---

## 🗄️ Database Migration

Create migration:

```bash
dotnet ef migrations add InitialCreate
```

Apply migration:

```bash
dotnet ef database update
```

---

## ▶️ Run Project

```bash
dotnet restore
dotnet build
dotnet run
```

---

## 📌 Future Improvements

- Refresh Tokens
- Redis Caching
- Docker Support
- Unit Testing
- Integration Testing
- Email Notifications
- Product Search
- Product Reviews & Ratings

---

## 👨‍💻 Author

**Magdy Mahmoud**

Frontend & .NET Developer

