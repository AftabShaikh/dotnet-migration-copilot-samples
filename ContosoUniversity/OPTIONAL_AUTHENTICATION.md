# Optional Microsoft Entra ID Authentication

This application supports **optional** Microsoft Entra ID (Azure Active Directory) authentication. The application will work perfectly fine with or without Azure AD configuration.

## How It Works

### Without Azure AD Configuration (Default)
- Application runs normally without requiring any Azure AD setup
- No sign-in/sign-out UI appears in the navigation bar
- All operations are attributed to "System" user
- No authentication barriers - immediate access to all features
- Perfect for development, testing, or environments without Azure AD

### With Azure AD Configuration
- Sign-in/sign-out links appear in the navigation bar
- Users must authenticate with their Microsoft Entra ID credentials
- Operations are tracked with the authenticated user's identity
- Provides enterprise-grade security and audit trails
- Suitable for production environments with user tracking requirements

## Configuration

The application automatically detects whether Azure AD is configured by checking the `appsettings.json` file:

```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "Enter the tenant ID obtained from the Microsoft Entra admin center",
    "ClientId": "Enter the client ID obtained from the Microsoft Entra admin center",
    "ClientSecret": "Enter the client Secret obtained from the Microsoft Entra admin center",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

### Detection Logic

The application considers Azure AD **configured** when:
- `TenantId` is present and not starting with "Enter"
- `ClientId` is present and not starting with "Enter"

If either value is missing or contains the placeholder text "Enter the...", authentication is **disabled**.

## Enabling Azure AD Authentication

1. **Create App Registration** in Microsoft Entra admin center:
   - Go to https://entra.microsoft.com
   - Navigate to "App registrations" ? "New registration"
   - Name: "ContosoUniversity" (or your choice)
   - Supported account types: Choose based on your needs
   - Redirect URI: `https://localhost:<your-port>/signin-oidc`

2. **Get Configuration Values**:
   - Copy **Application (client) ID**
   - Copy **Directory (tenant) ID**
   - Go to "Certificates & secrets" ? "New client secret"
   - Copy the secret **value** (not the ID)

3. **Update appsettings.json**:
   Replace the placeholder values with your actual values:
   ```json
   {
     "AzureAd": {
       "Instance": "https://login.microsoftonline.com/",
       "TenantId": "YOUR_ACTUAL_TENANT_ID",
       "ClientId": "YOUR_ACTUAL_CLIENT_ID",
       "ClientSecret": "YOUR_ACTUAL_CLIENT_SECRET",
       "CallbackPath": "/signin-oidc",
       "SignedOutCallbackPath": "/signout-callback-oidc"
     }
   }
   ```

4. **Restart the application** - Authentication is now enabled!

## Disabling Azure AD Authentication

Simply revert the values in `appsettings.json` to the placeholder values:

```json
{
  "AzureAd": {
    "TenantId": "Enter the tenant ID obtained from the Microsoft Entra admin center",
    "ClientId": "Enter the client ID obtained from the Microsoft Entra admin center",
    "ClientSecret": "Enter the client Secret obtained from the Microsoft Entra admin center"
  }
}
```

Or delete the `AzureAd` section entirely from `appsettings.json`.

## Implementation Details

### Code Components

1. **AzureAdHelper** (`Helpers/AzureAdHelper.cs`):
   - Centralized logic to check if Azure AD is configured
   - Used throughout the application to conditionally enable auth features

2. **Program.cs**:
   - Conditionally registers authentication services only if Azure AD is configured
   - Applies `[Authorize]` filter globally only when authentication is enabled
   - Conditionally adds authentication middleware

3. **BaseController**:
   - No `[Authorize]` attribute (applied conditionally via global filter)
   - Uses authenticated user identity when available
   - Falls back to "System" when no authentication

4. **Views**:
   - Sign-in/sign-out UI only displayed when Azure AD is configured
   - User information displayed conditionally
   - Notification messages adapt based on authentication state

## Benefits

### For Development
- **Quick Start**: No Azure AD setup required to run the application
- **Simplified Testing**: Test features without authentication overhead
- **Faster Iteration**: No login screens to navigate during development

### For Production
- **Flexible Deployment**: Same codebase works in multiple environments
- **Easy Migration**: Start without auth, enable it later when needed
- **Security Options**: Enable authentication only in environments that require it

## User Experience

### Without Authentication
- Direct access to all features upon loading the application
- Clean navigation bar without auth-related clutter
- Operations tracked as "System"

### With Authentication
- Professional sign-in experience with Microsoft branding
- User identity displayed in navigation bar
- Full audit trail with user attribution
- Secure session management

## Security Considerations

When authentication is **disabled**:
- Anyone with access to the application URL can use it
- No user tracking or accountability
- Suitable for development, internal tools, or trusted environments

When authentication is **enabled**:
- Only users with valid Microsoft Entra ID credentials can access
- Full audit trail of who performed which operations
- Suitable for production, multi-user, or regulated environments

## Troubleshooting

### Authentication Not Appearing
- Check that TenantId and ClientId in `appsettings.json` don't start with "Enter"
- Verify the values are actual GUIDs, not placeholder text
- Restart the application after changing configuration

### Application Crashes on Startup
- This should not happen with the optional authentication implementation
- If it does, check that the `AzureAd` section in `appsettings.json` is properly formatted
- Ensure there are no syntax errors in the JSON file

### Authentication Works But Can't Sign In
- Verify the Redirect URIs in Azure App Registration match your application URLs
- Check that the Client Secret hasn't expired in Azure
- Ensure your user account has access to the Azure AD tenant

## Summary

The optional authentication feature provides the best of both worlds:
- **Simplicity** when you don't need authentication
- **Security** when you do need authentication
- **Flexibility** to switch between modes without code changes
- **Single codebase** that adapts to your deployment environment
