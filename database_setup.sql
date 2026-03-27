-- database_setup.sql

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(20) NOT NULL -- 'Admin' or 'Employee'
);

CREATE TABLE Accounts (
    AccountID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Balance DECIMAL(18,2) NOT NULL CHECK(Balance >= 0),
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Transactions (
    TransactionID INT PRIMARY KEY IDENTITY(1,1),
    AccountID INT NOT NULL,
    Type NVARCHAR(20) NOT NULL, -- 'Deposit', 'Withdraw', 'Transfer'
    Amount DECIMAL(18,2) NOT NULL,
    Date DATETIME DEFAULT GETDATE(),
    FOREIGN KEY(AccountID) REFERENCES Accounts(AccountID)
);

-- Insert default admin user if it doesn't exist.
-- password is 'admin' (hash in SHA-256)
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, PasswordHash, Role) 
    VALUES ('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Admin');
END
