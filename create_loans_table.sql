-- Create Loans table
CREATE TABLE Loans (
    LoanID INT PRIMARY KEY IDENTITY(1,1),
    AccountID INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Pending', -- 'Pending', 'Approved', 'Rejected'
    RequestDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY(AccountID) REFERENCES Accounts(AccountID)
);

GO
