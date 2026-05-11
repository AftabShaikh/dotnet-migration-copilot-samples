# Azure SQL Database Setup for ContosoUniversity

This directory contains scripts and documentation to help you set up Azure SQL Database for the ContosoUniversity application.

## ?? Files in this Directory

| File | Description |
|------|-------------|
| **PORTAL-QUICK-CHECKLIST.md** | ? **START HERE** - Quick checklist for Azure Portal setup |
| **PORTAL-SETUP-GUIDE.md** | ? Complete step-by-step Portal guide with screenshots descriptions |
| **create-sql-database.ps1** | Automated script to create Azure SQL Database (CLI method) |
| **setup-database-schema.ps1** | Script to apply Entity Framework migrations to your Azure SQL Database |
| **register-sql-provider.ps1** | Register Microsoft.Sql resource provider (one-time setup) |
| **find-available-regions.ps1** | Find available Azure regions for SQL Database |
| **SQL-DATABASE-SETUP-GUIDE.md** | Comprehensive guide with manual setup instructions and troubleshooting |
| **quick-reference.md** | Quick reference for common Azure SQL Database commands |
| **AZURE-AD-ONLY-AUTHENTICATION.md** | Guide for Azure AD-only authentication (required by some subscriptions) |
| **REGION-GUIDE.md** | Guide for choosing Azure regions |
| **TROUBLESHOOTING.md** | Complete troubleshooting guide for common issues |
| **QUICK-START-AZURE-AD.md** | Quick start for subscriptions with Azure AD-only policy |

## ?? Quick Start (3 Steps)

**?? Having issues with scripts?** Use the Azure Portal instead - see Option B below!

### Step 1: Create the Azure SQL Database

**Option A - Automated Scripts (Command-line)**
```powershell
# Edit the script to set your preferences
notepad .azure\create-sql-database.ps1

# Run the automated setup
.\.azure\create-sql-database.ps1
```

**Option B - Azure Portal (Recommended if scripts fail)** ?
1. Open: [PORTAL-QUICK-CHECKLIST.md](PORTAL-QUICK-CHECKLIST.md)
2. Follow the step-by-step checklist
3. Complete in browser at https://portal.azure.com
4. **Estimated time:** 15-20 minutes

**Option C - Manual CLI Commands**
```powershell
# Copy and run the commands from quick-reference.md
```

### Step 2: Update Configuration

After creating the database, update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
  }
}
```

Replace `YOUR-SERVER` with the SQL Server name from Step 1.

### Step 3: Apply Database Schema

```powershell
# Run the database schema setup script
.\.azure\setup-database-schema.ps1
```

This will:
- ? Create Entity Framework migrations (if needed)
- ? Apply migrations to Azure SQL Database
- ? Verify the setup
- ? Optionally run the application

## ?? What You'll Need

Before starting, ensure you have:

- ? **Azure Subscription** - [Create a free account](https://azure.microsoft.com/free/)
- ? **Azure CLI** - [Download here](https://aka.ms/installazurecliwindows)
- ? **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- ? **Permissions** - Ability to create resources in your Azure subscription

## ?? What Gets Created

The setup scripts will create:

1. **Resource Group** - Container for all resources
   - Default name: `rg-contosouniversity`
   - Location: Your choice (default: East US)

2. **Azure SQL Server** - Logical server instance
   - Globally unique name: `sql-contosouniversity-XXXX`
   - Azure AD authentication enabled
   - Firewall configured

3. **Azure SQL Database** - The actual database
   - Name: `ContosoUniversity`
   - Edition: Basic (can be scaled later)
   - Schema: Created via Entity Framework migrations

## ?? Cost Estimate

| Tier | Cost (approx) | Best For |
|------|---------------|----------|
| **Basic** | ~$5/month | Development, Testing, Small demos |
| **Standard S0** | ~$15/month | Small production workloads |
| **Standard S1** | ~$30/month | Medium production workloads |
| **Premium P1** | ~$465/month | High-performance production |

**Note**: You can change tiers at any time without data loss.

## ?? Authentication Methods

The application supports two authentication methods:

### 1. Managed Identity (Production - Recommended)
```
Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

**Local Development**: Run `az login` before running the app

**Azure Deployment**: Enable Managed Identity on your App Service

### 2. SQL Authentication (Development/Testing)
```
Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;User ID=sqladmin;Password=YOUR-PASSWORD;Encrypt=True;
```

**Note**: For local development, you can create `appsettings.Development.json` with SQL authentication.

## ??? Common Tasks

### Test Connection
```powershell
# Ensure you're logged in to Azure
az login

# Run the application
dotnet run

# Navigate to https://localhost:5001
```

### View Database in Azure Portal
```powershell
# Get portal URL
$rg = "rg-contosouniversity"
$server = "YOUR-SERVER-NAME"
$subscriptionId = (az account show --query id -o tsv)

Start-Process "https://portal.azure.com/#resource/subscriptions/$subscriptionId/resourceGroups/$rg/providers/Microsoft.Sql/servers/$server/databases/ContosoUniversity"
```

### Scale Database
```powershell
# Scale to Standard S0
az sql db update -g rg-contosouniversity -s YOUR-SERVER -n ContosoUniversity --edition Standard --service-objective S0
```

### Add Firewall Rule for New IP
```powershell
$myIp = (Invoke-WebRequest -Uri "https://api.ipify.org").Content
az sql server firewall-rule create -g rg-contosouniversity -s YOUR-SERVER -n MyNewIP --start-ip $myIp --end-ip $myIp
```

### Create Database Backup
```powershell
# Automatic backups are enabled by default
# Manual backup/export:
az sql db export -g rg-contosouniversity -s YOUR-SERVER -n ContosoUniversity `
    --storage-key-type StorageAccessKey `
    --storage-key YOUR-KEY `
    --storage-uri "https://STORAGE.blob.core.windows.net/backups/backup.bacpac" `
    --admin-user sqladmin `
    --admin-password YOUR-PASSWORD
```

## ?? Troubleshooting

### "Cannot connect to database"
1. Verify you're logged in: `az login`
2. Check firewall rules include your IP
3. Verify connection string is correct
4. Check Azure AD admin is configured

### "Login failed for user"
1. For Managed Identity: Ensure `az login` is executed
2. For SQL Auth: Verify username and password
3. Check if user has database permissions

### "Migrations failed to apply"
1. Verify connection string in `appsettings.json`
2. Ensure you have network access (firewall rules)
3. Check EF Core tools are installed: `dotnet ef --version`
4. Try installing: `dotnet tool install --global dotnet-ef`

### "Database not found"
1. Verify database name in connection string
2. Check database exists in Azure Portal
3. Ensure you're connected to the correct SQL Server

## ?? Additional Resources

- **Detailed Setup Guide**: [SQL-DATABASE-SETUP-GUIDE.md](SQL-DATABASE-SETUP-GUIDE.md)
- **Command Reference**: [quick-reference.md](quick-reference.md)
- **Azure SQL Documentation**: https://docs.microsoft.com/azure/azure-sql/
- **Managed Identity**: https://docs.microsoft.com/azure/active-directory/managed-identities-azure-resources/
- **EF Core Migrations**: https://docs.microsoft.com/ef/core/managing-schemas/migrations/

## ?? Getting Help

1. **Check the detailed guide**: [SQL-DATABASE-SETUP-GUIDE.md](SQL-DATABASE-SETUP-GUIDE.md)
2. **Review troubleshooting section** above
3. **Check Azure Portal** for resource status and metrics
4. **View Azure service health**: https://status.azure.com/
5. **Azure SQL Database forums**: https://docs.microsoft.com/answers/topics/azure-sql-database.html

## ? Verification Checklist

After setup, verify:

- [ ] Azure SQL Server created
- [ ] Azure SQL Database created
- [ ] Azure AD admin configured
- [ ] Firewall rules allow your IP
- [ ] Connection string updated in `appsettings.json`
- [ ] Logged in to Azure (`az login`)
- [ ] Entity Framework migrations applied
- [ ] Application runs successfully (`dotnet run`)
- [ ] Can connect to database and view data

## ?? Security Best Practices

1. ? **Use Managed Identity** in production
2. ? **Store SQL passwords** in Azure Key Vault (if using SQL auth)
3. ? **Limit firewall rules** to specific IPs
4. ? **Enable Advanced Threat Protection**
5. ? **Regular security audits** via Azure Security Center
6. ? **Monitor suspicious activities**
7. ? **Keep backups secure**

## ?? Next Steps After Setup

1. **Test the application** locally
2. **Deploy to Azure App Service or Container Apps**
3. **Enable Managed Identity** on your Azure deployment
4. **Grant database permissions** to the Managed Identity
5. **Set up CI/CD pipeline** for automated deployments
6. **Configure monitoring** with Application Insights
7. **Set up alerts** for database issues

---

**Questions?** Review the [SQL-DATABASE-SETUP-GUIDE.md](SQL-DATABASE-SETUP-GUIDE.md) for detailed instructions and troubleshooting.
