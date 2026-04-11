# Bank Account Management System

## Overview
This is a professional-grade Bank Account Management System built using **VB.NET**, **Windows Forms**, and **SQL Server (LocalDB)**. It follows a clean 3-Layer Architecture (Presentation, Business Logic, and Data Access Layers) to ensure high scalability, maintenance, and security.

## New Features (v2.0)
- **Advanced Billing Module**: 
    - Admins can issue official bills (Utility, Internet, Maintenance) to customers.
    - Customers can track their unpaid bills and pay by unique **Bill ID**.
- **Enhanced Loan System**: 
    - Admin approval workflow for requested loans.
    - Automatic balance injection upon loan approval labeled as **"Loan Payout"**.
- **Refined Security**: Complete migration to **Parameterized Queries** and **SHA-256 Hashing** for all modules.
- **Robust Database Initialization**: Self-healing database that automatically updates itself if tables (like `Bills` or `Loans`) are missing.

## Core Features
- **Authentication**: Secure login with Role-based Access (Admin, Employee, Customer).
- **Account Management**: Create, update, and cascading delete for bank accounts (deletes history/loans automatically).
- **Transactions**: Process Deposits, Withdrawals, and inter-account Transfers safely.
- **Reporting**: Advanced history search using Date Ranges and Transaction Types.

## Prerequisites
- .NET 8.0 SDK / .NET 10.0 (Windows version).
- Visual Studio 2022 or VS Code.
- SQL Server LocalDB (Standard with Visual Studio installation).

## How to Run

### Command Line (.NET CLI)
1. Open a terminal in the project root.
2. Run the command:
   ```powershell
   dotnet run
   ```
3. The application will launch. The database `BankAccountSystem` will be created and initialized automatically on the first run.

## Default Credentials
For initial access, use the seeded administrator account:
- **Username**: `admin`
- **Password**: `admin`

## Database Architecture
The system uses **SQL Server (LocalDB)** with a relational schema:
1. `Users`: System administrators and bank staff.
2. `Accounts`: Customer financial profiles and balances.
3. `Transactions`: Comprehensive audit log for all money movements.
4. `Loans`: Tracking for loan requests, amounts, and statuses.
5. `Bills`: Management of utility and service invoices issued to customers.

## Developer Support
Created and maintained as a part of the Advanced Banking Software project.
