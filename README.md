# Bank Account Management System

## Overview
This is a comprehensive Bank Account Management System built using **VB.NET**, **Windows Forms**, and **SQL Server (LocalDB)**. It adheres to a strict 3-Layer Architecture (Presentation, Business Logic, and Data Access Layers) and applies Object-Oriented Programming (OOP) principles.

## Features
- **Authentication**: Secure login with SHA-256 hashed passwords.
- **Role-based Access**: Differentiates between 'Admin' and 'Employee' logic boundaries.
- **Account Management**: Create, update, delete, and view bank accounts.
- **Transactions**: Process Deposits, Withdrawals, and inter-account Transfers safely.
- **History**: Search transaction logs using Account ID and Date Ranges.
- **Security**: Parameterized SQL queries to prevent SQL Injection.

## Prerequisites
- .NET 8.0 SDK (or later) or .NET 6.0 SDK based on your installation.
- Visual Studio 2022 or VS Code.
- LocalDB installed with SQL Server Express (Usually comes by default with Visual Studio's Data storage and processing workload).

## How to Run

### Option 1: Using Visual Studio
1. Open the `.vbproj` file in Visual Studio.
2. Ensure the startup object/form is set to `Presentation.LoginForm`.
3. Press `F5` to build and run the application.
4. The database (`BankAccountSystem`) and tables will automatically be initialized on the first run via `DatabaseHelper`.

### Option 2: Using the Command Line (.NET CLI)
1. Open up a terminal/command prompt.
2. Navigate to the project root directory where `BankAccountManagement.vbproj` is located.
3. Run the following command:
   ```bash
   dotnet run
   ```
4. The application will start and initialize the database if it isn't already created.

## Default Credentials
Upon the first run, the database is seeded with a default Admin account:
- **Username**: admin
- **Password**: admin

## Database Architecture
The application uses SQL Server (LocalDB) to store data locally. The schema is stored in `database_setup.sql` which the application executes automatically on first launch if the `BankAccountSystem` database does not exist.

**Tables Included:**
1. `Users`: Stores login credentials and roles.
2. `Accounts`: Stores basic account information and balance.
3. `Transactions`: Logs all money activities linked to an Account.
