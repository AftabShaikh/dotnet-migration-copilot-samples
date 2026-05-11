-- ====================================================================================================
-- Grant Managed Identity Access to SQL Database
-- ====================================================================================================
-- This script grants the Azure Container App's Managed Identity access to the ContosoUniversity database
--
-- Prerequisites:
-- 1. You must be connected to the SQL Server as an Azure AD admin
-- 2. The Container App's Managed Identity must be enabled (Principal ID: 06eb1222-f043-4dd5-8810-4540af97c1e6)
--
-- How to run this script:
-- Option 1: Use Azure Portal Query Editor
--   1. Go to Azure Portal > SQL Databases > ContosoUniversity > Query editor
--   2. Login with Azure AD authentication
--   3. Paste and execute this script
--
-- Option 2: Use Azure Data Studio or SSMS
--   1. Connect to: sql-contosouniversity-7036.database.windows.net
--   2. Use Azure AD authentication
--   3. Select database: ContosoUniversity
--   4. Execute this script
-- ====================================================================================================

-- Create a user for the Container App's Managed Identity
CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER;
GO

-- Grant necessary permissions
ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity];
GO

-- Verify the user was created
SELECT name, type_desc, authentication_type_desc
FROM sys.database_principals
WHERE name = 'ca-contosouniversity';
GO

PRINT 'Managed Identity access granted successfully!';
PRINT 'User: ca-contosouniversity';
PRINT 'Roles: db_datareader, db_datawriter, db_ddladmin';
