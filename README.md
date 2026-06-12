Restaurant Management System

A desktop-based Restaurant Management System developed using C# Windows Forms and SQL Server. The system provides separate interfaces for Admin and Customers, allowing efficient restaurant operations such as food management, order processing, customer management, and sales tracking.

🚀 Features

### Admin Panel
- Admin Login
- Manage Foods
  - Add Food
  - Update Food
  - Delete Food
  - Change Food Availability Status
- Manage Customers
  - Add Customer
  - Update Customer Information
  - Delete Customer
- Admin Profile Management
- Daily Sales Dashboard
- View Restaurant Sales Data

### Customer Panel
- Customer Registration & Login
- View Profile
- Update Profile
- View Available Food Menu
- Place Food Orders
- Automatic Total Price Calculation
- View Order History in Dashboard

## 🛠️ Technologies Used

- C#
- .NET Windows Forms (WinForms)
- Microsoft SQL Server
- ADO.NET
- Visual Studio

## 🗄️ Database

Main Tables:

- LoginTable
- AdminManageFoods
- CustomerOrders

## 📌 Concepts Implemented

- Object-Oriented Programming (OOP)
- CRUD Operations
- Event-Driven Programming
- Database Connectivity using ADO.NET
- Form Navigation
- Data Validation
- SQL Queries
- DataGridView Integration

## ⚙️ Installation

1. Clone the repository

```bash
git clone https://github.com/yourusername/RestaurantManagementSystem.git
```

2. Open the project in Visual Studio

3. Create a SQL Server database named:

```sql
RestaurantSystemDB
```

4. Execute the required SQL scripts to create tables

5. Update the connection string if necessary

```csharp
Data Source=.\SQLEXPRESS;
Initial Catalog=RestaurantSystemDB;
Integrated Security=True;
TrustServerCertificate=True
```

6. Run the project

## Author

Afif Ahmad Shofal

American International University-Bangladesh (AIUB)

Department of Computer Science and Engineering
