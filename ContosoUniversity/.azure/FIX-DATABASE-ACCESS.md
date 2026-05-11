# ?? URGENT: Fix Database Access Error

## Current Error
```
Login failed for user '<token-identified principal>'
```

**What this means:** Your Container App's Managed Identity is successfully authenticating to Azure, but there's no database user created for it in the ContosoUniversity database.

---

## ? Solution: Create Database User

You need to execute a SQL script to create a database user for the Managed Identity.

### **Option 1: Azure Portal Query Editor (EASIEST - 2 minutes)**

#### Step-by-Step Instructions:

1. **Open Azure Portal**
   - Go to: https://portal.azure.com

2. **Navigate to your database**
   - Search for "ContosoUniversity" in the top search bar
   - Click on the **ContosoUniversity** SQL Database (not the server)

3. **Open Query Editor**
   - In the left menu, click **Query editor (preview)**
   - If prompted to enable, click **Enable**

4. **Login**
   - Select **Active Directory authentication**
   - Click **Continue as admin@MngEnvMCAP689724.onmicrosoft.com**
   - You should see "Connected successfully"

5. **Execute the SQL Script**
   - Copy and paste this EXACT SQL into the query window:

```sql
-- Create database user for Container App's Managed Identity
CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER;
GO

-- Grant necessary permissions
ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity];
GO

-- Verify the user was created
SELECT name, type_desc, authentication_type_desc
FROM sys.database_principals
WHERE name = 'ca-contosouniversity';
GO
```

6. **Click "Run"** (or press F5)

7. **Verify Success**
   - You should see "Query succeeded" message
   - The verification query should show one row with the user details

8. **Test Your Application**
   - Wait 30 seconds for the container to restart
   - Visit: https://ca-contosouniversity.ambitiousstone-bcd5b36a.canadacentral.azurecontainerapps.io
   - The error should be gone!

---

### **Option 2: Azure Data Studio (If you have it installed)**

1. **Connect to SQL Server**
   - Server: `sql-contosouniversity-7036.database.windows.net`
   - Authentication Type: **Azure Active Directory - Universal with MFA**
   - Account: admin@MngEnvMCAP689724.onmicrosoft.com
   - Database: `ContosoUniversity`

2. **Execute Script**
   - Open a new query window
   - Paste the SQL script from above
   - Execute (F5 or click Run)

---

### **Option 3: Visual Studio SQL Server Object Explorer**

1. **Open SQL Server Object Explorer** (View ? SQL Server Object Explorer)
2. **Add SQL Server**
   - Right-click "SQL Server" ? Add SQL Server
   - Server name: `sql-contosouniversity-7036.database.windows.net`
   - Authentication: **Azure Active Directory - Universal**
   - Click Connect

3. **Execute Query**
   - Expand server ? Databases ? ContosoUniversity
   - Right-click ? New Query
   - Paste the SQL script
   - Execute

---

### **Option 4: PowerShell with SqlServer Module**

If you have the SqlServer PowerShell module installed:

```powershell
# Install SqlServer module if needed
Install-Module -Name SqlServer -Scope CurrentUser -Force

# Get access token
$token = (az account get-access-token --resource https://database.windows.net --query accessToken -o tsv)

# Execute SQL
$query = @"
CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity];
"@

Invoke-Sqlcmd -ServerInstance "sql-contosouniversity-7036.database.windows.net" `
              -Database "ContosoUniversity" `
              -AccessToken $token `
              -Query $query
```

---

## ?? How to Verify It Worked

### Check Container Logs (Should show no errors):
```bash
az containerapp logs show --name ca-contosouniversity --resource-group rg-contosouniversity --follow
```

### Test the Application:
Open in browser: https://ca-contosouniversity.ambitiousstone-bcd5b36a.canadacentral.azurecontainerapps.io

You should see the application load without errors!

---

## ?? What the SQL Script Does

1. **CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER**
   - Creates a database user linked to your Container App's Managed Identity
   - The name must match your Container App name exactly

2. **ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity]**
   - Grants READ permission to all tables

3. **ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity]**
   - Grants INSERT, UPDATE, DELETE permission to all tables

4. **ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity]**
   - Grants permission to create/modify database schema (needed for EF Core migrations)

---

## ?? Expected Timeline

- **Execute SQL script:** 1 minute
- **Container auto-restart:** 30 seconds
- **Application ready:** ~2 minutes total

---

## ? Troubleshooting

### "Cannot connect to database" in Query Editor
- Make sure you selected **Active Directory authentication**
- Ensure you're logged in as admin@MngEnvMCAP689724.onmicrosoft.com
- Check firewall rules allow your IP (Query Editor should automatically add it)

### "User already exists" error
If the user already exists but still getting errors, try:
```sql
-- Drop and recreate
DROP USER IF EXISTS [ca-contosouniversity];
GO
CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER;
GO
-- Grant permissions again
ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity];
GO
```

### Still seeing errors after running SQL
1. Wait 1-2 minutes for container to fully restart
2. Force restart the container:
   ```bash
   az containerapp revision restart --name ca-contosouniversity --resource-group rg-contosouniversity
   ```
3. Check logs for new errors:
   ```bash
   az containerapp logs show --name ca-contosouniversity --resource-group rg-contosouniversity --tail 50
   ```

---

## ?? Need More Help?

If you continue to see errors after executing the SQL script:
1. Share the latest container logs
2. Verify the user was created:
   ```sql
   SELECT name, type_desc FROM sys.database_principals WHERE name = 'ca-contosouniversity';
   ```
3. Check the connection string in the Container App configuration

---

**?? Recommended Next Step: Use Azure Portal Query Editor (Option 1) - it's the fastest and easiest method!**
