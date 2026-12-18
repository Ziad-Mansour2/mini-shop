# Mini Shop (ASP.NET Core MVC)

A simple product catalog web application built with **ASP.NET Core MVC (.NET 10)** for the **GDG on Campus Canadian International College — Backend Track (Session 6)**.

## Features
- **Product List (`/Products`):** Displays all available products with their ID, Name, Price, and Category.
- **Product Details (`/Products/Details/{id}`):** Shows full product information including the description, and returns `404 Not Found` if the product ID does not exist.
- **Search:** Search products by name using a GET form. Displays `"No products found"` when no items match the query.
- **Filter by Category:** Click any category name to view only the products in that category.
- **Non-Destructive Filtering:** Filtering and searching do not modify the original product list; navigating back to `/Products` always shows all products.

## Tech Stack
- ASP.NET Core MVC
- .NET 10
- C# & LINQ
- Razor Views & Bootstrap

## How to Run
1. Clone the repository:
   ```bash
   git clone [https://github.com/Ziad-Mansour2/mini-shop.git](https://github.com/Ziad-Mansour2/mini-shop.git)
   cd mini-shop