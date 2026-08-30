# Products Store — ASP.NET MVC

An e-commerce web application for browsing and purchasing products, built with ASP.NET MVC and a layered architecture, with online payments powered by Stripe.

## 🛠️ Tech Stack

- ASP.NET MVC
- C#
- Entity Framework
- SQL Server
- Stripe API (payments)
- Bootstrap

## 🏗️ Architecture

The solution is organized into layers to separate concerns:

- **BLL** — Business Logic Layer: application rules and services
- **DAL** — Data Access Layer: database access via Entity Framework
- **PL** — Presentation Layer: MVC controllers, views, and the storefront UI

## ✨ Features

- Browse products by category
- Product search
- Shopping cart
- User sign-in / login
- Checkout with online payment via Stripe

## 🚀 Getting Started

1. Clone the repository
2. Open the solution in Visual Studio
3. Update the database connection string in the DAL layer to point to your local SQL Server instance
4. Run Entity Framework migrations
5. Build and run the solution
