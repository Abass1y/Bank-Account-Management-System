-- Run this script to update your existing Users table with new columns

ALTER TABLE Users ADD FullName NVARCHAR(100) NULL;
ALTER TABLE Users ADD Email NVARCHAR(100) NULL;
ALTER TABLE Users ADD PhoneNumber NVARCHAR(20) NULL;
ALTER TABLE Users ADD Address NVARCHAR(255) NULL;
ALTER TABLE Users ADD CanManageUsers BIT NOT NULL DEFAULT 0;
ALTER TABLE Users ADD CanManageAccounts BIT NOT NULL DEFAULT 0;
ALTER TABLE Users ADD CanPerformTransactions BIT NOT NULL DEFAULT 0;
ALTER TABLE Users ADD CanViewReports BIT NOT NULL DEFAULT 0;

GO

-- Give existing admins full permissions
UPDATE Users SET 
    FullName = 'Administrator', 
    CanManageUsers = 1, 
    CanManageAccounts = 1, 
    CanPerformTransactions = 1, 
    CanViewReports = 1 
WHERE Role = 'Admin';
