# Azure SQL Database - Quick Portal Setup Checklist

Follow these steps in order. Check off each step as you complete it.

## ?? Portal Setup Checklist

### Before You Start
- [ ] Open browser and go to **https://portal.azure.com**
- [ ] Sign in with your Azure AD account
- [ ] Verify you have an active subscription

---

## Step 1: Create Resource Group (2 minutes)

- [ ] Click ? menu ? **Resource groups**
- [ ] Click **+ Create**
- [ ] Enter name: `rg-contosouniversity`
- [ ] Select region: **East US 2** (or **Central US**, **West US 2**)
  - ?? **Avoid "East US"** - often at capacity
- [ ] Click **Review + create** ? **Create**
- [ ] Wait for "Deployment complete"

? **Resource Group Created**

---

## Step 2: Create SQL Server (5 minutes)

- [ ] Search for **"SQL servers"** in top search bar
- [ ] Click **+ Create**

### Basics:
- [ ] Subscription: Select yours
- [ ] Resource group: **rg-contosouniversity**
- [ ] Server name: `sql-contosouniversity-XXXX` (make it unique)
- [ ] Location: **Same as resource group** (e.g., East US 2)

### Authentication (IMPORTANT):
- [ ] Select **"Use only Azure Active Directory (Azure AD) authentication"**
  - ?? Your subscription requires this!
- [ ] Click **Set admin** ? Search for your name ? Select ? **Select**

### Networking:
- [ ] Click **Next: Networking**
- [ ] Connectivity: **Public endpoint**
- [ ] ? Check **"Allow Azure services..."**
- [ ] ? Check **"Add current client IP address"**

### Create:
- [ ] Click **Next** through Security, Additional settings, Tags
- [ ] Click **Review + create**
- [ ] Verify settings, then **Create**
- [ ] Wait for "Deployment complete" (~2 minutes)
- [ ] Click **Go to resource**

? **SQL Server Created**

**SAVE THIS:** Server name: `sql-contosouniversity-______.database.windows.net`

---

## Step 3: Create Database (3 minutes)

- [ ] On your SQL Server page, click **+ Create database**
  - Or search **"SQL databases"** ? **+ Create**

### Basics:
- [ ] Subscription: Select yours
- [ ] Resource group: **rg-contosouniversity**
- [ ] Database name: `ContosoUniversity`
- [ ] Server: Select your SQL server
- [ ] Elastic pool: **No**

### Compute + Storage:
- [ ] Click **Configure database**
- [ ] Service tier: **Basic** (cheapest, ~$5/month)
- [ ] Click **Apply**

### Create:
- [ ] Click **Next** through sections
- [ ] Additional settings ? Use existing data: **None**
- [ ] Click **Review + create**
- [ ] Click **Create**
- [ ] Wait for deployment (~2 minutes)

? **Database Created**

---

## Step 4: Get Connection String (1 minute)

- [ ] Go to your **ContosoUniversity database**
- [ ] Click **Connection strings** (left menu)
- [ ] **IGNORE** the default string (has placeholders)

### Build your connection string:

Replace `YOUR-SERVER-NAME` with your actual server name:

```
Server=tcp://YOUR-SERVER-NAME.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

**Example:**
```
Server=tcp://sql-contosouniversity-1234.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True
```

- [ ] **Copy this connection string** (you'll need it next)

? **Connection String Ready**

---

## Step 5: Update Application (2 minutes)

- [ ] Open Visual Studio or VS Code
- [ ] Open file: **appsettings.json**
- [ ] Find the `ConnectionStrings` section
- [ ] Replace the connection string with yours:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp://YOUR-SERVER.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;TrustServerCertificate=True"
  }
}
```

- [ ] Save the file

? **Application Updated**

---

## Step 6: Login to Azure CLI (1 minute)

- [ ] Open PowerShell or Terminal
- [ ] Run: `az login`
- [ ] Browser opens ? Sign in with your Azure AD account
- [ ] Verify: `az account show`

? **Azure CLI Logged In**

---

## Step 7: Create Database Schema (2 minutes)

- [ ] In PowerShell/Terminal, go to project folder:
  ```powershell
  cd ContosoUniversity
  ```

- [ ] Create migration (if needed):
  ```powershell
  dotnet ef migrations add InitialCreate
  ```

- [ ] Apply migration:
  ```powershell
  dotnet ef database update
  ```

- [ ] Wait for "Done."

? **Database Schema Created**

---

## Step 8: Run Application (1 minute)

- [ ] Run: `dotnet run`
- [ ] Open browser: **https://localhost:5001**
- [ ] Navigate to **Students** page
- [ ] Verify you see the list of students

? **Application Running!**

---

## ?? Success!

You should now have:
- ? Azure SQL Server with Azure AD authentication
- ? ContosoUniversity database
- ? Application connected to Azure SQL
- ? Database tables created
- ? Sample data loaded

---

## ?? Save This Information

| Item | Your Value |
|------|------------|
| Resource Group | `rg-contosouniversity` |
| SQL Server Name | `sql-contosouniversity-______` |
| Database Name | `ContosoUniversity` |
| Region | `_____________` |
| Connection String | (in appsettings.json) |

---

## ?? Quick Troubleshooting

### Can't connect from local machine?
```powershell
# Go to Azure Portal ? SQL Server ? Networking
# Add your current IP address
```

### Login failed?
```powershell
az login
az account show
```

### Migration failed?
```powershell
# Install EF Core tools
dotnet tool install --global dotnet-ef

# Try again
dotnet ef database update
```

### Can't find the portal resources?
```
Azure Portal ? Resource groups ? rg-contosouniversity
```

---

## ?? Full Documentation

For detailed explanations, see:
- **[PORTAL-SETUP-GUIDE.md](PORTAL-SETUP-GUIDE.md)** ? Complete step-by-step guide
- **[AZURE-AD-ONLY-AUTHENTICATION.md](AZURE-AD-ONLY-AUTHENTICATION.md)** ? Authentication details
- **[TROUBLESHOOTING.md](TROUBLESHOOTING.md)** ? Common issues and solutions

---

**Total Time: ~15-20 minutes**

Good luck! ??
