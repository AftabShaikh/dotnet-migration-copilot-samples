# Real-Time Admin Notification System

This project now includes a real-time notification system that alerts administrators whenever entity operations (create, update, delete) are performed in the system.

## Overview

The notification system uses **Microsoft Message Queuing (MSMQ)** as the underlying technology to provide reliable, real-time notifications to administrators. The system is integrated with **Microsoft Entra ID** for authentication and user tracking.

## Features

- **Real-time notifications**: Admins receive immediate notifications when entities are modified
- **Entity coverage**: Monitors Students, Courses, Instructors, and Departments
- **Operation tracking**: Tracks CREATE, UPDATE, and DELETE operations
- **User attribution**: Each operation is tracked with the authenticated user's Microsoft Entra ID identity
- **Authenticated access**: Only authenticated users can access the application and perform operations
- **Non-intrusive UI**: Notifications appear in the top-right corner with auto-dismiss
- **Reliable delivery**: Uses MSMQ for guaranteed message delivery

## How It Works

### Backend Components

1. **NotificationService**: Handles MSMQ operations for sending/receiving messages
2. **BaseController**: Base class that all controllers inherit from to send notifications with user identity
3. **Notification Model**: Entity to represent notification data
4. **NotificationsController**: API endpoints for retrieving notifications
5. **Microsoft Entra ID Integration**: Authenticates users and provides identity for operation tracking

### Frontend Components

1. **notifications.css**: Styling for notification UI elements
2. **notifications.js**: JavaScript polling system that checks for new notifications
3. **Layout integration**: Authentication UI and notification assets
4. **Sign-in/Sign-out**: Microsoft Entra ID authentication flow

### Technology Stack

- **Microsoft Entra ID (Azure Active Directory)**: User authentication and identity management
- **Microsoft Message Queuing (MSMQ)**: Message queue technology
- **Entity Framework**: Data access for notification persistence
- **ASP.NET Core MVC**: Web framework
- **JavaScript/jQuery**: Frontend polling and UI updates
- **Bootstrap**: UI styling
- **Microsoft.Identity.Web**: Authentication library

## Configuration

### Authentication Configuration (appsettings.json)

```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "YOUR_TENANT_ID",
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

### Notification Queue Configuration (appsettings.json)

```json
{
  "NotificationQueuePath": ".\\Private$\\ContosoUniversityNotifications"
}
```

## Queue Details

- **Queue Path**: `.\Private$\ContosoUniversityNotifications`
- **Queue Type**: Private queue, auto-created if not exists
- **Permissions**: Full control for "Everyone" (suitable for development)
- **Message Format**: JSON serialized notification objects with user identity

## Usage

### For Users

1. Navigate to the application URL
2. Click "Sign In" and authenticate with your Microsoft Entra ID account
3. Your username will appear in the navigation bar
4. Navigate to **Notifications** in the main menu to view the dashboard
5. Perform any CRUD operation on entities (Students, Courses, Instructors, Departments)
6. Watch for notifications appearing in the top-right corner attributed to your username
7. Notifications auto-dismiss after 1 minute or can be manually closed
8. Click "Sign Out" when finished

### For Developers

To add notification support to a new controller:

1. Inherit from `BaseController` instead of `Controller`
2. Remove the private `SchoolContext db` declaration (handled by base class)
3. Call `SendEntityNotification()` after successful save operations:

```csharp
// Example: After creating a student
db.Students.Add(student);
db.SaveChanges();
// User identity is automatically captured from Microsoft Entra ID
SendEntityNotification("Student", student.ID.ToString(), EntityOperation.CREATE);
```

The BaseController automatically uses `User.Identity?.Name` from the authenticated Microsoft Entra ID session.

## Authentication Flow

1. **Unauthenticated User**: Redirected to Microsoft Entra ID sign-in page
2. **Sign-In**: User authenticates with Microsoft credentials
3. **Consent**: User grants permissions (first time only)
4. **Token Acquisition**: Application receives identity tokens
5. **Authenticated Session**: User can access protected resources
6. **Operation Tracking**: All CRUD operations are attributed to the authenticated user
7. **Sign-Out**: User can sign out, ending the session

## Notification Types

- **CREATE**: Green notification for entity creation
- **UPDATE**: Blue notification for entity updates  
- **DELETE**: Orange notification for entity deletion

Each notification includes the username of the person who performed the operation.

## System Requirements

- Windows operating system (for MSMQ)
- MSMQ feature enabled (Windows Features → Message Queuing)
- .NET 8.0
- SQL Server (for Entity Framework)
- Microsoft Entra ID tenant and app registration
- Valid Microsoft Entra ID user accounts

## Testing the System

1. Sign in with your Microsoft Entra ID account
2. Access the **Notifications** dashboard from the menu
3. Click on any of the "Create new..." buttons provided
4. Complete a create/edit/delete operation
5. Observe the notification appearing in the top-right corner with your username

## Troubleshooting

### Common Issues

1. **Authentication Errors**: Check Azure App Registration settings and configuration values
2. **MSMQ not installed**: Enable "Message Queuing" in Windows Features
3. **Queue permissions**: Ensure the application identity has access to create private queues
4. **No notifications appearing**: Check browser console for JavaScript errors and verify authentication
5. **Queue not created**: Verify the application has permissions to create private queues

### Development Notes

- Notifications are sent asynchronously and won't block main operations if MSMQ fails
- Failed notification sends are logged to debug output but don't affect user operations
- JavaScript polling occurs every 5 seconds
- Maximum of 5 notifications are displayed simultaneously
- User identity from Microsoft Entra ID is automatically captured for all operations

## Architecture Benefits

- **Secure**: Microsoft Entra ID provides enterprise-grade authentication
- **Decoupled**: MSMQ ensures notifications don't affect main application performance
- **Reliable**: Messages persist even if the web application restarts
- **Auditable**: All operations are tracked with authenticated user identities
- **Scalable**: Can easily extend to support multiple users and administrators
- **Maintainable**: Clear separation between notification logic and business logic

## Future Enhancements

Potential improvements for production use:

1. **Azure Service Bus**: Replace MSMQ with Azure Service Bus for cloud-native messaging
2. **SignalR integration**: Real-time push notifications instead of polling
3. **Email notifications**: Send email alerts for critical operations
4. **Notification persistence**: Store notifications in database for audit trail
5. **User preferences**: Allow users to configure notification types
6. **Batch operations**: Group related notifications to reduce noise
7. **Advanced filtering**: Filter notifications by entity type or operation
8. **Role-based access**: Differentiate between admin and regular user notifications
9. **Microsoft Graph API**: Query user profiles and group memberships for advanced authorization
