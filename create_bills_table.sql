-- create_bills_table.sql
-- Check if table exists before creating
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Bills]') AND type in (N'U'))
BEGIN
    CREATE TABLE Bills (
        BillID INT PRIMARY KEY IDENTITY(1001,1),
        CustomerID INT NOT NULL,
        BillType NVARCHAR(50) NOT NULL, -- 'Internet', 'Electricity', 'Water', 'Other'
        Amount DECIMAL(18,2) NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Unpaid', -- 'Unpaid', 'Paid'
        Description NVARCHAR(255),
        IssueDate DATETIME DEFAULT GETDATE(),
        DueDate DATETIME,
        FOREIGN KEY(CustomerID) REFERENCES Accounts(AccountID)
    );
END
