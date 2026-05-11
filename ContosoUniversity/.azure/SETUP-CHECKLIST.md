# Azure SQL Database Setup Checklist

Use this checklist to track your progress through the Azure SQL Database setup.

## ?? Pre-Setup Checklist

- [ ] Azure subscription available
- [ ] Azure CLI installed and working (`az --version`)
- [ ] .NET 8 SDK installed (`dotnet --version`)
- [ ] Logged in to Azure (`az login`)
- [ ] Verified current subscription (`az account show`)

## ??? Database Creation Checklist

### Option A: Automated Setup (Recommended)
- [ ] Opened `.azure/create-sql-database.ps1` in editor
- [ ] Updated configuration values:
  - [ ] `$resourceGroupName`
  - [ ] `$location`
  - [ ] `$myEmailAddress`
- [ ] Ran the script: `.\.azure\create-sql-database.ps1`
- [ ] Script completed successfully
- [ ] **SAVED** SQL Server name, database name, and admin credentials
- [ ] Configuration file created: `.azure/sql-database-config.txt`

### Option B: Manual Setup
- [ ] Created resource group in Azure Portal
- [ ] Created Azure SQL Server
- [ ] Set Azure AD admin on SQL Server
- [ ] Created ContosoUniversity database
- [ ] Configured firewall rules
- [ ] Noted down server name and database name

## ?? Application Configuration Checklist

- [ ] Opened `appsettings.json`
- [ ] Updated connection string with actual server name
- [ ] Updated connection string with actual database name
- [ ] Verified connection string format is correct
- [ ] (Optional) Created `appsettings.Development.json` for local SQL auth

**Example connection string:**
```
Server=tcp://sql-contosouniversity-1234.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

## ??? Database Schema Setup Checklist

- [ ] Ensured Azure CLI login is active (`az login`)
- [ ] Ran schema setup script: `.\.azure\setup-database-schema.ps1`
- [ ] Migrations were created (if needed)
- [ ] Migrations applied successfully
- [ ] Database schema verified

**OR Manual Migration:**
- [ ] Created initial migration: `dotnet ef migrations add InitialCreate`
- [ ] Applied migration: `dotnet ef database update`
- [ ] Verified migration succeeded

## ?? Testing Checklist

- [ ] Logged in to Azure: `az login`
- [ ] Built the project: `dotnet build`
- [ ] Ran the application: `dotnet run`
- [ ] Application started without errors
- [ ] Navigated to https://localhost:5001
- [ ] Application connected to database successfully
- [ ] Seed data loaded correctly
- [ ] Can view Students, Courses, Instructors, Departments

## ?? Security Checklist

- [ ] Admin password saved securely (use password manager)
- [ ] Connection string does NOT contain hardcoded passwords in source control
- [ ] Firewall rules reviewed and limited to necessary IPs
- [ ] Azure AD admin configured on SQL Server
- [ ] Managed Identity authentication working locally (`az login`)

## ?? Azure Portal Verification Checklist

Visit Azure Portal and verify:

- [ ] Resource group exists
- [ ] SQL Server resource visible
- [ ] Database resource visible
- [ ] Database status shows "Online"
- [ ] Azure AD admin is set
- [ ] Firewall rules are configured
- [ ] Database size and tier are correct

**Portal Link:**
```powershell
# Run this to open portal
$subscriptionId = (az account show --query id -o tsv)
Start-Process "https://portal.azure.com/#resource/subscriptions/$subscriptionId/resourceGroups/rg-contosouniversity"
```

## ?? Documentation Checklist

- [ ] Saved SQL Server name
- [ ] Saved database name
- [ ] Saved admin username
- [ ] Saved admin password (securely!)
- [ ] Saved resource group name
- [ ] Saved Azure region
- [ ] Connection string documented
- [ ] Firewall rules documented

**Location:** `.azure/sql-database-config.txt`

## ?? Deployment Preparation Checklist

For future Azure deployment:

- [ ] Understand how to enable Managed Identity on App Service
- [ ] Know how to grant database permissions to Managed Identity
- [ ] Connection string ready for production (using Managed Identity)
- [ ] Backup strategy understood
- [ ] Monitoring plan in place

## ? Final Verification

Run through these quick checks:

```powershell
# 1. Azure login works
az login

# 2. Can list databases
az sql db list -g rg-contosouniversity -s YOUR-SERVER-NAME -o table

# 3. Application builds
dotnet build

# 4. Application runs
dotnet run

# 5. Can access application
# Open browser to https://localhost:5001
```

- [ ] All 5 checks passed ?

## ?? Support Resources

If you encounter issues, review:

- [ ] [SQL-DATABASE-SETUP-GUIDE.md](.azure/SQL-DATABASE-SETUP-GUIDE.md) - Detailed guide
- [ ] [quick-reference.md](.azure/quick-reference.md) - Common commands
- [ ] [README.md](.azure/README.md) - Overview and troubleshooting

## ?? Success Criteria

You've successfully completed setup when:

- ? Azure SQL Database is created and online
- ? Application connects to Azure SQL Database
- ? Database schema is created via migrations
- ? Seed data is loaded
- ? Application runs without errors
- ? Can perform CRUD operations on entities

---

## ?? Setup Status

| Component | Status | Notes |
|-----------|--------|-------|
| Azure SQL Server | ? Not Started / ?? In Progress / ? Complete | |
| Azure SQL Database | ? Not Started / ?? In Progress / ? Complete | |
| Connection String | ? Not Started / ?? In Progress / ? Complete | |
| Database Schema | ? Not Started / ?? In Progress / ? Complete | |
| Application Testing | ? Not Started / ?? In Progress / ? Complete | |

---

**Last Updated:** [Your Date]

**Setup Completed By:** [Your Name]

**Notes:**
```
[Add any additional notes or observations here]
```
