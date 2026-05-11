# Troubleshooting Azure SQL Database Setup

This guide covers common errors and their solutions when setting up Azure SQL Database.

## Table of Contents

1. [Resource Provider Not Registered](#resource-provider-not-registered)
2. [Region Not Available](#region-not-available)
3. [Policy Violations (Azure AD-Only Required)](#policy-violations-azure-ad-only-required)
4. [Authentication Errors](#authentication-errors)
5. [Firewall Issues](#firewall-issues)
6. [Permission Errors](#permission-errors)
7. [Migration Errors](#migration-errors)

---

## Resource Provider Not Registered

### Error Message
```
(MissingSubscriptionRegistration) The subscription is not registered to use namespace 'Microsoft.Sql'.
Code: MissingSubscriptionRegistration
```

### What This Means
You need to register the Azure SQL resource provider in your subscription. This is a **one-time setup** per subscription.

### Solution

**Option A: Use the Automated Script**
```powershell
.\.azure\register-sql-provider.ps1
```

**Option B: Register Manually**
```powershell
# Register the provider (takes 1-2 minutes)
az provider register --namespace Microsoft.Sql --wait

# Verify it's registered
az provider show --namespace Microsoft.Sql --query registrationState
# Should show: "Registered"
```

**Option C: Let the Main Script Register It**

The `create-sql-database.ps1` script will detect this and offer to register for you.

### If Registration Fails

You may not have permissions. Contact your subscription administrator and ask them to:

1. Register the Microsoft.Sql resource provider, OR
2. Grant you the "Contributor" or "Owner" role on the subscription

**For Administrators:**
```powershell
az provider register --namespace Microsoft.Sql --wait
```

---

## Region Not Available

### Error Message
```
(RegionDoesNotAllowProvisioning) Location 'East US' is not accepting creation of new Windows Azure SQL Database servers at this time.
Code: RegionDoesNotAllowProvisioning
```

### What This Means
The Azure region is at capacity and temporarily not accepting new SQL Server deployments. This is temporary but can last hours or days.

### Solution

**Option A: Use a Helper Script to Find Available Regions**
```powershell
.\.azure\find-available-regions.ps1
```

This will show you all currently available regions with recommendations.

**Option B: Change to a Nearby Region**

Best alternatives to **East US**:

| Region Code | Location | Recommendation |
|------------|----------|----------------|
| **eastus2** | East US 2 (Virginia) | ? **Best alternative** - same area |
| **centralus** | Central US (Iowa) | ? Good availability |
| **southcentralus** | South Central US (Texas) | Good for southern US |
| **westus2** | West US 2 (Washington) | West coast option |

**Quick Fix:**

1. Open the script:
```powershell
notepad .\.azure\create-sql-database.ps1
```

2. Find this line (around line 12):
```powershell
$location = "eastus"
```

3. Change it to:
```powershell
$location = "eastus2"  # Recommended alternative
```

4. Save and run:
```powershell
.\.azure\create-sql-database.ps1
```

**Option C: Wait and Retry**

If you must use the specific region, wait a few hours and try again. However, using a nearby region is usually faster and works just as well.

### Region Selection Tips

1. **Choose geographically close regions** - Similar latency
2. **Use same region as other resources** - Lower costs, better performance  
3. **Check availability first** - Run `.\.azure\find-available-regions.ps1`

For complete region guidance, see [REGION-GUIDE.md](REGION-GUIDE.md)

---

## Policy Violations (Azure AD-Only Required)

### Error Message
```
(RequestDisallowedByPolicy) Resource 'sql-server-name' was disallowed by policy.
Reasons: 'To learn more about the MCAPS deny policies...'
Policy: AzureSQL_WithoutAzureADOnlyAuthentication_Deny
```

### What This Means
Your subscription has a **security policy** that requires Azure AD-only authentication. SQL Server authentication (username/password) is not allowed.

### Solution

? **Good news:** Your application is already configured for this! Just use the updated script:

```powershell
.\.azure\create-sql-database.ps1
```

The script has been updated to:
- ? Use Azure AD-only authentication
- ? Skip SQL username/password (not allowed)
- ? Configure your Azure AD account as admin

### What Changed

**Old Script Tried:**
- Create SQL Server with username/password
- ? Blocked by policy

**New Script Does:**
- Create SQL Server with Azure AD-only auth
- ? Complies with policy

### For More Details

See [AZURE-AD-ONLY-AUTHENTICATION.md](AZURE-AD-ONLY-AUTHENTICATION.md)

---

## Authentication Errors

### Error: "Login failed for user"

**Possible Causes:**
1. Not logged in to Azure
2. Wrong Azure AD tenant
3. Azure AD admin not configured

**Solutions:**

```powershell
# 1. Login to Azure
az login

# 2. Verify your account
az account show

# 3. If you have multiple tenants, specify the correct one
az login --tenant YOUR-TENANT-ID

# 4. Verify Azure AD admin on SQL Server
az sql server ad-admin list --resource-group YOUR-RG --server YOUR-SERVER
```

### Error: "The login is from an untrusted domain"

**Cause:** Using a personal Microsoft account instead of Azure AD account

**Solution:**
- Use your organization's Azure AD account
- If using personal account, ensure you're added as guest user in Azure AD

### Error: "Azure AD authentication is not configured"

**Solution:**

```powershell
# Set Azure AD admin
$userId = (az ad signed-in-user show --query id -o tsv)
$userEmail = (az ad signed-in-user show --query userPrincipalName -o tsv)

az sql server ad-admin create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --display-name "Admin" `
    --object-id $userId
```

---

## Firewall Issues

### Error: "Cannot connect to database"

**Cause:** Your IP address is not in the firewall rules

**Solution:**

```powershell
# Get your current IP
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
Write-Host "Your IP: $myIp"

# Add firewall rule
az sql server firewall-rule create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --name MyCurrentIP `
    --start-ip-address $myIp `
    --end-ip-address $myIp

# Verify
az sql server firewall-rule list `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    -o table
```

### Error: "Client with IP address is not allowed to access the server"

**Same as above** - add your IP to firewall rules

### Allow Azure Services

If deploying to Azure, ensure Azure services can access the database:

```powershell
az sql server firewall-rule create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --name AllowAzureServices `
    --start-ip-address 0.0.0.0 `
    --end-ip-address 0.0.0.0
```

---

## Permission Errors

### Error: "You do not have permissions to create resources"

**Cause:** Insufficient permissions in the subscription or resource group

**Solution:**

Ask your subscription administrator to grant you:
- **Contributor** role on the resource group, OR
- **Owner** role on the resource group

**For Administrators:**
```powershell
# Grant Contributor role
az role assignment create `
    --assignee USER-EMAIL `
    --role Contributor `
    --resource-group YOUR-RG
```

### Error: "Insufficient privileges to complete the operation"

**Cause:** Cannot create database users or grant permissions

**Solution:**

Ensure you're connecting as the Azure AD admin:

1. Go to Azure Portal ? SQL Server ? Azure Active Directory
2. Verify Azure AD admin is set
3. Connect using Azure AD authentication
4. Run your SQL commands

---

## Migration Errors

### Error: "Unable to create an object of type 'SchoolContext'"

**Cause:** Connection string not configured or Azure login required

**Solution:**

```powershell
# 1. Ensure you're logged in
az login

# 2. Verify connection string in appsettings.json
# Should be:
# "Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"

# 3. Run migrations
dotnet ef database update
```

### Error: "Cannot open database requested by the login"

**Cause:** Database doesn't exist yet

**Solution:**

```powershell
# Create the database first
az sql db create `
    --resource-group YOUR-RG `
    --server YOUR-SERVER `
    --name ContosoUniversity `
    --edition Basic

# Then run migrations
dotnet ef database update
```

### Error: "EF Core tools not installed"

**Solution:**

```powershell
# Install globally
dotnet tool install --global dotnet-ef

# Or update if already installed
dotnet tool update --global dotnet-ef

# Verify
dotnet ef --version
```

### Error: "No migrations found"

**Solution:**

```powershell
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

---

## Quick Diagnostic Commands

### Check Azure Login
```powershell
az account show
```

### Check Resource Provider
```powershell
az provider show --namespace Microsoft.Sql --query registrationState
```

### Check SQL Server
```powershell
az sql server show --resource-group YOUR-RG --server YOUR-SERVER
```

### Check Database
```powershell
az sql db show --resource-group YOUR-RG --server YOUR-SERVER --name ContosoUniversity
```

### Check Azure AD Admin
```powershell
az sql server ad-admin list --resource-group YOUR-RG --server YOUR-SERVER
```

### Check Firewall Rules
```powershell
az sql server firewall-rule list --resource-group YOUR-RG --server YOUR-SERVER -o table
```

### Test Database Connection
```powershell
# Using sqlcmd (if installed)
sqlcmd -S YOUR-SERVER.database.windows.net -d ContosoUniversity -G -l 30
```

---

## Common Error Resolution Workflow

**When you get an error, follow these steps:**

### 1. Check Prerequisites
```powershell
# Are you logged in?
az account show

# Is resource provider registered?
az provider show --namespace Microsoft.Sql --query registrationState

# Do you have the right subscription?
az account list -o table
```

### 2. Check Resource State
```powershell
# Does the resource group exist?
az group show --name YOUR-RG

# Does the SQL server exist?
az sql server show --resource-group YOUR-RG --server YOUR-SERVER

# Does the database exist?
az sql db show --resource-group YOUR-RG --server YOUR-SERVER --name ContosoUniversity
```

### 3. Check Configuration
```powershell
# Is Azure AD admin set?
az sql server ad-admin list --resource-group YOUR-RG --server YOUR-SERVER

# Are firewall rules configured?
az sql server firewall-rule list --resource-group YOUR-RG --server YOUR-SERVER
```

### 4. Check Permissions
```powershell
# What are your role assignments?
az role assignment list --assignee YOUR-EMAIL --resource-group YOUR-RG -o table
```

### 5. Try Again
```powershell
# After fixing issues, retry the operation
.\.azure\create-sql-database.ps1
```

---

## Getting Help

### View Detailed Error Information

When you get an error, look for:
- **Code:** The error code (e.g., `MissingSubscriptionRegistration`)
- **Message:** Detailed explanation
- **Target:** What resource or operation failed

### Enable Verbose Output

```powershell
# For Azure CLI commands
az sql server create ... --debug

# For EF migrations
dotnet ef database update --verbose
```

### Check Azure Service Health

```
https://status.azure.com/
```

### Check Documentation

- Azure SQL: https://docs.microsoft.com/azure/azure-sql/
- Azure CLI: https://docs.microsoft.com/cli/azure/
- EF Core: https://docs.microsoft.com/ef/core/

---

## Prevention Checklist

Before creating resources, verify:

- [ ] Logged in to Azure: `az login`
- [ ] Correct subscription: `az account show`
- [ ] Resource provider registered: `az provider show --namespace Microsoft.Sql`
- [ ] Have necessary permissions (Contributor/Owner)
- [ ] Understand subscription policies (Azure AD-only?)
- [ ] Connection string configured correctly
- [ ] Firewall rules will be set up

---

## Contact Information

If you continue to have issues:

1. **Check documentation:**
   - [QUICK-START-AZURE-AD.md](QUICK-START-AZURE-AD.md)
   - [AZURE-AD-ONLY-AUTHENTICATION.md](AZURE-AD-ONLY-AUTHENTICATION.md)
   - [SQL-DATABASE-SETUP-GUIDE.md](SQL-DATABASE-SETUP-GUIDE.md)

2. **Run diagnostics:**
   ```powershell
   .\.azure\register-sql-provider.ps1
   ```

3. **Contact your Azure administrator** if you lack permissions

4. **Azure Support:** https://azure.microsoft.com/support/

---

**Remember:** Most errors are due to:
1. Not being logged in (`az login`)
2. Resource provider not registered (`.\.azure\register-sql-provider.ps1`)
3. Missing firewall rules (add your IP)
4. Wrong subscription or tenant

Check these first! ??
