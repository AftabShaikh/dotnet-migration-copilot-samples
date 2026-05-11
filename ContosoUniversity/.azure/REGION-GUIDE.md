# Azure Region Quick Reference

## ?? East US Currently Unavailable

The error **"Location 'East US' is not accepting creation of new Windows Azure SQL Database servers"** means that region is at capacity.

## ? Recommended Alternative Regions

### **Best Alternatives for East US**

| Region Code | Location | Notes |
|------------|----------|-------|
| **eastus2** | East US 2 (Virginia) | ? **RECOMMENDED** - Same general area as East US |
| **centralus** | Central US (Iowa) | ? Good availability, central location |
| **southcentralus** | South Central US (Texas) | Good for southern US |
| **northcentralus** | North Central US (Illinois) | Good for midwest US |

### **West Coast US Options**

| Region Code | Location |
|------------|----------|
| **westus2** | West US 2 (Washington) |
| **westus3** | West US 3 (Arizona) |
| **westcentralus** | West Central US (Wyoming) |

### **European Options**

| Region Code | Location |
|------------|----------|
| **westeurope** | West Europe (Netherlands) |
| **northeurope** | North Europe (Ireland) |
| **uksouth** | UK South (London) |

## ?? Find All Available Regions

Run this script to see all currently available regions:

```powershell
.\.azure\find-available-regions.ps1
```

## ?? How to Change Region

### Method 1: Edit the Script (Recommended)

1. Open the script:
```powershell
notepad .\.azure\create-sql-database.ps1
```

2. Find this line (near the top):
```powershell
$location = "eastus"
```

3. Change it to one of the alternatives:
```powershell
$location = "eastus2"  # Recommended alternative
```

4. Save and run:
```powershell
.\.azure\create-sql-database.ps1
```

### Method 2: Quick Override

You can also manually specify the region when creating resources:

```powershell
# Set the region variable before running the script
$location = "eastus2"

# Then run the script
.\.azure\create-sql-database.ps1
```

## ?? Region Selection Guide

### Choose Based On:

**1. Geographic Proximity to Users**
- US East Coast ? `eastus2`, `centralus`
- US West Coast ? `westus2`, `westus3`
- Europe ? `westeurope`, `northeurope`
- Asia ? `southeastasia`, `eastasia`

**2. Existing Azure Resources**
- Choose the **same region** as your other Azure resources for:
  - Lower latency
  - Lower data transfer costs
  - Better performance

**3. Availability**
- If one region is unavailable, try nearby regions
- `eastus2` is usually a good alternative to `eastus`

## ?? Popular Region Choices

### For US Applications:

1. **East US 2** (`eastus2`) - Most reliable
2. **Central US** (`centralus`) - Good balance
3. **West US 2** (`westus2`) - West coast

### For European Applications:

1. **West Europe** (`westeurope`) - Most popular
2. **North Europe** (`northeurope`) - Alternative
3. **UK South** (`uksouth`) - UK-specific

### For Global Applications:

Consider **multiple regions** with geo-replication for high availability.

## ?? Cost Considerations

- Most regions have **similar pricing**
- Some regions may have slight price variations
- Check pricing: https://azure.microsoft.com/pricing/details/sql-database/

## ?? Can I Change Later?

**Yes**, but with some effort:
- You can create a new SQL Server in a different region
- Export/import your database
- Update connection strings

**Better to choose the right region initially!**

## ? Quick Fix for Your Error

**Immediate solution:**

1. Edit `.azure/create-sql-database.ps1`
2. Change line 12 from:
```powershell
$location = "eastus"
```
   to:
```powershell
$location = "eastus2"
```
3. Save and run the script

## ??? Verify Region Availability

Before creating resources:

```powershell
# Check if a specific region is available
az provider show --namespace Microsoft.Sql --query "resourceTypes[?resourceType=='servers'].locations[]" -o json

# Or use our helper script
.\.azure\find-available-regions.ps1
```

## ?? Region Code Reference

Common region name ? code mappings:

| Display Name | Region Code |
|-------------|-------------|
| East US | eastus |
| East US 2 | eastus2 |
| Central US | centralus |
| West US 2 | westus2 |
| West US 3 | westus3 |
| North Europe | northeurope |
| West Europe | westeurope |
| UK South | uksouth |
| Southeast Asia | southeastasia |
| Japan East | japaneast |
| Australia East | australiaeast |

**Full list:** Run `.\.azure\find-available-regions.ps1`

## ? Recommended Action

**For your situation (replacing East US):**

```powershell
# 1. Update the script to use East US 2
notepad .\.azure\create-sql-database.ps1
# Change $location = "eastus" to $location = "eastus2"

# 2. Run the updated script
.\.azure\create-sql-database.ps1
```

**East US 2** is:
- ? In the same geographic area (Virginia)
- ? Usually very available
- ? Similar latency characteristics
- ? Same pricing tier

---

**Need help choosing?** Run:
```powershell
.\.azure\find-available-regions.ps1
```
