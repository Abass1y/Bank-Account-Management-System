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

-- Insert sample accounts if empty
IF (SELECT COUNT(*) FROM Accounts) = 0
BEGIN
    INSERT INTO Accounts (FullName, Balance, CreatedDate) VALUES ('John Doe', 5000.00, DATEADD(month, -2, GETDATE()));
    INSERT INTO Accounts (FullName, Balance, CreatedDate) VALUES ('Jane Smith', 12500.50, DATEADD(month, -1, GETDATE()));
    INSERT INTO Accounts (FullName, Balance, CreatedDate) VALUES ('Alice Johnson', 7000.00, GETDATE());

    -- Insert sample transactions
    INSERT INTO Transactions (AccountID, Type, Amount, Date) VALUES (1, 'Deposit', 5000.00, DATEADD(month, -2, GETDATE()));
    INSERT INTO Transactions (AccountID, Type, Amount, Date) VALUES (2, 'Deposit', 12500.50, DATEADD(month, -1, GETDATE()));
    INSERT INTO Transactions (AccountID, Type, Amount, Date) VALUES (3, 'Deposit', 7000.00, GETDATE());
    INSERT INTO Transactions (AccountID, Type, Amount, Date) VALUES (1, 'Withdraw', 200.00, DATEADD(day, -5, GETDATE()));
    INSERT INTO Transactions (AccountID, Type, Amount, Date) VALUES (2, 'Withdraw', 1000.00, DATEADD(day, -2, GETDATE()));
END
