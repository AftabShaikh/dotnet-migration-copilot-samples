# ====================================================================================================
# Grant Container App Managed Identity Access to SQL Database
# ====================================================================================================
# This script grants the Azure Container App's Managed Identity access to the SQL Database
#
# Prerequisites:
# - Azure CLI must be installed and authenticated
# - You must have Azure AD admin rights on the SQL Server
# ====================================================================================================

param(
    [string]$ResourceGroup = "rg-contosouniversity",
    [string]$ServerName = "sql-contosouniversity-7036",
    [string]$DatabaseName = "ContosoUniversity",
    [string]$ContainerAppName = "ca-contosouniversity"
)

Write-Host "=====================================================================================================" -ForegroundColor Cyan
Write-Host "Granting Managed Identity Access to SQL Database" -ForegroundColor Cyan
Write-Host "=====================================================================================================" -ForegroundColor Cyan
Write-Host ""

# Get current user info
Write-Host "Getting current Azure AD user..." -ForegroundColor Yellow
$currentUser = az ad signed-in-user show --query "{displayName:displayName, userPrincipalName:userPrincipalName}" -o json | ConvertFrom-Json
Write-Host "? Current user: $($currentUser.displayName) ($($currentUser.userPrincipalName))" -ForegroundColor Green
Write-Host ""

# Get Container App Managed Identity
Write-Host "Getting Container App Managed Identity..." -ForegroundColor Yellow
$identity = az containerapp identity show --name $ContainerAppName --resource-group $ResourceGroup --query "{principalId:principalId, tenantId:tenantId}" -o json | ConvertFrom-Json
Write-Host "? Managed Identity Principal ID: $($identity.principalId)" -ForegroundColor Green
Write-Host ""

# Check if Azure AD admin is set on SQL Server
Write-Host "Checking SQL Server Azure AD admin..." -ForegroundColor Yellow
$sqlAdmin = az sql server ad-admin list --server $ServerName --resource-group $ResourceGroup -o json | ConvertFrom-Json

if ($sqlAdmin.Count -eq 0) {
    Write-Host "? No Azure AD admin is set on SQL Server!" -ForegroundColor Red
    Write-Host "Setting current user as Azure AD admin..." -ForegroundColor Yellow

    az sql server ad-admin create `
        --resource-group $ResourceGroup `
        --server $ServerName `
        --display-name $currentUser.displayName `
        --object-id (az ad signed-in-user show --query id -o tsv)

    Write-Host "? Azure AD admin set successfully!" -ForegroundColor Green
} else {
    Write-Host "? Azure AD admin is already configured: $($sqlAdmin[0].login)" -ForegroundColor Green
}
Write-Host ""

# Display SQL script
Write-Host "=====================================================================================================" -ForegroundColor Cyan
Write-Host "SQL Script to Execute" -ForegroundColor Cyan
Write-Host "=====================================================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Please run the following SQL script in Azure Portal Query Editor or Azure Data Studio:" -ForegroundColor Yellow
Write-Host ""
Write-Host "-- Connect to: $ServerName.database.windows.net" -ForegroundColor White
Write-Host "-- Database: $DatabaseName" -ForegroundColor White
Write-Host "-- Authentication: Azure AD" -ForegroundColor White
Write-Host ""
Write-Host "CREATE USER [$ContainerAppName] FROM EXTERNAL PROVIDER;" -ForegroundColor Cyan
Write-Host "GO" -ForegroundColor Cyan
Write-Host ""
Write-Host "ALTER ROLE db_datareader ADD MEMBER [$ContainerAppName];" -ForegroundColor Cyan
Write-Host "ALTER ROLE db_datawriter ADD MEMBER [$ContainerAppName];" -ForegroundColor Cyan
Write-Host "ALTER ROLE db_ddladmin ADD MEMBER [$ContainerAppName];" -ForegroundColor Cyan
Write-Host "GO" -ForegroundColor Cyan
Write-Host ""
Write-Host "=====================================================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "The SQL script has been saved to: .azure/grant-sql-access.sql" -ForegroundColor Green
Write-Host ""
Write-Host "To execute the script:" -ForegroundColor Yellow
Write-Host "1. Go to Azure Portal > SQL Databases > $DatabaseName > Query editor" -ForegroundColor White
Write-Host "2. Login with Azure AD authentication" -ForegroundColor White
Write-Host "3. Open and execute the file: .azure/grant-sql-access.sql" -ForegroundColor White
Write-Host ""
Write-Host "=====================================================================================================" -ForegroundColor Cyan
