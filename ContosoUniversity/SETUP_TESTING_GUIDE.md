# Setup and Testing Guide for Notification System

## Prerequisites

1. **Microsoft Entra ID Configuration (Optional)**:
   - **Note**: Authentication is optional. The application will work without Azure AD configuration.
   - If you want to enable Microsoft Entra ID authentication:
     - Create an App Registration in Microsoft Entra admin center (https://entra.microsoft.com)
     - Note down the Tenant ID and Client ID
     - Create a Client Secret and note it down
     - Configure Redirect URIs:
       - Add `https://localhost:<your-port>/signin-oidc` (replace with your development port)
       - Add `https://localhost:<your-port>/signout-callback-oidc`
     - Update `appsettings.json` with your Tenant ID, Client ID, and Client Secret
   - If you skip this step, the application will run without authentication and use "System" as the user for all operations.

2. **Enable MSMQ on Windows**:
   - Open "Turn Windows features on or off" (search for "Windows Features")
   - Navigate to "Microsoft Message Queue (MSMQ) Server"
   - Expand "Microsoft Message Queue (MSMQ) Server"
   - Check the following components:
     - ✅ **Microsoft Message Queue (MSMQ) Server Core** (required)
     - ❌ **MSMQ Active Directory Domain Services Integration** (not needed for private queues)
     - ❌ **MSMQ HTTP Support** (not needed for local queues)
   - Click OK and restart if prompted

3. **Verify MSMQ Installation**:
   - Open Computer Management (compmgmt.msc)
   - Navigate to "Services and Applications" → "Message Queuing"
   - You should see "Private Queues" folder

## Building the Project

1. Open the solution in Visual Studio
2. Restore NuGet packages if prompted
3. Build the solution (Ctrl+Shift+B)

## Testing the Notification System

### Step 1: Run the Application
1. Press F5 to start debugging
2. The application will launch in your default browser

### Step 2: Sign In with Microsoft Entra ID (Optional)
**Note**: This step is only available if you have configured Azure AD in `appsettings.json`. If not configured, skip to Step 3.

1. If Azure AD is configured, you'll see a "Sign In" link in the navigation bar
2. Click "Sign In" and you will be redirected to Microsoft's login page
3. Sign in with your Microsoft Entra ID account
4. Grant consent to the application if prompted
5. You should be redirected back to the application
6. Your username should appear in the navigation bar with "Welcome, [Your Name]"

**Without Azure AD**: The application will work normally without signing in, using "System" as the user for all operations.


### Step 3: Access Notification Dashboard
1. Click "Notifications" in the main navigation menu
2. This page explains the notification system and provides test links

### Step 4: Test Notifications
1. **Create a Student**:
   - Click "Students" → "Create New"
   - Fill in the form and submit
   - Watch for a green notification in the top-right corner
   - If authenticated with Azure AD, the notification will be attributed to your username
   - If not authenticated, it will show "System" as the user

2. **Edit a Student**:
   - Go to Students list, click "Edit" on any student
   - Make changes and save
   - Watch for a blue notification

3. **Delete a Student**:
   - Go to Students list, click "Delete" on any student
   - Confirm deletion
   - Watch for an orange notification

4. **Test Other Entities**:
   - Repeat the same process for Courses, Instructors, and Departments
   - Each operation should trigger appropriate notifications
   - Username displayed depends on whether you're signed in with Azure AD

### Step 5: Verify MSMQ Queue
1. Open Computer Management (compmgmt.msc)
2. Navigate to "Message Queuing" → "Private Queues"
3. You should see "contosouniversitynotifications" queue
4. Check queue properties to see message statistics

## Troubleshooting

### Authentication Issues
1. **Redirect URI Mismatch**: 
   - Ensure the redirect URIs in Azure match your local development URLs
   - Common ports: 5000, 5001, 7000, 7001 (check your launchSettings.json)

2. **Consent Required**:
   - Users may need to grant consent on first sign-in
   - Admin consent may be required for certain permissions

3. **Token Errors**:
   - Verify TenantId, ClientId, and ClientSecret are correct in appsettings.json
   - Ensure Client Secret hasn't expired in Azure

### No Notifications Appearing
1. **Check Browser Console**: Press F12 and look for JavaScript errors
2. **Check Network Tab**: Verify calls to `/Notifications/GetNotifications` are happening
3. **Check MSMQ**: Verify the queue exists and has messages

### MSMQ Errors
1. **Queue Access Denied**: 
   - Right-click the queue → Properties → Security
   - Add your user with Full Control permissions

2. **Queue Not Created**:
   - Ensure MSMQ is properly installed with the correct components
   - Check application pool identity has permissions
   - Verify only **MSMQ Server Core** is needed (not Active Directory or HTTP support)

3. **MSMQ Installation Issues**:
   - **Windows 10/11 Home**: MSMQ is not available on Home editions - upgrade to Pro/Enterprise
   - **Missing MSMQ Service**: After installation, verify "Message Queuing" service is running
   - **Permission Errors**: Run Visual Studio as Administrator during development
   - **Queue Path Issues**: The system uses private queues (.\Private$\) which don't require domain integration

### JavaScript Not Loading
1. **File Paths**: Verify `notifications.js` and `notifications.css` files exist
2. **Browser Cache**: Clear cache and refresh

## Configuration Notes

- **Authentication**: Microsoft Entra ID (Azure Active Directory) - **Optional**
  - If configured: Users can sign in and operations are tracked with their identity
  - If not configured: Application works without authentication, operations tracked as "System"
- **Queue Path**: Configured in appsettings.json as `.\Private$\ContosoUniversityNotifications`
- **Polling Interval**: JavaScript checks for new notifications every 5 seconds
- **Auto-dismiss**: Notifications automatically disappear after 1 minute (60 seconds)
- **Max Notifications**: Maximum of 5 notifications shown simultaneously

## Production Considerations

For production deployment:

1. **Azure App Registration**: Use a separate app registration for production
2. **Multi-tenant**: Consider multi-tenant configuration if needed
3. **MSMQ Setup**: Ensure MSMQ is installed on production servers (or migrate to Azure Service Bus)
4. **Permissions**: Configure appropriate queue permissions for the application identity
5. **Monitoring**: Monitor queue length and message processing
6. **Backup**: Consider MSMQ backup strategies for message persistence
7. **Load Balancing**: For multiple servers, consider centralized MSMQ server or Azure Service Bus

## Development Tips

- Notifications are designed to be non-blocking - MSMQ failures won't break main operations
- Debug output shows notification send/receive operations
- Use notification dashboard to understand system behavior
- **Authentication is optional**: The app works with or without Azure AD configuration
- If Azure AD is configured and users are signed in, operations are tracked with their identity
- If Azure AD is not configured, operations are tracked as "System"
- Test with multiple user accounts to verify proper user attribution when authentication is enabled
