# Quick Start: Azure SQL Database with Azure AD-Only Authentication

## ?? Your Subscription Requires Azure AD Authentication

Your Azure subscription has a **security policy that requires Azure AD-only authentication**. This is actually a **more secure setup**! Here's how to work with it:

## ? Good News

- ? Your application is **already configured** for Azure AD authentication!
- ? The migration already uses **Managed Identity** authentication
- ? This is **more secure** than username/password
- ? No passwords to manage or store!

## ?? Quick Setup (3 Simple Steps)

### Step 0: Register SQL Resource Provider (First Time Only)

If this is your **first time creating Azure SQL resources** in this subscription:

```powershell
# Option A: Use the automated script
.\.azure\register-sql-provider.ps1

# Option B: Register manually (takes 1-2 minutes)
az provider register --namespace Microsoft.Sql --wait
az provider show --namespace Microsoft.Sql --query registrationState
```

**Note:** The main creation script will check this and offer to register for you if needed.

### Step 1: Login to Azure

```powershell
# Login with your Azure AD account
az login

# Verify you're logged in
az account show
```

### Step 2: Create the Database

```powershell
# Run the updated script (now supports Azure AD-only auth)
.\.azure\create-sql-database.ps1
```

The script will:
- ? Create Azure SQL Server with Azure AD-only authentication
- ? Set YOU as the Azure AD admin
- ? Configure firewall rules
- ? Create the ContosoUniversity database

### Step 3: Apply Database Schema

```powershell
# Make sure you're still logged in
az login

# Apply Entity Framework migrations
.\.azure\setup-database-schema.ps1
```

## ?? That's It!

Your database is ready. Now you can:

```powershell
# Run your application
dotnet run

# Navigate to https://localhost:5001
```

## ?? How It Works

**Local Development:**
1. You run `az login` to authenticate
2. Your Azure AD credentials are cached locally
3. The application uses your Azure AD identity automatically
4. No passwords needed!

**Azure Deployment:**
1. Enable Managed Identity on your App Service
2. Grant database permissions to the Managed Identity
3. Application uses Managed Identity automatically
4. Still no passwords needed!

## ?? Key Difference from Standard Setup

| Aspect | Standard Setup | Your Setup (Azure AD-Only) |
|--------|---------------|---------------------------|
| Authentication | SQL username/password OR Azure AD | **Azure AD ONLY** |
| Local Development | Can use SQL auth | **Must use `az login`** |
| Azure Deployment | Can use connection string with password | **Must use Managed Identity** |
| Security | Good | **Better** - No passwords! |
| Connection String | Same format | Same format |

## ?? Connection String (Same as Before!)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
  }
}
```

**Note:** No username or password in the connection string!

## ?? Common Scenarios

### Scenario 1: "I want to run the app locally"

```powershell
# 1. Login to Azure
az login

# 2. Run the application
dotnet run
```

### Scenario 2: "I want to run EF migrations"

```powershell
# 1. Login to Azure (if not already)
az login

# 2. Run migrations
dotnet ef database update
```

### Scenario 3: "I want to deploy to Azure"

```powershell
# 1. Enable Managed Identity on your App Service
az webapp identity assign --name YOUR-APP --resource-group YOUR-RG

# 2. Get the identity ID
$identityId = az webapp identity show --name YOUR-APP --resource-group YOUR-RG --query principalId -o tsv

# 3. Grant database permissions (run in Azure Portal Query Editor or Azure Data Studio)
# CREATE USER [YOUR-APP] FROM EXTERNAL PROVIDER;
# ALTER ROLE db_datareader ADD MEMBER [YOUR-APP];
# ALTER ROLE db_datawriter ADD MEMBER [YOUR-APP];
# ALTER ROLE db_ddladmin ADD MEMBER [YOUR-APP];

# 4. Deploy your app (it will use Managed Identity automatically)
```

### Scenario 4: "I want to connect with a database tool"

**Azure Data Studio (Recommended):**
1. Download: https://aka.ms/azuredatastudio
2. Connection type: **Azure Active Directory - Universal with MFA**
3. Server: `YOUR-SERVER.database.windows.net`
4. Login with your Azure AD account

**Azure Portal Query Editor:**
1. Go to your database in Azure Portal
2. Click "Query editor (preview)"
3. Login with Azure Active Directory

## ?? Troubleshooting

### "Login failed for user"

**Solution:**
```powershell
# Re-login to Azure
az login

# Verify you're logged in
az account show
```

### "Cannot connect from my IP"

**Solution:**
```powershell
# Add your IP to firewall
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create `
    --resource-group rg-contosouniversity `
    --server YOUR-SERVER-NAME `
    --name MyIP `
    --start-ip-address $myIp `
    --end-ip-address $myIp
```

### "The policy requires Azure AD authentication"

**This is normal!** Your subscription requires this for security. Just use `az login` and you're good to go!

## ?? More Information

- **Detailed Guide:** [AZURE-AD-ONLY-AUTHENTICATION.md](.azure/AZURE-AD-ONLY-AUTHENTICATION.md)
- **Full Setup Guide:** [SQL-DATABASE-SETUP-GUIDE.md](.azure/SQL-DATABASE-SETUP-GUIDE.md)
- **Quick Commands:** [quick-reference.md](.azure/quick-reference.md)

## ? Advantages of Your Setup

1. **No Passwords** - Nothing to store, rotate, or leak
2. **Better Security** - Multi-factor authentication supported
3. **Centralized Control** - Manage access through Azure AD
4. **Compliance** - Meets security policy requirements
5. **Simpler Deployment** - No secrets in CI/CD pipelines

## ?? You're Ready!

The updated script now works with your subscription's security policy. Just run:

```powershell
az login
.\.azure\create-sql-database.ps1
```

---

**Questions?** See [AZURE-AD-ONLY-AUTHENTICATION.md](.azure/AZURE-AD-ONLY-AUTHENTICATION.md) for complete details.
