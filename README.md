# Flame Bites – Restaurant Management System

A desktop-based restaurant management application developed using C#
Windows Forms and Microsoft SQL Server. It provides separate interfaces
for administrators and customers to manage food items, process orders,
manage customer records, and track sales.

Developed as an academic course project for **Object-Oriented
Programming 2 (OOP 2)** at American International University-Bangladesh
(AIUB).

## Features

### Admin Panel

- Admin login and profile management
- Add, update, and delete food items
- Change food availability status
- Add, update, and delete customer records
- Daily sales dashboard and restaurant sales data

### Customer Panel

- Customer registration and login
- View and update profile
- Browse available food items
- Place food orders
- Automatic total price calculation
- View order history in the dashboard

## Technologies Used

- C#
- .NET Windows Forms (WinForms)
- Microsoft SQL Server
- ADO.NET
- Visual Studio

## Database

The SQL Server database backup is located in the `Database_Backup`
folder.

Main tables:

- `LoginTable`
- `AdminManageFoods`
- `CustomerOrders`

## Concepts Implemented

- Object-Oriented Programming (OOP)
- CRUD operations
- Event-driven programming
- Database connectivity using ADO.NET
- Form navigation and data validation
- SQL queries
- DataGridView integration

## Installation and Setup

### 1. Download the project

Clone this repository using its GitHub Code menu, or download and
extract the ZIP file.

### 2. Restore the database

1.  Open SQL Server Management Studio (SSMS) and connect to your SQL
    Server instance.
2.  Right-click **Databases** and select **Restore Database**.
3.  Select **Device**, browse for the `.bak` file in `Database_Backup`,
    and add it.
4.  Set the destination database name to `RestaurantSystemDB`.
5.  If necessary, adjust the destination data and log file paths under
    **Files**.
6.  Click **OK** to restore the database. Use a SQL Server version
    compatible with the backup.

### 3. Configure the connection string

Open `Login_Form.slnx` in Visual Studio. Restore any required NuGet
packages and ensure the .NET desktop development workload is installed.

Update the application’s database connection string if necessary.
Example for a local SQL Server Express instance using Windows
authentication:

``` text
Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True;
```

Adjust the server and database names to match your installation. Do not
commit private credentials.

### 4. Run the application

Build the solution and press `F5` in Visual Studio to start the
application.

## Author

**Afif Ahmad Shofal**  
Department of Computer Science and Engineering  
American International University-Bangladesh (AIUB)  
Course: Object-Oriented Programming 2 (OOP 2)

## License

Copyright © 2026 Afif Ahmad Shofal. All rights reserved.

This project is published for portfolio, academic reference, and
demonstration purposes. See the [LICENSE](LICENSE) file for usage
restrictions.
