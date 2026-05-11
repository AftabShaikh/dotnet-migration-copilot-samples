# Azure SQL Database Setup - Azure Portal Step-by-Step Guide

This guide walks you through creating Azure SQL Database using the Azure Portal (web interface) instead of command-line scripts.

## ? Prerequisites

- Azure account with an active subscription
- Web browser
- Permissions to create resources (Contributor or Owner role)

## ?? Access the Azure Portal

1. Open your web browser
2. Navigate to: **https://portal.azure.com**
3. Sign in with your Azure AD account

---

## ?? Step-by-Step Instructions

### Step 1: Create a Resource Group

1. In the Azure Portal, click the **? menu** (top-left corner)
2. Click **"Resource groups"**
3. Click **"+ Create"** button at the top
4. Fill in the details:
   - **Subscription:** Select your subscription
   - **Resource group name:** `rg-contosouniversity`
   - **Region:** Select a region (e.g., **East US 2**, **Central US**, or **West US 2**)
     - ?? Avoid "East US" if it's showing unavailable
     - ? Recommended: **East US 2** or **Central US**
5. Click **"Review + create"**
6. Click **"Create"**
7. Wait for "Deployment complete" (a few seconds)

? **Resource Group Created!**

---

### Step 2: Create Azure SQL Server

1. In the Azure Portal search bar (top), type: **"SQL servers"**
2. Click **"SQL servers"** from the results
3. Click **"+ Create"** button at the top

#### **Basics Tab:**

4. Fill in the required information:
   - **Subscription:** Select your subscription
   - **Resource group:** Select **rg-contosouniversity** (the one you just created)
   - **Server name:** Enter a unique name (e.g., `sql-contosouniversity-1234`)
     - ?? Must be globally unique
     - ? Will show a green checkmark if available
   - **Location:** Select the **same region** as your resource group
     - ? Recommended: **East US 2**, **Central US**, or **West US 2**

#### **Authentication Section:**

?? **IMPORTANT:** Your subscription requires Azure AD-only authentication!

5. Under **"Authentication method"**, you have two options based on your subscription policy:

   **Option A: If Your Subscription Requires Azure AD-Only (Recommended)**
   - Select **"Use only Azure Active Directory (Azure AD) authentication"**
   - Click **"Set admin"** under "Azure AD admin"
   - In the panel that opens:
     - Search for your name or email
     - Select your account
     - Click **"Select"**
   - ? This is the secure option and matches your migrated application

   **Option B: If Azure AD-Only Is Not Required**
   - Select **"Use both SQL and Azure AD authentication"**
   - Click **"Set admin"** and select your Azure AD account (as above)
   - Under SQL authentication:
     - **Server admin login:** `sqladmin`
     - **Password:** Create a strong password (save it securely!)
     - **Confirm password:** Re-enter the password

6. Click **"Next: Networking >"**

#### **Networking Tab:**

7. Configure network access:
   - **Connectivity method:** Select **"Public endpoint"**
   - Under **Firewall rules:**
     - ? Check **"Allow Azure services and resources to access this server"**
     - ? Check **"Add current client IP address"**
       - This adds YOUR current IP so you can connect from your local machine

8. Click **"Next: Security >"**

#### **Security Tab:**

9. You can leave defaults or configure:
   - **Enable Microsoft Defender for SQL:** Select **"Not now"** (to save costs, can enable later)
   - **Ledger:** Leave unchecked (optional feature)

10. Click **"Next: Additional settings >"**

#### **Additional Settings Tab:**

11. Leave all defaults (can skip this tab)

12. Click **"Next: Tags >"**

#### **Tags Tab:**

13. (Optional) Add tags if your organization requires them:
    - Example: Name=`Environment`, Value=`Development`

14. Click **"Review + create"**

#### **Review + Create Tab:**

15. Review all settings
    - ? Verify the region is correct
    - ? Verify authentication is set to Azure AD-only (or both)
    - ? Verify firewall rules are configured

16. Click **"Create"**

17. Wait for deployment (usually 1-2 minutes)
    - You'll see "Deployment is in progress..."
    - Wait for "Your deployment is complete"

18. Click **"Go to resource"**

? **SQL Server Created!**

---

### Step 3: Create the Database

1. On your SQL Server page, click **"+ Create database"** (or find it in the left menu under "Databases")

2. Alternatively, start from scratch:
   - Go to Azure Portal home
   - Search for **"SQL databases"**
   - Click **"+ Create"**

#### **Basics Tab:**

3. Fill in the database details:
   - **Subscription:** Select your subscription
   - **Resource group:** Select **rg-contosouniversity**
   - **Database name:** `ContosoUniversity`
   - **Server:** Select the SQL server you just created
     - Should show: `sql-contosouniversity-XXXX.database.windows.net`
   - **Want to use SQL elastic pool?** Select **"No"**

4. Under **"Compute + storage"**:
   - Click **"Configure database"**

   **For Development/Testing (Cheapest ~$5/month):**
   - **Service tier:** Select **"Basic"**
   - **Data max size:** 2 GB (default)
   - Click **"Apply"**

   **For Production (More performance):**
   - **Service tier:** Select **"Standard"**
   - **Service objective:** Select **S0** (10 DTUs, ~$15/month)
   - Click **"Apply"**

5. Click **"Next: Networking >"**

#### **Networking Tab:**

6. Leave defaults:
   - Connectivity should inherit from server settings

7. Click **"Next: Security >"**

#### **Security Tab:**

8. Leave defaults (or configure as needed):
   - **Enable Microsoft Defender for SQL:** **Not now** (to save costs)

9. Click **"Next: Additional settings >"**

#### **Additional Settings Tab:**

10. Configure data source:
    - **Use existing data:** Select **"None"**
      - (The database will be empty; Entity Framework will create the schema)
    - **Database collation:** Leave default (`SQL_Latin1_General_CP1_CI_AS`)

11. Click **"Next: Tags >"**

12. (Optional) Add tags if needed

13. Click **"Review + create"**

#### **Review + Create:**

14. Review all settings:
    - ? Database name: ContosoUniversity
    - ? Server: Your SQL server
    - ? Pricing tier: Basic or Standard (as selected)

15. Click **"Create"**

16. Wait for deployment (usually 1-2 minutes)

17. Click **"Go to resource"**

? **Database Created!**

---

### Step 4: Configure Firewall Rules (If Not Done Earlier)

1. Go to your **SQL Server** (not the database)
   - Search for your server name in the portal
   - Or navigate: Resource Groups ? rg-contosouniversity ? Your SQL Server

2. In the left menu, click **"Networking"** (under Security)

3. Under **Firewall rules:**
   - ? Ensure **"Allow Azure services and resources to access this server"** is **ON**
   - ? Add your current IP if not already added:
     - Click **"+ Add your client IPv4 address"**
     - Your current IP will be auto-detected and added
     - Give it a name like: `MyLocalIP`

4. Click **"Save"** at the top

? **Firewall Configured!**

---

### Step 5: Get Your Connection Information

1. Go to your **SQL Database** (ContosoUniversity)
   - Navigate: Resource Groups ? rg-contosouniversity ? ContosoUniversity

2. In the left menu, click **"Connection strings"**

3. You'll see different connection string formats:
   - Click on **"ADO.NET"** tab

4. **DO NOT USE** the default connection string (it has placeholders)

5. **Build your connection string:**

   **For Azure AD-Only Authentication (Recommended):**
   ```
   Server=tcp://YOUR-SERVER-NAME.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
   ```

   Replace `YOUR-SERVER-NAME` with your actual server name (e.g., `sql-contosouniversity-1234`)

   **Example:**
   ```
   Server=tcp://sql-contosouniversity-1234.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
   ```

6. **Copy this connection string** - you'll need it for the next step!

---

### Step 6: Update Your Application Configuration

1. Open your project in Visual Studio or VS Code

2. Open the file: **`appsettings.json`**

3. Find the `ConnectionStrings` section

4. Replace the connection string with the one from Step 5:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=tcp://sql-contosouniversity-1234.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
     }
   }
   ```

   ?? Make sure to replace `sql-contosouniversity-1234` with YOUR actual server name!

5. **Save the file**

? **Application Configured!**

---

### Step 7: Login to Azure (For Local Development)

Since you're using Azure AD authentication, you need to login to Azure:

1. Open PowerShell or Terminal

2. Run:
   ```powershell
   az login
   ```

3. A browser window will open - sign in with your Azure AD account

4. Verify you're logged in:
   ```powershell
   az account show
   ```

? **Azure Login Complete!**

---

### Step 8: Apply Database Schema

Now create the database tables using Entity Framework migrations:

1. In PowerShell/Terminal, navigate to your project folder:
   ```powershell
   cd ContosoUniversity
   ```

2. Create initial migration (if you don't have migrations yet):
   ```powershell
   dotnet ef migrations add InitialCreate
   ```

3. Apply migration to create tables:
   ```powershell
   dotnet ef database update
   ```

   This will:
   - ? Connect to your Azure SQL Database
   - ? Create all tables
   - ? Set up the schema

4. If successful, you'll see:
   ```
   Done.
   ```

? **Database Schema Created!**

---

### Step 9: Run Your Application

1. Build the application:
   ```powershell
   dotnet build
   ```

2. Run the application:
   ```powershell
   dotnet run
   ```

3. Open your browser to:
   ```
   https://localhost:5001
   ```

4. The application will:
   - ? Connect to Azure SQL Database
   - ? Run the DbInitializer to seed data
   - ? Display the ContosoUniversity application

? **Application Running with Azure SQL Database!**

---

## ?? Verify Everything Works

### Check Database in Portal

1. Go to Azure Portal
2. Navigate to: Resource Groups ? rg-contosouniversity ? ContosoUniversity (database)
3. Click **"Query editor (preview)"** in the left menu
4. Login with **Azure Active Directory** authentication
5. Run a test query:
   ```sql
   SELECT COUNT(*) FROM Students;
   ```

   Should return the number of students (8 if seed data was loaded)

### Check in Your Application

1. Navigate to: https://localhost:5001/Students
2. You should see the list of students
3. Try creating/editing/deleting a student
4. Verify changes are saved

---

## ?? Important Information to Save

Make sure to save these details:

| Item | Value | Where to Find |
|------|-------|---------------|
| **Resource Group** | `rg-contosouniversity` | You created this |
| **SQL Server Name** | `sql-contosouniversity-XXXX` | Step 2 |
| **SQL Server FQDN** | `sql-contosouniversity-XXXX.database.windows.net` | Connection strings |
| **Database Name** | `ContosoUniversity` | Step 3 |
| **Region** | e.g., `East US 2` | Step 1 & 2 |
| **Authentication** | Azure AD-only | Step 2 |
| **Your Azure AD Email** | your-email@domain.com | You know this |

---

## ?? Troubleshooting

### Cannot Connect from Local Machine

**Problem:** Firewall blocking your IP

**Solution:**
1. Go to SQL Server ? Networking
2. Click "+ Add your client IPv4 address"
3. Click "Save"

### Login Failed for User

**Problem:** Not logged in to Azure

**Solution:**
```powershell
az login
az account show
```

### Cannot Find Database

**Problem:** Wrong server or database name

**Solution:**
1. Go to Azure Portal
2. Navigate to your database
3. Check Connection Strings for the correct names
4. Update `appsettings.json`

### Migration Fails

**Problem:** EF Core tools not installed

**Solution:**
```powershell
dotnet tool install --global dotnet-ef
dotnet ef --version
```

---

## ?? Cost Estimate

With this setup:

| Resource | Tier | Estimated Cost |
|----------|------|----------------|
| SQL Server | Free | $0/month |
| SQL Database | Basic (2GB) | ~$5/month |
| **Total** | | **~$5/month** |

You can scale up/down anytime:
- Basic: ~$5/month
- Standard S0: ~$15/month
- Standard S1: ~$30/month

---

## ?? Security Notes

### Azure AD-Only Authentication

- ? No passwords to manage
- ? Uses your Azure AD identity
- ? More secure than SQL authentication
- ? Supports MFA (Multi-Factor Authentication)

### Local Development

Always run `az login` before running your app locally.

### Azure Deployment

When deploying to Azure:
1. Enable Managed Identity on your App Service
2. Grant database permissions to the Managed Identity
3. Use the same connection string (no changes needed!)

---

## ?? Next Steps

### For Production Deployment

1. **Scale the database** to Standard or Premium tier
2. **Enable Advanced Threat Protection**
3. **Set up automated backups** (enabled by default)
4. **Configure geo-replication** (optional, for high availability)
5. **Deploy to Azure App Service** with Managed Identity

### Grant Database Access to Other Users

1. Go to Azure Portal ? SQL Database ? Query editor
2. Login with your Azure AD account
3. Run:
   ```sql
   -- Create user for another Azure AD user
   CREATE USER [other-user@domain.com] FROM EXTERNAL PROVIDER;

   -- Grant permissions
   ALTER ROLE db_datareader ADD MEMBER [other-user@domain.com];
   ALTER ROLE db_datawriter ADD MEMBER [other-user@domain.com];
   ```

### Monitor Your Database

1. Go to your SQL Database in Azure Portal
2. Click "Metrics" to see:
   - DTU usage
   - Storage usage
   - Active connections
3. Set up alerts for high usage

---

## ? Success Checklist

After following this guide, you should have:

- [x] Resource group created
- [x] SQL Server created with Azure AD authentication
- [x] ContosoUniversity database created
- [x] Firewall rules configured
- [x] Connection string updated in `appsettings.json`
- [x] Logged in to Azure with `az login`
- [x] Database schema created with `dotnet ef database update`
- [x] Application running and connecting to Azure SQL Database
- [x] Can view/create/edit/delete data in the application

---

## ?? Congratulations!

You've successfully created and configured Azure SQL Database using the Azure Portal!

Your ContosoUniversity application is now running with Azure SQL Database instead of LocalDB.

**Questions?** See the troubleshooting section above or refer to:
- [AZURE-AD-ONLY-AUTHENTICATION.md](AZURE-AD-ONLY-AUTHENTICATION.md)
- [TROUBLESHOOTING.md](TROUBLESHOOTING.md)
- Azure SQL Documentation: https://docs.microsoft.com/azure/azure-sql/
