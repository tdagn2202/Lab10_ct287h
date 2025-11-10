-- MySQL Database Setup Script
-- HRStaffManagement Database

-- Create Database
CREATE DATABASE IF NOT EXISTS HRStaffDB
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE HRStaffDB;

-- Drop table if exists (for clean setup)
DROP TABLE IF EXISTS Staffs;

-- Create Staffs Table
CREATE TABLE Staffs (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    StaffId VARCHAR(20) NOT NULL UNIQUE,
    StaffName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber VARCHAR(20) NOT NULL,
    StartingDate DATE NOT NULL,
    PhotoPath VARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    INDEX idx_staffid (StaffId),
    INDEX idx_email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert Sample Data
INSERT INTO Staffs (StaffId, StaffName, Email, PhoneNumber, StartingDate, CreatedAt) VALUES
('S001', 'John Doe', 'john.doe@company.com', '+1-555-123-4567', '2023-01-15', NOW()),
('S002', 'Jane Smith', 'jane.smith@company.com', '(555) 234-5678', '2023-03-20', NOW()),
('S003', 'Michael Johnson', 'michael.j@company.com', '555-345-6789', '2023-05-10', NOW()),
('S004', 'Emily Brown', 'emily.brown@company.com', '+1-555-456-7890', '2023-07-01', NOW()),
('S005', 'David Wilson', 'david.wilson@company.com', '(555) 567-8901', '2023-09-15', NOW());

-- Verify Data
SELECT * FROM Staffs;

-- Entity Framework Core Migration Commands (Run in Package Manager Console or Terminal)
/*
# Navigate to the Infrastructure project directory
cd HRStaffManagement.Infrastructure

# Add initial migration
dotnet ef migrations add InitialCreate --startup-project ../HRStaffManagement.Web --context ApplicationDbContext

# Update database
dotnet ef database update --startup-project ../HRStaffManagement.Web --context ApplicationDbContext

# If you need to remove the last migration
dotnet ef migrations remove --startup-project ../HRStaffManagement.Web --context ApplicationDbContext
*/

-- Performance Optimization Queries
-- Check table indexes
SHOW INDEX FROM Staffs;

-- Analyze table performance
ANALYZE TABLE Staffs;

-- Get table statistics
SELECT 
    TABLE_NAME,
    TABLE_ROWS,
    AVG_ROW_LENGTH,
    DATA_LENGTH,
    INDEX_LENGTH,
    (DATA_LENGTH + INDEX_LENGTH) AS total_size
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'HRStaffDB' AND TABLE_NAME = 'Staffs';

-- Backup command (run from command line)
-- mysqldump -u root -p HRStaffDB > hrstaff_backup.sql

-- Restore command (run from command line)  
-- mysql -u root -p HRStaffDB < hrstaff_backup.sql