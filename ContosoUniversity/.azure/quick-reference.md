# Quick Reference: Azure SQL Database Commands

## Prerequisites
```powershell
# Install Azure CLI (if not already installed)
# Download from: https://aka.ms/installazurecliwindows

# Login to Azure
az login

# Verify login
az account show
```

## Quick Setup (Copy & Paste)

```powershell
# 1. Set your variables
$rg = "rg-contosouniversity"
$location = "eastus"
$server = "sql-contoso-$(Get-Random -Maximum 9999)"
$db = "ContosoUniversity"
$admin = "sqladmin"
$password = "P@ssw0rd$(Get-Random -Maximum 9999)!"

# 2. Create everything
az group create -n $rg -l $location
az sql server create -n $server -g $rg -l $location -u $admin -p $password
az sql db create -g $rg -s $server -n $db --edition Basic
az sql server firewall-rule create -g $rg -s $server -n AllowAzure --start-ip 0.0.0.0 --end-ip 0.0.0.0

# 3. Add your IP
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create -g $rg -s $server -n MyIP --start-ip $myIp --end-ip $myIp

# 4. Set Azure AD admin
$userId = (az ad signed-in-user show --query id -o tsv)
az sql server ad-admin create -g $rg -s $server --display-name "Admin" --object-id $userId

# 5. Get connection string
Write-Host "Server=tcp:$server.database.windows.net;Database=$db;Authentication=Active Directory Default;TrustServerCertificate=True"
Write-Host "Admin: $admin / Password: $password" -ForegroundColor Yellow
```

## Update appsettings.json

After running the script above, update your `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER-FROM-ABOVE.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
  }
}
```

## Run Database Migrations

```powershell
# Make sure you're logged in to Azure
az login

# Apply migrations
dotnet ef database update

# If you don't have migrations, create them first
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Common Management Commands

```powershell
# List all databases on a server
az sql db list -g $rg -s $server -o table

# Show database details
az sql db show -g $rg -s $server -n $db

# Scale database (change tier)
az sql db update -g $rg -s $server -n $db --edition Standard --service-objective S1

# List firewall rules
az sql server firewall-rule list -g $rg -s $server -o table

# Delete database (be careful!)
az sql db delete -g $rg -s $server -n $db

# Delete everything (be very careful!)
az group delete -n $rg --yes
```

## Troubleshooting Commands

```powershell
# Check if you're logged in
az account show

# Re-login if needed
az login

# Check firewall rules
az sql server firewall-rule list -g $rg -s $server -o table

# Add your current IP
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create -g $rg -s $server -n MyCurrentIP --start-ip $myIp --end-ip $myIp

# Check Azure AD admin
az sql server ad-admin list -g $rg -s $server

# Test connection (requires sqlcmd installed)
sqlcmd -S "$server.database.windows.net" -d $db -G -l 30
```

## Managed Identity Setup (for Azure deployment)

```powershell
# Enable Managed Identity on App Service
az webapp identity assign -n YOUR-APP-NAME -g $rg

# Get the identity ID
$identityId = (az webapp identity show -n YOUR-APP-NAME -g $rg --query principalId -o tsv)

# Then run this SQL on your database:
# CREATE USER [YOUR-APP-NAME] FROM EXTERNAL PROVIDER;
# ALTER ROLE db_datareader ADD MEMBER [YOUR-APP-NAME];
# ALTER ROLE db_datawriter ADD MEMBER [YOUR-APP-NAME];
# ALTER ROLE db_ddladmin ADD MEMBER [YOUR-APP-NAME];
```

## Monitoring Commands

```powershell
# View database metrics
az sql db show-usage -g $rg -s $server -n $db

# List recent operations
az sql db op list -g $rg -s $server -d $db

# Show connection strings (without passwords)
az sql db show-connection-string -s $server -n $db -c ado.net
```

## Cost Management

```powershell
# Check current pricing tier
az sql db show -g $rg -s $server -n $db --query "{Name:name, Edition:sku.tier, Capacity:sku.capacity}"

# Scale to Basic (cheapest, ~$5/month)
az sql db update -g $rg -s $server -n $db --edition Basic

# Scale to Standard S0 (~$15/month)
az sql db update -g $rg -s $server -n $db --edition Standard --service-objective S0

# Scale to Standard S1 (~$30/month)
az sql db update -g $rg -s $server -n $db --edition Standard --service-objective S1
```

## Backup & Restore

```powershell
# Create a manual backup (export to blob storage)
az sql db export -g $rg -s $server -n $db `
    --storage-key-type StorageAccessKey `
    --storage-key YOUR-STORAGE-KEY `
    --storage-uri "https://yourstorage.blob.core.windows.net/backups/backup.bacpac" `
    --admin-user $admin `
    --admin-password $password

# Restore to a point in time
az sql db restore -g $rg -s $server -n $db-restored `
    --source-database $db `
    --time "2024-01-01T00:00:00Z"
```

## Portal Links

```powershell
# Open Azure Portal to resource group
$subscriptionId = (az account show --query id -o tsv)
Start-Process "https://portal.azure.com/#resource/subscriptions/$subscriptionId/resourceGroups/$rg"
```

---

**Pro Tip**: Save these commands in a script file for reuse!
