# Quick Fix Script - Grant Database Access to Container App
# This script creates the database user for the Container App's Managed Identity

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Granting Database Access to Container App" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Variables
$serverName = "sql-contosouniversity-7036.database.windows.net"
$databaseName = "ContosoUniversity"
$containerAppName = "ca-contosouniversity"

Write-Host "Server: $serverName" -ForegroundColor Yellow
Write-Host "Database: $databaseName" -ForegroundColor Yellow
Write-Host "Container App User: $containerAppName" -ForegroundColor Yellow
Write-Host ""

# Check if SqlServer module is installed
Write-Host "Checking for SqlServer PowerShell module..." -ForegroundColor Yellow
if (-not (Get-Module -ListAvailable -Name SqlServer)) {
    Write-Host "SqlServer module not found. Installing..." -ForegroundColor Yellow
    try {
        Install-Module -Name SqlServer -Scope CurrentUser -Force -AllowClobber
        Write-Host "? SqlServer module installed successfully!" -ForegroundColor Green
    }
    catch {
        Write-Host "? Failed to install SqlServer module." -ForegroundColor Red
        Write-Host "Please install manually: Install-Module -Name SqlServer" -ForegroundColor Red
        Write-Host ""
        Write-Host "Alternatively, use Azure Portal Query Editor:" -ForegroundColor Yellow
        Write-Host "1. Go to portal.azure.com" -ForegroundColor White
        Write-Host "2. Navigate to SQL Databases > ContosoUniversity > Query editor" -ForegroundColor White
        Write-Host "3. Login with Azure AD" -ForegroundColor White
        Write-Host "4. Execute the SQL script from .azure/grant-sql-access.sql" -ForegroundColor White
        exit 1
    }
}
else {
    Write-Host "? SqlServer module is available" -ForegroundColor Green
}

Write-Host ""
Write-Host "Getting Azure access token..." -ForegroundColor Yellow

try {
    $token = az account get-access-token --resource https://database.windows.net --query accessToken -o tsv

    if ([string]::IsNullOrEmpty($token)) {
        throw "Failed to get access token"
    }

    Write-Host "? Access token obtained" -ForegroundColor Green
}
catch {
    Write-Host "? Failed to get access token" -ForegroundColor Red
    Write-Host "Make sure you're logged in: az login" -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "Executing SQL to create database user..." -ForegroundColor Yellow
Write-Host ""

$sql = @"
-- Create database user for Container App's Managed Identity
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = '$containerAppName')
BEGIN
    CREATE USER [$containerAppName] FROM EXTERNAL PROVIDER;
    PRINT 'User created successfully';
END
ELSE
BEGIN
    PRINT 'User already exists';
END

-- Grant necessary permissions
ALTER ROLE db_datareader ADD MEMBER [$containerAppName];
ALTER ROLE db_datawriter ADD MEMBER [$containerAppName];
ALTER ROLE db_ddladmin ADD MEMBER [$containerAppName];

PRINT 'Permissions granted successfully';

-- Verify the user
SELECT name, type_desc, authentication_type_desc
FROM sys.database_principals
WHERE name = '$containerAppName';
"@

try {
    Write-Host "SQL Script:" -ForegroundColor Cyan
    Write-Host $sql -ForegroundColor Gray
    Write-Host ""

    $result = Invoke-Sqlcmd -ServerInstance $serverName `
                           -Database $databaseName `
                           -AccessToken $token `
                           -Query $sql `
                           -Verbose

    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "? SUCCESS! Database access granted!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""

    if ($result) {
        Write-Host "User Details:" -ForegroundColor Cyan
        $result | Format-Table -AutoSize
    }

    Write-Host ""
    Write-Host "Next Steps:" -ForegroundColor Yellow
    Write-Host "1. Wait 30-60 seconds for the container to restart" -ForegroundColor White
    Write-Host "2. Check application logs:" -ForegroundColor White
    Write-Host "   az containerapp logs show --name ca-contosouniversity --resource-group rg-contosouniversity --follow" -ForegroundColor Gray
    Write-Host "3. Test your application:" -ForegroundColor White
    Write-Host "   https://ca-contosouniversity.ambitiousstone-bcd5b36a.canadacentral.azurecontainerapps.io" -ForegroundColor Gray
    Write-Host ""
}
catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "? Error executing SQL" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error details:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Please use Azure Portal Query Editor instead:" -ForegroundColor Yellow
    Write-Host "1. Go to: https://portal.azure.com" -ForegroundColor White
    Write-Host "2. Navigate to: SQL Databases > ContosoUniversity > Query editor" -ForegroundColor White
    Write-Host "3. Login with Azure AD authentication" -ForegroundColor White
    Write-Host "4. Execute the SQL script from: .azure/grant-sql-access.sql" -ForegroundColor White
    Write-Host ""
    Write-Host "See .azure/FIX-DATABASE-ACCESS.md for detailed instructions" -ForegroundColor Cyan
    exit 1
}
