# PsCafe Management System

A desktop café management system built using C# (WinForms) and SQL Server.

## 🚀 Features

- 🔐 User Login System
- 🖥 Room Reservation Management
- ⏱ Timer for room sessions
- 🛒 Order Items (Drinks & Products)
- 💰 Automatic Total Price Calculation
- 📊 Order & Room Status Tracking
- 🖥 **Windows Registry**: Read, write, and manage registry keys and values.
- 📜 **Windows Event Log**: Create and write custom events to the Windows Event Log.    
- ### 🔐 User Roles & Privileges
The system supports role-based access control:

- 🛠 Admin:
  - Manage users
  - Manage rooms
  - Manage products
  - View reports
  - Full system control

- 👨‍💼 Employee:
  - Start/Finish room reservations
  - Add order items
  - View orders
  - View total price
  - Complete payments
## 🏗 Technologies Used

- C#
- WinForms
- SQL Server
- ADO.NET
- 3-Tier Architecture (Presentation - Business - Data Access)

## 🧠 System Architecture

- PsCafe_Project → UI Layer
- PsCafe_Bussiness → Business Logic Layer
- PsCafe_DataAccess → Database Layer

## 🗄 Database

The system uses SQL Server with the following main tables:

- Users
- Rooms
- Orders
- OrderItems
- Products

## ▶ How To Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Restore the database
4. Update connection string
5. Run the project

## 👨‍💻 Author

Mazen Eltelbany