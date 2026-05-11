# Azure AD-Only Authentication Guide

## Overview

Your Azure subscription has a **security policy that enforces Azure AD-only authentication** for Azure SQL Database. This means:

- ? **Azure AD authentication** is REQUIRED
- ? **SQL authentication** (username/password) is DISABLED
- ? **Managed Identity** is supported and recommended
- ? **More secure** - No passwords to manage or leak

This is actually a **more secure configuration** that aligns with Microsoft security best practices!

## What This Means for You

### ? What Works

1. **Azure AD User Authentication** (your account)
2. **Managed Identity** (for Azure-hosted apps)
3. **Service Principals** (for applications)
4. **Azure AD Groups** (for team access)

### ? What Doesn't Work

1. ~~SQL Server authentication (username/password)~~
2. ~~Connection strings with `User ID` and `Password`~~
3. ~~SQL Server Management Studio with SQL auth~~

## Connection String Format

**Use this format (already configured in your migration):**

```
Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

**Key points:**
- Uses `Authentication=Active Directory Default`
- No `User ID` or `Password` parameters
- Works for both local development and Azure deployment

## Local Development Setup

### Step 1: Install Azure CLI (if not already installed)

```powershell
# Check if installed
az --version

# If not installed, download from:
# https://aka.ms/installazurecliwindows
```

### Step 2: Login to Azure

```powershell
# Login with your Azure AD account
az login

# Verify you're logged in
az account show

# Check which tenant you're in
az account show --query tenantId -o tsv
```

### Step 3: Run Your Application

```powershell
# The application will automatically use your Azure AD credentials
dotnet run
```

**How it works:**
- When you run `az login`, credentials are cached locally
- The `Azure.Identity` package automatically finds these credentials
- Your Azure AD identity is used to connect to the database
- No password needed!

## Azure Deployment Setup

### Step 1: Enable Managed Identity on Your App Service

```powershell
# For App Service
az webapp identity assign --name YOUR-APP-NAME --resource-group YOUR-RG

# For Container Apps
az containerapp identity assign --name YOUR-APP-NAME --resource-group YOUR-RG

# Get the Managed Identity's Object ID
$identityId = az webapp identity show --name YOUR-APP-NAME --resource-group YOUR-RG --query principalId -o tsv
Write-Host "Managed Identity Object ID: $identityId"
```

### Step 2: Grant Database Access to the Managed Identity

**Option A: Using Azure Portal**

1. Go to your Azure SQL Database in the portal
2. Click "Query editor (preview)" in the left menu
3. Login using your Azure AD account
4. Run this SQL:

```sql
-- Create user for the Managed Identity
CREATE USER [YOUR-APP-NAME] FROM EXTERNAL PROVIDER;

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER [YOUR-APP-NAME];
ALTER ROLE db_datawriter ADD MEMBER [YOUR-APP-NAME];
ALTER ROLE db_ddladmin ADD MEMBER [YOUR-APP-NAME];

-- Verify
SELECT name, type_desc FROM sys.database_principals WHERE name = 'YOUR-APP-NAME';
```

**Option B: Using Azure Data Studio or VS Code**

1. Install [Azure Data Studio](https://aka.ms/azuredatastudio) or [SQL Server extension for VS Code](https://marketplace.visualstudio.com/items?itemName=ms-mssql.mssql)
2. Connect using **Azure Active Directory** authentication
3. Run the SQL commands above

**Option C: Using sqlcmd (if installed)**

```powershell
sqlcmd -S YOUR-SERVER.database.windows.net -d ContosoUniversity -G -l 30
```

Then run the SQL commands above.

### Step 3: Deploy Your Application

Your application will automatically use the Managed Identity to connect to the database - no connection string changes needed!

## Troubleshooting

### Issue: "Login failed for user"

**Cause:** Not logged in to Azure locally, or wrong Azure AD tenant

**Solution:**
```powershell
# Login to Azure
az login

# If you have multiple tenants, specify the correct one
az login --tenant YOUR-TENANT-ID

# Verify
az account show
```

### Issue: "Cannot connect to database"

**Cause:** Firewall rules not configured

**Solution:**
```powershell
# Add your IP to firewall
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --name MyIP `
    --start-ip-address $myIp `
    --end-ip-address $myIp
```

### Issue: "Azure AD authentication is not configured"

**Cause:** Azure AD admin not set on SQL Server

**Solution:**
```powershell
# Check current AD admin
az sql server ad-admin list --resource-group YOUR-RG --server YOUR-SERVER

# Set AD admin (if needed)
$userId = (az ad signed-in-user show --query id -o tsv)
az sql server ad-admin create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --display-name "SQL Admin" `
    --object-id $userId
```

### Issue: "The login is from an untrusted domain"

**Cause:** You're using a personal Microsoft account instead of an Azure AD account

**Solution:**
- Ensure you're logging in with your organization's Azure AD account
- If using a personal account, you may need to be added as a guest user in the Azure AD tenant

### Issue: Managed Identity can't access database

**Cause:** Database permissions not granted

**Solution:**
1. Connect to the database using Azure Portal Query Editor
2. Run the SQL commands to grant permissions (see Step 2 above)
3. Verify the user was created:
```sql
SELECT name, type_desc FROM sys.database_principals WHERE type = 'E';
```

## Advantages of Azure AD-Only Authentication

### ? Security Benefits

1. **No Password Management** - No passwords to rotate, store, or leak
2. **Centralized Access Control** - Manage access through Azure AD
3. **Multi-Factor Authentication** - Can enforce MFA for database access
4. **Conditional Access** - Apply policies (device compliance, location, etc.)
5. **Audit Trail** - Better logging of who accessed what

### ? Operational Benefits

1. **Simplified Deployment** - No secrets to manage in CI/CD
2. **Azure Key Vault Not Required** - No need to store connection strings
3. **Automatic Credential Rotation** - Managed by Azure AD
4. **Integration with Azure Services** - Works seamlessly with Managed Identity

## Working with Entity Framework Migrations

### Local Development

```powershell
# Ensure you're logged in
az login

# Run migrations
dotnet ef database update

# Create new migration
dotnet ef migrations add YourMigrationName

# Apply specific migration
dotnet ef database update YourMigrationName
```

### CI/CD Pipeline

For automated deployments, use a **Service Principal**:

1. Create a Service Principal:
```powershell
az ad sp create-for-rbac --name "sql-migration-sp"
```

2. Grant database access:
```sql
CREATE USER [sql-migration-sp] FROM EXTERNAL PROVIDER;
ALTER ROLE db_ddladmin ADD MEMBER [sql-migration-sp];
```

3. In your pipeline, login with the Service Principal:
```powershell
az login --service-principal -u APP_ID -p PASSWORD --tenant TENANT_ID
dotnet ef database update
```

## Connecting from Different Tools

### Azure Data Studio
1. Connection type: **Azure Active Directory - Universal with MFA support**
2. Server: `YOUR-SERVER.database.windows.net`
3. Database: `ContosoUniversity`
4. Account: Your Azure AD account

### SQL Server Management Studio (SSMS)
1. Authentication: **Azure Active Directory - Universal with MFA**
2. Server name: `YOUR-SERVER.database.windows.net`
3. Database: `ContosoUniversity`

### Visual Studio Code
1. Install [SQL Server extension](https://marketplace.visualstudio.com/items?itemName=ms-mssql.mssql)
2. Connection type: **Azure Active Directory**
3. Follow prompts to login

### Azure Portal Query Editor
1. Navigate to your database in Azure Portal
2. Click "Query editor (preview)"
3. Select "Active Directory authentication"
4. Login with your Azure AD account

## Best Practices

### ? Do

- Use `az login` for local development
- Use Managed Identity for Azure deployments
- Grant least privilege permissions
- Use Azure AD groups for team access
- Keep Azure CLI updated
- Document which Azure AD accounts have access

### ? Don't

- Try to use SQL authentication (it won't work)
- Hardcode credentials anywhere (not needed!)
- Share Azure AD credentials
- Grant excessive permissions
- Ignore firewall rules

## Migration from SQL Authentication

If you previously used SQL authentication, here's how to migrate:

### 1. Update Connection Strings

**Old (SQL Auth):**
```
Server=tcp://...;Database=...;User ID=admin;Password=secret;
```

**New (Azure AD):**
```
Server=tcp://...;Database=...;Authentication=Active Directory Default;TrustServerCertificate=True
```

### 2. Update Application Configuration

- Remove any stored passwords
- Remove Azure Key Vault references (if only used for SQL password)
- Update deployment scripts to use Managed Identity

### 3. Update Documentation

- Document Azure AD authentication requirement
- Update developer onboarding to include `az login`
- Update deployment guides for Managed Identity

## Additional Resources

- [Azure AD authentication for Azure SQL](https://docs.microsoft.com/azure/azure-sql/database/authentication-aad-overview)
- [Azure AD-only authentication](https://docs.microsoft.com/azure/azure-sql/database/authentication-azure-ad-only-authentication)
- [Managed identities for Azure SQL](https://docs.microsoft.com/azure/azure-sql/database/authentication-aad-managed-identity)
- [Azure.Identity library](https://docs.microsoft.com/dotnet/api/overview/azure/identity-readme)

## Quick Reference Commands

```powershell
# Login to Azure
az login

# Check current account
az account show

# Add firewall rule
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create -g RG -s SERVER -n MyIP --start-ip $myIp --end-ip $myIp

# Check Azure AD admin
az sql server ad-admin list -g RG -s SERVER

# Run migrations
dotnet ef database update

# Connect with sqlcmd
sqlcmd -S SERVER.database.windows.net -d ContosoUniversity -G -l 30
```

---

**Remember:** Azure AD-only authentication is a **security enhancement**, not a limitation! It provides better security with less complexity.
