# iPhone Shop System

A Windows Forms desktop application (C#, .NET Framework 4.7.2) for managing an iPhone shop: stock, sales, billing and users. Data is stored in MySQL.

## Screenshots

| | |
|---|---|
| ![Login](screenshots/login.png) | ![Admin dashboard](screenshots/admin-dashboard.png) |
| ![Manager dashboard](screenshots/manager-dashboard.png) | ![Cashier](screenshots/cashier.png) |
| ![Inventory](screenshots/inventory.png) | ![Sales analytics](screenshots/analytics.png) |

(Sample data only.)

## Features

| Role | What they can do |
|------|------------------|
| **Admin** | Dashboard (stock, today's sales, low stock, users), manage users, manage inventory (add / update / delete, phone images, search by model or IMEI) |
| **Manager** | Dashboard with stock charts and totals, stock control (edit / delete), sales analytics with CSV export |
| **Cashier** | Search stock, view phone image, build a cart, checkout (stock is reduced safely in one transaction) and save a text invoice |

Other details:
- Passwords are stored as PBKDF2 hashes. Old plain-text passwords are upgraded automatically on the first successful login.
- Checkout is all-or-nothing and cannot sell more than the stock available.
- Low stock means 5 or fewer units.
- Invoices are saved to `Documents\IPhone_Invoices`.

## Requirements

- Windows with Visual Studio 2019 or later (.NET Framework 4.7.2 targeting pack)
- MySQL or MariaDB (for example XAMPP)
- NuGet packages (restored automatically by Visual Studio): MySql.Data, Guna.UI2.WinForms

## Setup

1. Start MySQL.
2. Create the database and tables:
   ```
   mysql -u root < database.sql
   ```
3. Check the connection string in `App.config` (default: `localhost`, user `root`, empty password):
   ```xml
   <add name="iphone_shop_db" connectionString="server=localhost;database=iphone_shop_db;uid=root;pwd=;" ... />
   ```
4. Open `IPhoneShopSystem.sln` in Visual Studio, restore NuGet packages and press **F5**.

## First login

`database.sql` creates one account: username `admin`, password `admin123`. Log in, then create your own users in **Manage Users** and change this password.

## Project structure

| File | Purpose |
|------|---------|
| `Form1.cs` | Login screen, opens the dashboard for the user's role |
| `AdminForm.cs`, `ManagerForm.cs`, `CashierForm.cs` | Role dashboards |
| `ManageUsersForm.cs`, `ManageInventoryForm.cs` | Admin tools |
| `StockControlForm.cs`, `AnalyticsForm.cs` | Manager tools |
| `Db.cs` | Connection string and password hashing |
| `database.sql` | Database schema and first account |

## Notes

- `App.config` holds the database password. Do not commit real production credentials.
- This project was built as a university C# coursework project.
