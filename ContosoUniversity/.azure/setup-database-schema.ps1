# Apply Database Schema to Azure SQL Database
# This script helps you initialize the database schema using Entity Framework migrations

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "ContosoUniversity - Database Schema Setup" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

# Check if Azure CLI is installed
Write-Host "Checking prerequisites..." -ForegroundColor Yellow
try {
    $azVersion = az --version 2>$null
    Write-Host "? Azure CLI is installed" -ForegroundColor Green
} catch {
    Write-Host "? Azure CLI is not installed" -ForegroundColor Red
    Write-Host "Please install from: https://aka.ms/installazurecliwindows" -ForegroundColor Yellow
    exit 1
}

# Check if logged in to Azure
Write-Host "Checking Azure login status..." -ForegroundColor Yellow
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account) {
    Write-Host "? Not logged in to Azure" -ForegroundColor Red
    Write-Host "Logging in..." -ForegroundColor Yellow
    az login
    $account = az account show | ConvertFrom-Json
}

Write-Host "? Logged in as: $($account.user.name)" -ForegroundColor Green
Write-Host ""

# Read connection string from appsettings.json
Write-Host "Reading connection string from appsettings.json..." -ForegroundColor Yellow
$appsettingsPath = "appsettings.json"

if (-not (Test-Path $appsettingsPath)) {
    Write-Host "? appsettings.json not found!" -ForegroundColor Red
    Write-Host "Please run this script from the ContosoUniversity project directory." -ForegroundColor Yellow
    exit 1
}

try {
    $appsettings = Get-Content $appsettingsPath | ConvertFrom-Json
    $connectionString = $appsettings.ConnectionStrings.DefaultConnection

    if ($connectionString -like "*<your-server-name>*" -or $connectionString -like "*<your-database-name>*") {
        Write-Host "? Connection string contains placeholders" -ForegroundColor Red
        Write-Host "Please update appsettings.json with your actual Azure SQL Server details." -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Current connection string:" -ForegroundColor Yellow
        Write-Host $connectionString -ForegroundColor White
        Write-Host ""
        Write-Host "You need to replace:" -ForegroundColor Yellow
        Write-Host "  <your-server-name> with your actual SQL Server name" -ForegroundColor White
        Write-Host "  <your-database-name> with your actual database name (usually 'ContosoUniversity')" -ForegroundColor White
        exit 1
    }

    Write-Host "? Connection string found" -ForegroundColor Green
    Write-Host "Connection: $connectionString" -ForegroundColor White
    Write-Host ""
} catch {
    Write-Host "? Failed to read appsettings.json: $_" -ForegroundColor Red
    exit 1
}

# Check if EF Core tools are installed
Write-Host "Checking for Entity Framework Core tools..." -ForegroundColor Yellow
try {
    $efVersion = dotnet ef --version 2>$null
    Write-Host "? Entity Framework Core tools installed: $efVersion" -ForegroundColor Green
} catch {
    Write-Host "! Entity Framework Core tools not installed" -ForegroundColor Yellow
    Write-Host "Installing EF Core tools..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    Write-Host "? EF Core tools installed" -ForegroundColor Green
}
Write-Host ""

# Check if migrations exist
Write-Host "Checking for existing migrations..." -ForegroundColor Yellow
$migrationsPath = "Migrations"

if (Test-Path $migrationsPath) {
    $migrationFiles = Get-ChildItem -Path $migrationsPath -Filter "*.cs" | Measure-Object
    if ($migrationFiles.Count -gt 0) {
        Write-Host "? Found $($migrationFiles.Count) migration file(s)" -ForegroundColor Green
    } else {
        Write-Host "! No migration files found in Migrations folder" -ForegroundColor Yellow
    }
} else {
    Write-Host "! Migrations folder does not exist" -ForegroundColor Yellow
    Write-Host "Creating initial migration..." -ForegroundColor Yellow

    try {
        dotnet ef migrations add InitialCreate
        Write-Host "? Initial migration created" -ForegroundColor Green
    } catch {
        Write-Host "? Failed to create migration: $_" -ForegroundColor Red
        exit 1
    }
}
Write-Host ""

# Confirm before applying migrations
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Ready to apply migrations to Azure SQL Database" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "This will:" -ForegroundColor Yellow
Write-Host "  1. Connect to your Azure SQL Database using Managed Identity" -ForegroundColor White
Write-Host "  2. Create or update the database schema" -ForegroundColor White
Write-Host "  3. Initialize seed data (if configured)" -ForegroundColor White
Write-Host ""

$confirm = Read-Host "Continue? (Y/N)"
if ($confirm -ne 'Y' -and $confirm -ne 'y') {
    Write-Host "Operation cancelled." -ForegroundColor Yellow
    exit
}

# Apply migrations
Write-Host ""
Write-Host "Applying migrations to database..." -ForegroundColor Yellow
Write-Host "This may take a few moments..." -ForegroundColor White
Write-Host ""

try {
    dotnet ef database update --verbose
    Write-Host ""
    Write-Host "? Database schema updated successfully!" -ForegroundColor Green
} catch {
    Write-Host ""
    Write-Host "? Failed to apply migrations: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting tips:" -ForegroundColor Yellow
    Write-Host "  1. Ensure you're logged in to Azure: az login" -ForegroundColor White
    Write-Host "  2. Verify your connection string in appsettings.json" -ForegroundColor White
    Write-Host "  3. Check firewall rules allow your IP address" -ForegroundColor White
    Write-Host "  4. Verify Azure AD admin is configured on the SQL Server" -ForegroundColor White
    exit 1
}

# Verify database
Write-Host ""
Write-Host "Verifying database schema..." -ForegroundColor Yellow
try {
    # Try to list migrations
    dotnet ef migrations list
    Write-Host ""
    Write-Host "? Database schema verification complete" -ForegroundColor Green
} catch {
    Write-Host "! Could not verify database schema" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "DATABASE SETUP COMPLETE!" -ForegroundColor Green
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Run your application: dotnet run" -ForegroundColor White
Write-Host "  2. The database will be automatically seeded on first run (DbInitializer.cs)" -ForegroundColor White
Write-Host "  3. Navigate to https://localhost:5001 to test the application" -ForegroundColor White
Write-Host ""
Write-Host "Database Information:" -ForegroundColor Cyan
Write-Host "  Connection: $connectionString" -ForegroundColor White
Write-Host ""

# Offer to run the application
$runApp = Read-Host "Would you like to run the application now? (Y/N)"
if ($runApp -eq 'Y' -or $runApp -eq 'y') {
    Write-Host ""
    Write-Host "Starting application..." -ForegroundColor Green
    dotnet run
}
