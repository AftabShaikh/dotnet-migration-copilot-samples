# Azure SQL Database Setup Guide for ContosoUniversity

This guide helps you create an Azure SQL Database for the ContosoUniversity application that was migrated to use Managed Identity authentication.

## Prerequisites

- Azure CLI installed ([Download](https://docs.microsoft.com/en-us/cli/azure/install-azure-cli))
- Azure subscription
- Permissions to create resources in Azure

## Option 1: Automated Setup (Recommended)

### Step 1: Update Configuration

Open `.azure/create-sql-database.ps1` and update these values:

```powershell
$resourceGroupName = "rg-contosouniversity"  # Your resource group name
$location = "eastus"                         # Your preferred Azure region
$myEmailAddress = "your-email@domain.com"    # Your Azure AD email
```

### Step 2: Run the Script

```powershell
# Navigate to the project directory
cd ContosoUniversity

# Run the setup script
.\.azure\create-sql-database.ps1
```

The script will:
- ? Create a resource group
- ? Create an Azure SQL Server
- ? Configure Azure AD authentication
- ? Create the ContosoUniversity database
- ? Configure firewall rules
- ? Provide connection strings

### Step 3: Save the Output

The script will display and save:
- SQL Server name and FQDN
- Database name
- Admin credentials
- Connection strings

**Save these credentials securely!**

---

## Option 2: Manual Setup via Azure Portal

### Step 1: Create Resource Group

1. Go to [Azure Portal](https://portal.azure.com)
2. Click "Resource groups" ? "Create"
3. Fill in:
   - **Subscription**: Your subscription
   - **Resource group**: `rg-contosouniversity`
   - **Region**: Choose your region (e.g., East US)
4. Click "Review + create" ? "Create"

### Step 2: Create SQL Server

1. In the portal, search for "SQL servers" ? "Create"
2. Fill in:
   - **Resource group**: `rg-contosouniversity`
   - **Server name**: `sql-contosouniversity-XXXX` (must be globally unique)
   - **Location**: Same as resource group
   - **Authentication**: Select "Use both SQL and Azure AD authentication"
   - **Server admin login**: `sqladmin`
   - **Password**: Create a strong password
   - **Set Azure AD admin**: Click and select your Azure AD account
3. Click "Review + create" ? "Create"

### Step 3: Create Database

1. Once the server is created, go to the SQL server resource
2. Click "Create database"
3. Fill in:
   - **Database name**: `ContosoUniversity`
   - **Compute + storage**: Click "Configure database"
     - Select "Basic" for development/testing
     - Or "Standard/Premium" for production
4. Click "Review + create" ? "Create"

### Step 4: Configure Firewall

1. Go to your SQL Server resource
2. Click "Networking" (under Security)
3. Under "Firewall rules":
   - ? Check "Allow Azure services and resources to access this server"
   - Click "Add your client IPv4 address" to add your IP
4. Click "Save"

### Step 5: Get Connection String

Your connection string should be:

```
Server=tcp://YOUR-SERVER-NAME.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

Replace `YOUR-SERVER-NAME` with your actual SQL Server name.

---

## Option 3: Manual Setup via Azure CLI

```powershell
# Login to Azure
az login

# Set variables
$resourceGroup = "rg-contosouniversity"
$location = "eastus"
$serverName = "sql-contosouniversity-$(Get-Random -Maximum 9999)"
$databaseName = "ContosoUniversity"
$adminUser = "sqladmin"
$adminPassword = "YourSecurePassword123!"

# Create resource group
az group create --name $resourceGroup --location $location

# Create SQL Server
az sql server create `
    --name $serverName `
    --resource-group $resourceGroup `
    --location $location `
    --admin-user $adminUser `
    --admin-password $adminPassword

# Set Azure AD admin
$userObjectId = (az ad signed-in-user show --query id -o tsv)
az sql server ad-admin create `
    --resource-group $resourceGroup `
    --server-name $serverName `
    --display-name "SQL Admin" `
    --object-id $userObjectId

# Create database
az sql db create `
    --resource-group $resourceGroup `
    --server $serverName `
    --name $databaseName `
    --edition Basic

# Configure firewall
az sql server firewall-rule create `
    --resource-group $resourceGroup `
    --server $serverName `
    --name "AllowAzureServices" `
    --start-ip-address 0.0.0.0 `
    --end-ip-address 0.0.0.0

# Get your IP and add firewall rule
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create `
    --resource-group $resourceGroup `
    --server $serverName `
    --name "AllowMyIP" `
    --start-ip-address $myIp `
    --end-ip-address $myIp

# Display connection string
Write-Host "Connection String:"
Write-Host "Server=tcp:$serverName.database.windows.net;Database=$databaseName;Authentication=Active Directory Default;TrustServerCertificate=True"
```

---

## Post-Setup: Update Your Application

### 1. Update appsettings.json

Replace the placeholders in your connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER-NAME.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
  }
}
```

### 2. Create appsettings.Development.json (Optional)

For local development with SQL authentication:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER-NAME.database.windows.net;Database=ContosoUniversity;User ID=sqladmin;Password=YOUR-PASSWORD;Encrypt=True;TrustServerCertificate=False;"
  }
}
```

### 3. Run Entity Framework Migrations

```powershell
# Apply migrations to create the database schema
dotnet ef database update
```

If you don't have migrations yet:

```powershell
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

### 4. Test Local Connection

For local development, you need to authenticate with Azure:

```powershell
# Login to Azure (this enables Managed Identity authentication locally)
az login

# Run your application
dotnet run
```

---

## For Azure Deployment

When deploying to Azure App Service or Container Apps:

### 1. Enable Managed Identity

```powershell
# For App Service
az webapp identity assign --name YOUR-APP-NAME --resource-group $resourceGroup

# Get the Managed Identity Object ID
$identityId = az webapp identity show --name YOUR-APP-NAME --resource-group $resourceGroup --query principalId -o tsv
```

### 2. Grant Database Access to Managed Identity

Connect to your database using Azure Portal Query Editor or SQL Server Management Studio, then run:

```sql
-- Create user for the Managed Identity
CREATE USER [YOUR-APP-NAME] FROM EXTERNAL PROVIDER;

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER [YOUR-APP-NAME];
ALTER ROLE db_datawriter ADD MEMBER [YOUR-APP-NAME];
ALTER ROLE db_ddladmin ADD MEMBER [YOUR-APP-NAME];
```

---

## Troubleshooting

### Cannot connect from local machine

1. Ensure you're logged in to Azure: `az login`
2. Verify your IP is in the firewall rules
3. Check that Azure AD admin is configured on the SQL Server

### "Login failed for user" error

1. Verify the connection string is correct
2. For Managed Identity: Ensure you're logged in with `az login`
3. For SQL Auth: Verify username and password

### Database schema not created

Run Entity Framework migrations:
```powershell
dotnet ef database update
```

### Managed Identity not working in Azure

1. Verify Managed Identity is enabled on your App Service
2. Verify the Managed Identity has database permissions
3. Check that the connection string uses "Authentication=Active Directory Default"

---

## Security Best Practices

1. ? **Never commit credentials** to source control
2. ? **Use Managed Identity** for production deployments
3. ? **Use Azure Key Vault** to store SQL auth credentials if needed
4. ? **Limit firewall rules** to specific IPs when possible
5. ? **Enable Advanced Threat Protection** in production
6. ? **Enable auditing** for compliance requirements
7. ? **Regular backups** are enabled by default, but verify retention period

---

## Cost Optimization

- **Basic tier**: ~$5/month - Good for development/testing
- **Standard tier**: ~$15-$150/month - Good for small production workloads
- **Premium tier**: ~$500+/month - High-performance production workloads

You can change the tier at any time in Azure Portal under the database's "Compute + storage" settings.

---

## Additional Resources

- [Azure SQL Database Documentation](https://docs.microsoft.com/en-us/azure/azure-sql/database/)
- [Managed Identity Documentation](https://docs.microsoft.com/en-us/azure/active-directory/managed-identities-azure-resources/)
- [Entity Framework Core with Azure SQL](https://docs.microsoft.com/en-us/ef/core/providers/sql-server/)
- [Azure SQL Database Pricing](https://azure.microsoft.com/en-us/pricing/details/azure-sql-database/)
