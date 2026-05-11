# Find Available Azure Regions for SQL Database
# This script checks which regions can accept new Azure SQL Database servers

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Finding Available Azure Regions for SQL Database" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

# Check if logged in to Azure
Write-Host "Checking Azure login status..." -ForegroundColor Yellow
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account) {
    Write-Host "Not logged in to Azure. Please login..." -ForegroundColor Red
    az login
    $account = az account show | ConvertFrom-Json
}

Write-Host "? Logged in to subscription: $($account.name)" -ForegroundColor Green
Write-Host ""

# Get all locations that support SQL servers
Write-Host "Checking available regions for Azure SQL Database..." -ForegroundColor Yellow
Write-Host "Please wait, this may take a moment..." -ForegroundColor White
Write-Host ""

try {
    # Get locations that support Microsoft.Sql/servers
    $sqlLocations = az provider show --namespace Microsoft.Sql --query "resourceTypes[?resourceType=='servers'].locations[]" -o json | ConvertFrom-Json

    if ($sqlLocations.Count -eq 0) {
        Write-Host "? Could not retrieve available regions" -ForegroundColor Red
        Write-Host "The Microsoft.Sql provider may not be registered." -ForegroundColor Yellow
        Write-Host "Run: .\.azure\register-sql-provider.ps1" -ForegroundColor White
        exit 1
    }

    Write-Host "? Found $($sqlLocations.Count) regions that support Azure SQL Database" -ForegroundColor Green
    Write-Host ""

    # Common US regions
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "RECOMMENDED US REGIONS" -ForegroundColor Green
    Write-Host "=====================================================================" -ForegroundColor Cyan

    $usRegions = @(
        @{Name="East US 2"; DisplayName="East US 2 (Virginia)"; Region="eastus2"},
        @{Name="Central US"; DisplayName="Central US (Iowa)"; Region="centralus"},
        @{Name="West US 2"; DisplayName="West US 2 (Washington)"; Region="westus2"},
        @{Name="West US 3"; DisplayName="West US 3 (Arizona)"; Region="westus3"},
        @{Name="South Central US"; DisplayName="South Central US (Texas)"; Region="southcentralus"},
        @{Name="North Central US"; DisplayName="North Central US (Illinois)"; Region="northcentralus"}
    )

    foreach ($region in $usRegions) {
        $available = $sqlLocations -contains $region.Name
        if ($available) {
            Write-Host "  ? $($region.DisplayName.PadRight(35)) ? Use: " -NoNewline -ForegroundColor Green
            Write-Host "$($region.Region)" -ForegroundColor White
        }
    }

    Write-Host ""
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "OTHER US REGIONS" -ForegroundColor Yellow
    Write-Host "=====================================================================" -ForegroundColor Cyan

    $otherUsRegions = @(
        @{Name="East US"; DisplayName="East US (Virginia)"; Region="eastus"},
        @{Name="West US"; DisplayName="West US (California)"; Region="westus"},
        @{Name="West Central US"; DisplayName="West Central US (Wyoming)"; Region="westcentralus"}
    )

    foreach ($region in $otherUsRegions) {
        $available = $sqlLocations -contains $region.Name
        if ($available) {
            Write-Host "  ? $($region.DisplayName.PadRight(35)) ? Use: " -NoNewline -ForegroundColor Green
            Write-Host "$($region.Region)" -ForegroundColor White
        } else {
            Write-Host "  ? $($region.DisplayName.PadRight(35)) ? " -NoNewline -ForegroundColor Red
            Write-Host "NOT AVAILABLE" -ForegroundColor Red
        }
    }

    Write-Host ""
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "EUROPEAN REGIONS" -ForegroundColor Yellow
    Write-Host "=====================================================================" -ForegroundColor Cyan

    $euRegions = @(
        @{Name="West Europe"; DisplayName="West Europe (Netherlands)"; Region="westeurope"},
        @{Name="North Europe"; DisplayName="North Europe (Ireland)"; Region="northeurope"},
        @{Name="UK South"; DisplayName="UK South (London)"; Region="uksouth"},
        @{Name="UK West"; DisplayName="UK West (Cardiff)"; Region="ukwest"},
        @{Name="France Central"; DisplayName="France Central (Paris)"; Region="francecentral"},
        @{Name="Germany West Central"; DisplayName="Germany West Central (Frankfurt)"; Region="germanywestcentral"},
        @{Name="Switzerland North"; DisplayName="Switzerland North (Zurich)"; Region="switzerlandnorth"}
    )

    foreach ($region in $euRegions) {
        $available = $sqlLocations -contains $region.Name
        if ($available) {
            Write-Host "  ? $($region.DisplayName.PadRight(40)) ? Use: " -NoNewline -ForegroundColor Green
            Write-Host "$($region.Region)" -ForegroundColor White
        }
    }

    Write-Host ""
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "ASIA PACIFIC REGIONS" -ForegroundColor Yellow
    Write-Host "=====================================================================" -ForegroundColor Cyan

    $asiaRegions = @(
        @{Name="Southeast Asia"; DisplayName="Southeast Asia (Singapore)"; Region="southeastasia"},
        @{Name="East Asia"; DisplayName="East Asia (Hong Kong)"; Region="eastasia"},
        @{Name="Australia East"; DisplayName="Australia East (Sydney)"; Region="australiaeast"},
        @{Name="Australia Southeast"; DisplayName="Australia Southeast (Melbourne)"; Region="australiasoutheast"},
        @{Name="Japan East"; DisplayName="Japan East (Tokyo)"; Region="japaneast"},
        @{Name="Japan West"; DisplayName="Japan West (Osaka)"; Region="japanwest"},
        @{Name="Korea Central"; DisplayName="Korea Central (Seoul)"; Region="koreacentral"},
        @{Name="Central India"; DisplayName="Central India (Pune)"; Region="centralindia"}
    )

    foreach ($region in $asiaRegions) {
        $available = $sqlLocations -contains $region.Name
        if ($available) {
            Write-Host "  ? $($region.DisplayName.PadRight(40)) ? Use: " -NoNewline -ForegroundColor Green
            Write-Host "$($region.Region)" -ForegroundColor White
        }
    }

    Write-Host ""
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host "RECOMMENDATIONS" -ForegroundColor Yellow
    Write-Host "=====================================================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "For best performance, choose a region that is:" -ForegroundColor White
    Write-Host "  1. Geographically close to your users" -ForegroundColor White
    Write-Host "  2. In the same region as your other Azure resources" -ForegroundColor White
    Write-Host "  3. Available (marked with ? above)" -ForegroundColor White
    Write-Host ""
    Write-Host "Top recommendations for US-based applications:" -ForegroundColor Yellow
    Write-Host "  • eastus2       - East US 2 (Virginia) - Highly available" -ForegroundColor Green
    Write-Host "  • centralus     - Central US (Iowa) - Good availability" -ForegroundColor Green
    Write-Host "  • westus2       - West US 2 (Washington) - West coast option" -ForegroundColor Green
    Write-Host ""
    Write-Host "To use a region, update your script:" -ForegroundColor Yellow
    Write-Host "  1. Open: .azure\create-sql-database.ps1" -ForegroundColor White
    Write-Host "  2. Change: " -NoNewline -ForegroundColor White
    Write-Host '$location = "eastus"' -ForegroundColor Cyan
    Write-Host "  3. To:     " -NoNewline -ForegroundColor White
    Write-Host '$location = "eastus2"' -ForegroundColor Green
    Write-Host "     (or any region marked with ? above)" -ForegroundColor White
    Write-Host ""

} catch {
    Write-Host "? Error retrieving regions: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Showing common available regions as fallback:" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "US Regions:" -ForegroundColor Cyan
    Write-Host "  • eastus2       - East US 2" -ForegroundColor White
    Write-Host "  • centralus     - Central US" -ForegroundColor White
    Write-Host "  • westus2       - West US 2" -ForegroundColor White
    Write-Host "  • westus3       - West US 3" -ForegroundColor White
    Write-Host ""
    Write-Host "European Regions:" -ForegroundColor Cyan
    Write-Host "  • westeurope    - West Europe" -ForegroundColor White
    Write-Host "  • northeurope   - North Europe" -ForegroundColor White
    Write-Host "  • uksouth       - UK South" -ForegroundColor White
    Write-Host ""
}

# Show all available SQL locations in a simple list
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "COMPLETE LIST OF ALL AVAILABLE REGIONS" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

# Convert display names to lowercase region codes for reference
$regionMapping = @{
    "East US" = "eastus"
    "East US 2" = "eastus2"
    "Central US" = "centralus"
    "North Central US" = "northcentralus"
    "South Central US" = "southcentralus"
    "West Central US" = "westcentralus"
    "West US" = "westus"
    "West US 2" = "westus2"
    "West US 3" = "westus3"
    "Canada Central" = "canadacentral"
    "Canada East" = "canadaeast"
    "Brazil South" = "brazilsouth"
    "North Europe" = "northeurope"
    "West Europe" = "westeurope"
    "UK South" = "uksouth"
    "UK West" = "ukwest"
    "France Central" = "francecentral"
    "France South" = "francesouth"
    "Switzerland North" = "switzerlandnorth"
    "Switzerland West" = "switzerlandwest"
    "Germany West Central" = "germanywestcentral"
    "Norway East" = "norwayeast"
    "Norway West" = "norwaywest"
    "Sweden Central" = "swedencentral"
    "Southeast Asia" = "southeastasia"
    "East Asia" = "eastasia"
    "Australia East" = "australiaeast"
    "Australia Southeast" = "australiasoutheast"
    "Australia Central" = "australiacentral"
    "Japan East" = "japaneast"
    "Japan West" = "japanwest"
    "Korea Central" = "koreacentral"
    "Korea South" = "koreasouth"
    "Central India" = "centralindia"
    "South India" = "southindia"
    "West India" = "westindia"
    "UAE North" = "uaenorth"
    "South Africa North" = "southafricanorth"
}

# Sort and display all SQL locations
$sortedLocations = $sqlLocations | Sort-Object
$count = 0
foreach ($location in $sortedLocations) {
    $regionCode = $regionMapping[$location]
    if ($regionCode) {
        Write-Host "  $($location.PadRight(30)) ? $regionCode" -ForegroundColor White
        $count++
    } else {
        Write-Host "  $location" -ForegroundColor Gray
        $count++
    }

    # Add blank line every 10 regions for readability
    if ($count % 10 -eq 0) {
        Write-Host ""
    }
}

Write-Host ""
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "Total available regions: $($sqlLocations.Count)" -ForegroundColor Green
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next step: Update the region in .azure\create-sql-database.ps1" -ForegroundColor Yellow
Write-Host ""
