# ?? Quick Reference - ContosoUniversity Deployment

## ? Deployment Complete!

**Your app is live:** https://ca-contosouniversity.ambitiousstone-bcd5b36a.canadacentral.azurecontainerapps.io

---

## ?? NEXT STEP REQUIRED

**Grant database access** by running this SQL script in Azure Portal Query Editor:

```sql
CREATE USER [ca-contosouniversity] FROM EXTERNAL PROVIDER;
GO

ALTER ROLE db_datareader ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_datawriter ADD MEMBER [ca-contosouniversity];
ALTER ROLE db_ddladmin ADD MEMBER [ca-contosouniversity];
GO
```

**How to run:**
1. Go to: portal.azure.com ? SQL Databases ? ContosoUniversity ? Query editor
2. Login with Azure AD
3. Paste and execute the SQL above

OR use the saved script: `.azure/grant-sql-access.sql`

---

## ?? Resources Created

| Resource | Name |
|----------|------|
| Container Registry | acrcontosouniv7036.azurecr.io |
| Container App | ca-contosouniversity |
| Container Environment | cae-contosouniversity |
| Managed Identity | System-Assigned (enabled) |

---

## ?? Common Commands

### View Logs
```bash
az containerapp logs show --name ca-contosouniversity --resource-group rg-contosouniversity --follow
```

### Update App (after code changes)
```bash
az acr login --name acrcontosouniv7036
docker build -t acrcontosouniv7036.azurecr.io/contosouniversity:latest .
docker push acrcontosouniv7036.azurecr.io/contosouniversity:latest
az containerapp update --name ca-contosouniversity --resource-group rg-contosouniversity --image acrcontosouniv7036.azurecr.io/contosouniversity:latest
```

### Check Status
```bash
az containerapp show --name ca-contosouniversity --resource-group rg-contosouniversity --query "properties.runningStatus"
```

---

## ?? Key Files

- `Dockerfile` - Container definition
- `.azure/deployment-summary.md` - Full deployment guide
- `.azure/grant-sql-access.sql` - Database access script
- `.azure/summary.copilot.md` - Detailed summary

---

## ?? Need Help?

See `.azure/deployment-summary.md` for:
- Detailed troubleshooting
- Monitoring setup
- CI/CD configuration
- Next steps

---

**Status:** ? Deployed Successfully  
**Action Needed:** Execute SQL script to enable database access
