# Register Azure SQL Resource Provider
# This is a one-time operation required before creating Azure SQL resources

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Azure SQL Resource Provider Registration" -ForegroundColor Cyan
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

# Check current registration status
Write-Host "Checking Microsoft.Sql resource provider registration status..." -ForegroundColor Yellow
$sqlProvider = az provider show --namespace Microsoft.Sql 2>$null | ConvertFrom-Json

if ($sqlProvider.registrationState -eq "Registered") {
    Write-Host "? Microsoft.Sql resource provider is already registered!" -ForegroundColor Green
    Write-Host ""
    Write-Host "You can now create Azure SQL resources." -ForegroundColor Green
    exit 0
}

Write-Host "Current status: $($sqlProvider.registrationState)" -ForegroundColor Yellow
Write-Host ""

# Register the provider
Write-Host "Registering Microsoft.Sql resource provider..." -ForegroundColor Yellow
Write-Host "This is a one-time operation and may take 1-2 minutes..." -ForegroundColor White
Write-Host ""

try {
    az provider register --namespace Microsoft.Sql --wait
    Write-Host "? Microsoft.Sql resource provider registered successfully!" -ForegroundColor Green
} catch {
    Write-Host "? Failed to register resource provider: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Possible reasons:" -ForegroundColor Yellow
    Write-Host "  1. You may not have permissions to register resource providers" -ForegroundColor White
    Write-Host "  2. You may need 'Contributor' or 'Owner' role on the subscription" -ForegroundColor White
    Write-Host ""
    Write-Host "Please contact your Azure subscription administrator to:" -ForegroundColor Yellow
    Write-Host "  - Register the 'Microsoft.Sql' resource provider" -ForegroundColor White
    Write-Host "  - Or grant you permissions to register providers" -ForegroundColor White
    exit 1
}

Write-Host ""

# Verify registration
Write-Host "Verifying registration..." -ForegroundColor Yellow
$sqlProvider = az provider show --namespace Microsoft.Sql | ConvertFrom-Json

if ($sqlProvider.registrationState -eq "Registered") {
    Write-Host "? Verification successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "Resource Provider Registration Complete!" -ForegroundColor Green
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "You can now create Azure SQL resources." -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "  1. Run the database creation script: .\.azure\create-sql-database.ps1" -ForegroundColor White
    Write-Host "  2. Or continue with manual Azure SQL setup" -ForegroundColor White
    Write-Host ""
} else {
    Write-Host "! Registration is in progress..." -ForegroundColor Yellow
    Write-Host "Status: $($sqlProvider.registrationState)" -ForegroundColor White
    Write-Host ""
    Write-Host "Please wait a few minutes and check again by running:" -ForegroundColor Yellow
    Write-Host "  az provider show --namespace Microsoft.Sql --query registrationState" -ForegroundColor White
    Write-Host ""
}

# List all registered SQL-related providers for reference
Write-Host "Other SQL-related resource providers:" -ForegroundColor Cyan
az provider list --query "[?namespace contains(@, 'Sql')].{Namespace:namespace, State:registrationState}" -o table

Write-Host ""
Write-Host "=====================================================================" -ForegroundColor Cyan
