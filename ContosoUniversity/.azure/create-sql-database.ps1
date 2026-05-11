# Azure SQL Database Setup Script for ContosoUniversity
# This script creates an Azure SQL Database with Managed Identity support

# ============================================================================
# CONFIGURATION - UPDATE THESE VALUES
# ============================================================================

# Basic Configuration
$resourceGroupName = "rg-contosouniversity"
$location = "eastus2"  # Change to your preferred region - Run .\.azure\find-available-regions.ps1 to see all options
# Common alternatives: eastus2, centralus, westus2, westus3, southcentralus, northeurope, westeurope
$sqlServerName = "sql-contosouniversity-$(Get-Random -Maximum 9999)"  # Must be globally unique
$databaseName = "ContosoUniversity"

# SQL Server Admin - Note: Your subscription requires Azure AD-only authentication
# SQL authentication (username/password) is disabled by policy
# This is a more secure configuration that uses Azure AD exclusively

# Your Azure AD user identity (for granting access)
$myEmailAddress = "your-email@yourdomain.com"  # UPDATE THIS!

# Database Configuration
$databaseEdition = "Basic"  # Options: Basic, Standard, Premium
$databaseServiceObjective = "Basic"  # Pricing tier

# ============================================================================
# SCRIPT EXECUTION
# ============================================================================

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Azure SQL Database Setup for ContosoUniversity" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

# Check if logged in to Azure
Write-Host "Checking Azure login status..." -ForegroundColor Yellow
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account) {
    Write-Host "Not logged in to Azure. Please login..." -ForegroundColor Red
    az login
    $account = az account show | ConvertFrom-Json
}

Write-Host "? Logged in as: $($account.user.name)" -ForegroundColor Green
Write-Host "? Subscription: $($account.name) ($($account.id))" -ForegroundColor Green
Write-Host ""

# Check if Microsoft.Sql resource provider is registered
Write-Host "Checking Microsoft.Sql resource provider..." -ForegroundColor Yellow
$sqlProvider = az provider show --namespace Microsoft.Sql 2>$null | ConvertFrom-Json

if ($sqlProvider.registrationState -ne "Registered") {
    Write-Host "? Microsoft.Sql resource provider is not registered!" -ForegroundColor Red
    Write-Host "Current status: $($sqlProvider.registrationState)" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "The resource provider needs to be registered before you can create SQL resources." -ForegroundColor Yellow
    Write-Host ""

    $registerNow = Read-Host "Would you like to register it now? This takes 1-2 minutes. (Y/N)"
    if ($registerNow -eq 'Y' -or $registerNow -eq 'y') {
        Write-Host ""
        Write-Host "Registering Microsoft.Sql resource provider..." -ForegroundColor Yellow
        Write-Host "Please wait, this may take 1-2 minutes..." -ForegroundColor White

        try {
            az provider register --namespace Microsoft.Sql --wait
            Write-Host "? Resource provider registered successfully!" -ForegroundColor Green
            Write-Host ""
        } catch {
            Write-Host "? Failed to register resource provider" -ForegroundColor Red
            Write-Host ""
            Write-Host "Please run this script to register:" -ForegroundColor Yellow
            Write-Host "  .\.azure\register-sql-provider.ps1" -ForegroundColor White
            Write-Host ""
            Write-Host "Or contact your subscription administrator for help." -ForegroundColor Yellow
            exit 1
        }
    } else {
        Write-Host ""
        Write-Host "Please register the resource provider first:" -ForegroundColor Yellow
        Write-Host "  .\.azure\register-sql-provider.ps1" -ForegroundColor White
        Write-Host ""
        Write-Host "Or run manually:" -ForegroundColor Yellow
        Write-Host "  az provider register --namespace Microsoft.Sql --wait" -ForegroundColor White
        exit 1
    }
} else {
    Write-Host "? Microsoft.Sql resource provider is registered" -ForegroundColor Green
}
Write-Host ""

# Confirm configuration
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Configuration Summary:" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Resource Group:    $resourceGroupName"
Write-Host "Location:          $location"
Write-Host "SQL Server:        $sqlServerName"
Write-Host "Database:          $databaseName"
Write-Host "Edition:           $databaseEdition"
Write-Host "Authentication:    Azure AD Only (enforced by subscription policy)"
Write-Host ""
Write-Host "IMPORTANT: Your subscription requires Azure AD-only authentication." -ForegroundColor Yellow
Write-Host "SQL Server username/password authentication is disabled by policy." -ForegroundColor Yellow
Write-Host "You will use your Azure AD identity to access the database." -ForegroundColor Yellow
Write-Host ""

$confirm = Read-Host "Continue with these settings? (Y/N)"
if ($confirm -ne 'Y' -and $confirm -ne 'y') {
    Write-Host "Setup cancelled." -ForegroundColor Red
    exit
}

# Step 1: Create Resource Group
Write-Host ""
Write-Host "Step 1: Creating Resource Group..." -ForegroundColor Yellow
$rgExists = az group exists --name $resourceGroupName
if ($rgExists -eq "true") {
    Write-Host "? Resource group '$resourceGroupName' already exists" -ForegroundColor Green
} else {
    az group create --name $resourceGroupName --location $location
    Write-Host "? Resource group created successfully" -ForegroundColor Green
}

# Step 2: Create Azure SQL Server with Azure AD-only authentication
Write-Host ""
Write-Host "Step 2: Creating Azure SQL Server (Azure AD-only authentication)..." -ForegroundColor Yellow

# Get current user info for Azure AD admin
$currentUser = az ad signed-in-user show | ConvertFrom-Json
$userObjectId = $currentUser.id

Write-Host "? Your Azure AD Object ID: $userObjectId" -ForegroundColor Green

try {
    # Create SQL Server with Azure AD-only authentication (no SQL auth)
    az sql server create `
        --name $sqlServerName `
        --resource-group $resourceGroupName `
        --location $location `
        --enable-ad-only-auth `
        --external-admin-principal-type User `
        --external-admin-name $currentUser.userPrincipalName `
        --external-admin-sid $userObjectId

    Write-Host "? SQL Server created successfully with Azure AD-only authentication" -ForegroundColor Green
} catch {
    Write-Host "? Failed to create SQL Server: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting tips:" -ForegroundColor Yellow
    Write-Host "  1. Ensure you're logged in with a valid Azure AD account: az login" -ForegroundColor White
    Write-Host "  2. Verify you have permissions to create SQL Servers in this subscription" -ForegroundColor White
    Write-Host "  3. Check if the SQL Server name is globally unique" -ForegroundColor White
    exit 1
}

# Step 3: Verify Azure AD Admin Configuration
Write-Host ""
Write-Host "Step 3: Verifying Azure AD Authentication..." -ForegroundColor Yellow

try {
    $adAdmin = az sql server ad-admin list `
        --resource-group $resourceGroupName `
        --server-name $sqlServerName | ConvertFrom-Json

    Write-Host "? Azure AD admin configured: $($adAdmin.login)" -ForegroundColor Green
} catch {
    Write-Host "! Warning: Could not verify Azure AD admin configuration" -ForegroundColor Yellow
}

# Step 4: Create Database
Write-Host ""
Write-Host "Step 4: Creating Database..." -ForegroundColor Yellow
try {
    az sql db create `
        --resource-group $resourceGroupName `
        --server $sqlServerName `
        --name $databaseName `
        --edition $databaseEdition `
        --service-objective $databaseServiceObjective

    Write-Host "? Database created successfully" -ForegroundColor Green
} catch {
    Write-Host "? Failed to create database: $_" -ForegroundColor Red
    exit 1
}

# Step 5: Configure Firewall Rules
Write-Host ""
Write-Host "Step 5: Configuring Firewall Rules..." -ForegroundColor Yellow

# Get your current public IP
Write-Host "Getting your public IP address..." -ForegroundColor Yellow
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
Write-Host "? Your IP: $myIp" -ForegroundColor Green

# Add firewall rule for your IP
try {
    az sql server firewall-rule create `
        --resource-group $resourceGroupName `
        --server $sqlServerName `
        --name "AllowMyIP" `
        --start-ip-address $myIp `
        --end-ip-address $myIp

    Write-Host "? Firewall rule created for your IP" -ForegroundColor Green
} catch {
    Write-Host "! Warning: Could not create firewall rule: $_" -ForegroundColor Yellow
}

# Allow Azure services
try {
    az sql server firewall-rule create `
        --resource-group $resourceGroupName `
        --server $sqlServerName `
        --name "AllowAllAzureServices" `
        --start-ip-address 0.0.0.0 `
        --end-ip-address 0.0.0.0

    Write-Host "? Azure services allowed to access SQL Server" -ForegroundColor Green
} catch {
    Write-Host "! Warning: Could not create Azure services firewall rule: $_" -ForegroundColor Yellow
}

# Step 6: Get Connection String
Write-Host ""
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "SETUP COMPLETE!" -ForegroundColor Green
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

# Build connection strings
$fqdn = "$sqlServerName.database.windows.net"
$managedIdentityConnectionString = "Server=tcp:$fqdn;Database=$databaseName;Authentication=Active Directory Default;TrustServerCertificate=True"

Write-Host "Connection String (Azure AD Authentication):" -ForegroundColor Yellow
Write-Host $managedIdentityConnectionString -ForegroundColor White
Write-Host ""

Write-Host "IMPORTANT: Authentication Information" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "SQL Server FQDN:     $fqdn"
Write-Host "Database Name:       $databaseName"
Write-Host "Authentication:      Azure AD Only (Managed Identity / Azure AD)"
Write-Host "Your AD Account:     $($currentUser.userPrincipalName)"
Write-Host ""
Write-Host "NOTE: SQL authentication (username/password) is DISABLED by policy." -ForegroundColor Yellow
Write-Host "You must use Azure AD authentication for all connections." -ForegroundColor Yellow
Write-Host ""

Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "1. Update appsettings.json with the Azure AD connection string" -ForegroundColor White
Write-Host "2. For local development, ensure you're logged in: az login" -ForegroundColor White
Write-Host "3. Run your Entity Framework migrations: dotnet ef database update" -ForegroundColor White
Write-Host "4. When deploying to Azure, configure a Managed Identity for your app service" -ForegroundColor White
Write-Host ""

# Save configuration to file
$configFile = ".azure/sql-database-config.txt"
$configContent = @"
Azure SQL Database Configuration
Generated: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")

Resource Group: $resourceGroupName
Location: $location
SQL Server: $sqlServerName
Database: $databaseName
FQDN: $fqdn

Authentication Type: Azure AD Only (enforced by subscription policy)
SQL Authentication: DISABLED by policy
Your Azure AD Account: $($currentUser.userPrincipalName)
Your Azure AD Object ID: $userObjectId

Connection String (Azure AD Authentication):
$managedIdentityConnectionString

Local Development:
1. Login to Azure: az login
2. Use the connection string above in appsettings.json
3. Your Azure AD identity will be used for authentication

Azure Deployment:
1. Enable Managed Identity on your App Service
2. Grant database permissions to the Managed Identity
3. Use the same connection string

Azure Portal Links:
Resource Group: https://portal.azure.com/#resource/subscriptions/$($account.id)/resourceGroups/$resourceGroupName
SQL Server: https://portal.azure.com/#resource/subscriptions/$($account.id)/resourceGroups/$resourceGroupName/providers/Microsoft.Sql/servers/$sqlServerName
Database: https://portal.azure.com/#resource/subscriptions/$($account.id)/resourceGroups/$resourceGroupName/providers/Microsoft.Sql/servers/$sqlServerName/databases/$databaseName

IMPORTANT NOTES:
- SQL authentication (username/password) is DISABLED by your subscription's security policy
- You MUST use Azure AD authentication for all database connections
- For local development: Use 'az login' before running the application
- For Azure deployment: Use Managed Identity (no credentials needed)
"@

New-Item -Path ".azure" -ItemType Directory -Force | Out-Null
$configContent | Out-File -FilePath $configFile -Encoding UTF8
Write-Host "Configuration saved to: $configFile" -ForegroundColor Green
Write-Host ""

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Setup script completed successfully!" -ForegroundColor Green
Write-Host "=====================================================================" -ForegroundColor Cyan
