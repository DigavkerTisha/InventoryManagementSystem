# Inventory Management System

A modern inventory management system built with ASP.NET Core MVC that helps track items and categories in your inventory.

## Features

- User Authentication for Admin
- Category Management (CRUD operations)
- Item Management (CRUD operations)
- Responsive UI using Bootstrap
- Entity Framework Core for data management

## Prerequisites

- .NET 9.0 SDK
- SQL Server (LocalDB or higher)
- Visual Studio 2022 or VS Code

## Getting Started

1. Clone the repository
2. Navigate to the project directory
3. Update the connection string in `appsettings.json` if needed
4. Run the following commands:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

## Project Structure

```
InventoryManagementSystem/
│
├─ Controllers/
│   ├─ AdminController.cs
│   ├─ CategoryController.cs
│   ├─ HomeController.cs
│   └─ ItemController.cs
│
├─ Data/
│   └─ ApplicationDbContext.cs
│
├─ Models/
│   ├─ Category.cs
│   ├─ ErrorViewModel.cs
│   └─ Item.cs
│
├─ Views/
│   ├─ Shared/
│   │   └─ _Layout.cshtml
│   ├─ Admin/
│   │   └─ Login.cshtml
│   ├─ Category/
│   │   ├─ Create.cshtml
│   │   ├─ Edit.cshtml
│   │   └─ Index.cshtml
│   └─ Item/
       ├─ Create.cshtml
       ├─ Edit.cshtml
       └─ Index.cshtml
```


## Features in Detail

### Category Management
- View all categories
- Add new categories
- Edit existing categories
- Delete categories

### Item Management
- View all items with their categories
- Add new items
- Edit existing items
- Delete items
- Track item quantities

### Admin Authentication
- Secure admin login
- Protected routes with authorization

## Technologies Used

- ASP.NET Core 9.0
- Entity Framework Core
- SQL Server
- Bootstrap 5
- jQuery
- ASP.NET Core Identity

## License

This project is licensed under the MIT License.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
Run these commands in your project's terminal:

```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore

```

Run Migrations
This will create the database tables based on the Models.
```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Run the Project
```
dotnet run
```
```
Open your browser and navigate to the port listed in the terminal (e.g., http://localhost:5119).
```
Usage

Admin Login (Hardcoded)

For this demo, the login is hard-coded in the AdminController.
```
Username: admin
Password: admin123
```
### Category Management

- Navigate to /Category (or click "Categories" in the sidebar). From here, you can:

- Add new categories.

- Edit existing category names.

- Delete categories.
- Categories are used in the "Create Item" form.

### Item Management

- Navigate to /Item (or click "Items" in the sidebar). 

From here, you can:

- Add new items.

- Edit existing items.

- Delete items.

- Assign each item to a category, set its price, quantity, and description.


### Setup Screenshots & Demo

Here’s a visual guide to the modern UI of the Inventory Management System:
```
1. Home / Dashboard
```
![alt text](images/image.png)
```
2. Category Management
```

# Category Index
![alt text](images/image-2.png)

# Create Category
![alt text](images/image-1.png)
# Edit Category
![alt text](images/image-3.png)
```
3. Item Management
```
# Item Index
![alt text](images/image-5.png)
# Create Item
![alt text](images/image-4.png)
# Edit Item
![alt text](images/image-6.png)


# Credits

- ASP.NET Core MVC
- Bootstrap 5
- Pomelo EF Core Provider for MySQL
- Icons: Bootstrap Icons