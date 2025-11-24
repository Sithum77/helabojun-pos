# HelaBojun – Restaurant POS & Management System

A role-based desktop Point-of-Sale (POS) and restaurant operations management application built with **C# (.NET Framework 4.8 Windows Forms)** and **MySQL**, structured using a layered **Repository & Service architecture** with automated **iTextSharp PDF** receipt and analytics reporting.

## Key Features

### Role-Based Dashboards
- **Cashier Dashboard (`CashierDashboard`):** Interactive POS billing interface with menu selection, live quantity and line-total calculation, in-memory order cart management, transactional order recording, and instant **PDF receipt generation** (`iTextSharp`).
- **Manager Dashboard (`ManagerDashboard`):** Full CRUD and search capabilities for food menu items (`fid`, `fname`, `fprice`) and direct navigation to sales analytics.
- **Admin Dashboard (`AdminDashboard`):** System user administration supporting user creation, updates, deletion, and search across roles (`Admin`, `Manager`, `Cashier`).

### Sales Analytics & Reporting
- **7-Day Revenue Analytics (`ChartsDashboard`):** Visual column chart displaying daily revenue trends over the last 7 days alongside an hourly income breakdown PDF export.
- **Top-Selling Items Tracker (`MostSellingDashboard`):** Real-time column chart highlighting daily best-selling food items by quantity and total daily revenue with one-click PDF report export.

## Tech Stack
- **Language & Framework:** C#, .NET Framework 4.8 (Windows Forms)
- **Architecture:** Layered Architecture (Models, Repositories, Services, UI Forms)
- **Database:** MySQL (`MySql.Data`)
- **Reporting:** iTextSharp (PDF Receipts & Sales Reports), System.Windows.Forms.DataVisualization (Charts)

## Local Setup Instructions

1. Clone the repository:
   ```bash
   git clone [https://github.com/Sithum77/helabojun-pos.git](https://github.com/Sithum77/helabojun-pos.git)
   cd helabojun-pos
   ```
2. Import the database schema and seed data into MySQL (XAMPP / MySQL Server):
   - Create a database named `helabojunsystem` and import `database/helabojun.sql`.
   - Verify the connection string in `helabojunapp/DB.cs` (`server=localhost;database=helabojunsystem;uid=root;pwd=;`).
3. Open `helabojunapp.sln` in Visual Studio, restore NuGet packages (`MySql.Data`, `iTextSharp`), build the solution, and run (`F5`).

### Demo Credentials
- **Admin:** `admin` | **Password:** `admin123`
- **Manager:** `pawan` | **Password:** `123`
- **Cashier:** `cash` | **Password:** `123`
