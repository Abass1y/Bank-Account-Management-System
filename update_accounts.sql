-- Add comprehensive customer info to Accounts table
ALTER TABLE Accounts ADD Username NVARCHAR(50) NULL;
ALTER TABLE Accounts ADD PasswordHash NVARCHAR(256) NULL;
ALTER TABLE Accounts ADD Email NVARCHAR(100) NULL;
ALTER TABLE Accounts ADD PhoneNumber NVARCHAR(20) NULL;
ALTER TABLE Accounts ADD Address NVARCHAR(255) NULL;

GO
