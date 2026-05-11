# Azure Deployment Plan for ContosoUniversity Project

## **Goal**
Deploy the ContosoUniversity .NET 8 ASP.NET Core MVC application to Azure App Service in subscription `78f58395-41c4-4e44-b90e-428dedc494ce` using Azure CLI (azcli).

## **Project Information**

**ContosoUniversity**  
- **Stack**: ASP.NET Core 8.0 MVC  
- **Type**: University management web application with Entity Framework Core  
- **Authentication**: Microsoft Entra ID (Azure AD) integrated  
- **Dependencies**: Azure SQL Database (already migrated with Managed Identity)  
- **Database**: sql-contosouniversity-7036.database.windows.net  
- **Hosting**: Azure App Service (Linux)

## **Azure Resources Architecture**
> **Install the mermaid extension in IDE to view the architecture.**

```mermaid
graph TD
%% Services
svcazureappservice_contosouniversity["`Name: contosouniversity
Language: dotnet
Framework: ASP.NET Core 8.0`"]

subgraph "Compute Resources"
%% Resources
azureappservice_contosouniversity("`contosouniversity (Azure App Service)`")
end

subgraph "Dependency Resources"
%% Dependency Resources
azuresqldatabase_sqlcontosouniversity7036["`sql-contosouniversity-7036 (Azure SQL Database)`"]
end

%% Relationships
svcazureappservice_contosouniversity --> |"hosted on"| azureappservice_contosouniversity
azureappservice_contosouniversity -.-> |"system-identity authentication"| azuresqldatabase_sqlcontosouniversity7036
```

## **Existing Azure Resources**

**Database Resources (Already Provisioned)**
| Resource Type | Name | Purpose | 
|---------------|------|---------|
| Azure SQL Database | sql-contosouniversity-7036.database.windows.net | Application database with Managed Identity authentication |

**Missing Resources**
The following resources need to be created or verified:
1. **Azure App Service Plan** - Linux-based hosting plan for .NET 8
2. **Azure App Service (Web App)** - To host the ContosoUniversity application
3. **Application Insights** (Optional) - For monitoring and telemetry

## **Execution Steps**

> **Below are the steps for Copilot to follow; ask Copilot to update or execute this plan.**

### 1. Environment Setup for Azure CLI
   - [x] Install Azure CLI if not installed
   - [x] Verify default subscription is set
   - [x] Subscription ID: `78f58395-41c4-4e44-b90e-428dedc494ce`
   - [ ] Install Service Connector Azure CLI extension: `az extension add --name serviceconnector-passwordless --upgrade`

### 2. Check Azure Resources Existence
   - [ ] Verify Azure SQL Database exists:
     - Server: `sql-contosouniversity-7036.database.windows.net`
     - Database: ContosoUniversity
     - Check with: `az sql db show --server sql-contosouniversity-7036 --name ContosoUniversity --query "{name:name, status:status, resourceGroup:resourceGroup}" -o json`

   - [ ] Check if App Service exists (or create new):
     - Prompt user for:
       - Resource Group name (or create new)
       - App Service name (suggested: `app-contosouniversity`)
       - App Service Plan name and SKU (suggested: B1 or P1V2)
       - Region (must match SQL Database region)

### 3. Create Missing Resources
   - [ ] Create Resource Group (if needed):
     ```bash
     az group create --name <resource-group-name> --location <location>
     ```

   - [ ] Create App Service Plan:
     ```bash
     az appservice plan create --name <plan-name> --resource-group <resource-group> --sku B1 --is-linux
     ```

   - [ ] Create App Service (Web App):
     ```bash
     az webapp create --name <app-name> --resource-group <resource-group> --plan <plan-name> --runtime "DOTNETCORE:8.0"
     ```

   - [ ] Enable Managed Identity on Web App:
     ```bash
     az webapp identity assign --name <app-name> --resource-group <resource-group>
     ```

### 4. Configure Azure Resources
   - [ ] Set application settings (connection strings, Azure AD config):
     ```bash
     az webapp config appsettings set --name <app-name> --resource-group <resource-group> --settings \
       "ConnectionStrings__DefaultConnection=Server=sql-contosouniversity-7036.database.windows.net;Database=ContosoUniversity;Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;ConnectRetryCount=3;ConnectRetryInterval=10;" \
       "AzureAd__Instance=https://login.microsoftonline.com/" \
       "AzureAd__TenantId=<tenant-id>" \
       "AzureAd__ClientId=<client-id>" \
       "AzureAd__CallbackPath=/signin-oidc" \
       "AzureAd__SignedOutCallbackPath=/signout-callback-oidc"
     ```

   - [ ] Grant Web App Managed Identity access to SQL Database:
     - Get the Managed Identity principal ID
     - Run SQL commands to create database user and grant permissions

### 5. Deployment
   - [ ] Build and publish the application:
     ```bash
     dotnet publish ContosoUniversity.csproj -c Release -o ./publish
     ```

   - [ ] Create deployment package:
     ```bash
     cd publish
     zip -r ../deploy.zip .
     cd ..
     ```

   - [ ] Deploy to Azure App Service:
     ```bash
     az webapp deployment source config-zip --name <app-name> --resource-group <resource-group> --src deploy.zip
     ```

   - [ ] Restart the web app:
     ```bash
     az webapp restart --name <app-name> --resource-group <resource-group>
     ```

### 6. Deployment Validation
   - [ ] Check deployment status:
     ```bash
     az webapp show --name <app-name> --resource-group <resource-group> --query "{name:name, state:state, defaultHostName:defaultHostName}" -o json
     ```

   - [ ] Verify application is running by accessing the URL
   - [ ] Check application logs for any errors:
     ```bash
     az webapp log tail --name <app-name> --resource-group <resource-group>
     ```

### 7. Summarize Result
   - [ ] Use `appmod-summarize-result` tool to generate deployment summary
   - [ ] Generate file: `.azure/summary.copilot.md`

## **Progress Tracking**
- Copilot must create and update `.azure/progress.copilot.md` after each step.  
- Progress should include:  
  - ? Completed tasks  
  - ?? Pending tasks  
  - ? Failed tasks with error notes

If a script fails, log the error, regenerate/fix the script, and retry until the step completes.

**Example format:**
- [x] Environment setup complete
- [x] Azure subscription verified
- [ ] Resource verification in progress
  - Checking SQL Database existence...
- [ ] App Service creation pending
- [ ] Deployment not started

## **Tools Checklist**
- Copilot MUST call the following tools as specified in the Execution Steps. Mark tools complete when called.
- [ ] appmod-summarize-result
