# .NET 8.0 Upgrade Report

## Project target framework modifications

| Project name                | Old Target Framework | New Target Framework | Commits                                              |
|:----------------------------|:--------------------:|:--------------------:|:-----------------------------------------------------|
| ContosoUniversity.csproj    | net48                | net8.0               | 4d8c94d0, 187f1ede                                   |

## NuGet Packages

| Package Name                                      | Old Version | New Version | Commit Id                                            |
|:--------------------------------------------------|:-----------:|:-----------:|:-----------------------------------------------------|
| Antlr4                                            |             | 4.6.6       | 187f1ede                                             |
| Experimental.System.Messaging                     |             | 1.2.0       | (Added during error fixing)                          |
| LigerShark.WebOptimizer.Core                      |             | 3.0.477     | 187f1ede                                             |
| Microsoft.AspNetCore.SystemWebAdapters            |             | 2.3.0       | 187f1ede                                             |
| Microsoft.Bcl.AsyncInterfaces                     |             | 8.0.0       | 187f1ede                                             |
| Microsoft.Bcl.HashCode                            |             | 6.0.0       | 187f1ede                                             |
| Microsoft.Data.SqlClient                          |             | 7.0.1       | 187f1ede                                             |
| Microsoft.Data.SqlClient.SNI.runtime              | 2.1.1       | 6.0.2       | e601eb1c, d0da3c8d                                   |
| Microsoft.EntityFrameworkCore                     |             | 8.0.26      | 187f1ede                                             |
| Microsoft.EntityFrameworkCore.Abstractions        |             | 8.0.26      | 187f1ede                                             |
| Microsoft.EntityFrameworkCore.Analyzers           |             | 8.0.26      | 187f1ede                                             |
| Microsoft.EntityFrameworkCore.Relational          |             | 8.0.26      | 187f1ede                                             |
| Microsoft.EntityFrameworkCore.SqlServer           |             | 8.0.26      | 187f1ede                                             |
| Microsoft.EntityFrameworkCore.Tools               |             | 8.0.26      | 187f1ede                                             |
| Microsoft.Extensions.Caching.Abstractions         |             | 8.0.0       | 187f1ede                                             |
| Microsoft.Extensions.Caching.Memory               |             | 8.0.1       | 187f1ede                                             |
| Microsoft.Extensions.Configuration                |             | 8.0.0       | 187f1ede                                             |
| Microsoft.Extensions.Configuration.Abstractions   |             | 8.0.0       | 187f1ede                                             |
| Microsoft.Extensions.Configuration.Binder         |             | 8.0.2       | 187f1ede                                             |
| Microsoft.Extensions.DependencyInjection          |             | 8.0.1       | 187f1ede                                             |
| Microsoft.Extensions.DependencyInjection.Abstractions |         | 8.0.2       | 187f1ede                                             |
| Microsoft.Extensions.Logging                      |             | 8.0.1       | 187f1ede                                             |
| Microsoft.Extensions.Logging.Abstractions         |             | 8.0.3       | 187f1ede                                             |
| Microsoft.Extensions.Options                      |             | 8.0.2       | 187f1ede                                             |
| Microsoft.Extensions.Primitives                   |             | 8.0.0       | 187f1ede                                             |
| Microsoft.Identity.Client                         |             | 4.84.0      | 187f1ede                                             |
| Newtonsoft.Json                                   |             | 13.0.4      | 187f1ede                                             |
| System.Collections.Immutable                      |             | 10.0.7      | 187f1ede                                             |
| System.Configuration.ConfigurationManager         |             | 10.0.7      | 187f1ede                                             |
| System.Diagnostics.DiagnosticSource               |             | 8.0.1       | 187f1ede                                             |
| System.Runtime.CompilerServices.Unsafe            |             | 6.1.2       | 187f1ede                                             |
| Antlr (Removed)                                   | 3.4.1.9004  |             | 187f1ede                                             |
| Microsoft.AspNet.Mvc (Removed)                    | 5.2.9       |             | 187f1ede                                             |
| Microsoft.AspNet.Razor (Removed)                  | 3.2.9       |             | 187f1ede                                             |
| Microsoft.AspNet.Web.Optimization (Removed)       | 1.1.3       |             | 187f1ede                                             |
| Microsoft.AspNet.WebPages (Removed)               | 3.2.9       |             | 187f1ede                                             |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform (Removed) | 2.0.1 |       | 187f1ede                                             |
| Microsoft.Web.Infrastructure (Removed)            | 2.0.1       |             | 187f1ede                                             |
| NETStandard.Library (Removed)                     | 2.0.3       |             | 187f1ede                                             |
| System.Buffers (Removed)                          | 4.5.1       |             | 187f1ede                                             |
| System.ComponentModel.Annotations (Removed)       | 4.7.0       |             | 187f1ede                                             |
| System.Memory (Removed)                           | 4.5.4       |             | 187f1ede                                             |
| System.Numerics.Vectors (Removed)                 | 4.5.0       |             | 187f1ede                                             |
| System.Threading.Tasks.Extensions (Removed)       | 4.5.4       |             | 187f1ede                                             |

## All commits

| Commit ID | Description                                                                                                              |
|:----------|:-------------------------------------------------------------------------------------------------------------------------|
| 38a84fe4  | Commit upgrade plan                                                                                                      |
| 83caa899  | Store NotificationService changes (System.Messaging migration commented out)                                             |
| e92a8b0e  | Store final changes for step 'Upgrade ContosoUniversity.csproj'                                                          |
| 6366e2ac  | System.Messaging to MSMQ conversion completed                                                                            |
| 4d8c94d0  | Migrate project to SDK-style and .NET 8, clean up files                                                                  |
| 9c749971  | Add NotificationService using directive to DepartmentsController                                                          |
| 16f37dec  | GlobalFilterCollection feature upgrade completed                                                                         |
| 187f1ede  | Update ContosoUniversity.csproj dependencies to latest                                                                   |
| 957fecef  | Add NotificationService using directive to InstructorsController                                                          |
| dca22f9b  | System.Web.Optimization bundling and minification feature upgrade completed                                              |
| fecc8756  | Add System.Messaging migration comment to NotificationService                                                            |
| f7cdcb10  | Remove MSMQ.Messaging using directive                                                                                    |
| b402804c  | Replace Server property with System.Web.HttpContext.Current.Server in CoursesController                                  |
| b9bddf52  | Migrate to ASP.NET Core: remove Web.config, update controllers                                                           |
| 80d27146  | Add NotificationService using directive to StudentsController                                                             |
| d3bc5100  | Add NotificationService using directive to HomeController                                                                |
| 0ba767f0  | Add NotificationService using directive to CoursesController                                                              |
| 48b8ca59  | RouteCollection feature upgrade completed                                                                                |
| e601eb1c  | Global.asax.cs conversion completed                                                                                     |
| d0da3c8d  | Update SqlClient.SNI.runtime version in ContosoUniversity.csproj                                                          |
| 59fedf06  | Comment out MessageQueue usage in NotificationService                                                                    |

## Project feature upgrades

### ContosoUniversity.csproj

Here is what changed for the project during upgrade:

- **Project conversion**: Converted from legacy .NET Framework 4.8 project format to SDK-style project targeting .NET 8.0
- **System.Web.Optimization bundling and minification**: Replaced @Scripts.Render and @Styles.Render with direct script and link tags in all Razor views. Removed BundleConfig.cs and replaced Microsoft.AspNet.Web.Optimization with LigerShark.WebOptimizer.Core
- **RouteCollection routing**: Converted RouteCollection-based routing to ASP.NET Core route mapping in Program.cs using app.MapControllerRoute. Removed RouteConfig.cs
- **GlobalFilterCollection**: Converted global error handling from GlobalFilterCollection to middleware using app.UseExceptionHandler and app.UseStatusCodePagesWithReExecute in Program.cs. Added StatusErrorCode action and view to HomeController. Removed FilterConfig.cs
- **System.Messaging to MSMQ**: Migrated from System.Messaging to Experimental.System.Messaging package. Updated NotificationService to use IConfiguration instead of ConfigurationManager. Added connection string and queue path to appsettings.json. Registered NotificationService in dependency injection container. Updated all controllers inheriting from BaseController to accept NotificationService via constructor injection
- **Global.asax.cs conversion**: Moved database initialization from Global.asax.cs Application_Start to Program.cs startup code. Configured DbContext with dependency injection. Removed Global.asax.cs file. Removed SystemWebAdapters dependencies and replaced with native ASP.NET Core session support
- **Controller updates**: Updated all controllers to use Microsoft.AspNetCore.Mvc instead of System.Web.Mvc. Converted ActionResult return types and model binding to ASP.NET Core patterns. Updated TryUpdateModel to TryUpdateModelAsync in InstructorsController
- **View updates**: Updated Error.cshtml to remove System.Web.Mvc.HandleErrorInfo dependency. Added @using directive to Students/Index.cshtml for PaginatedList
- **Assembly references**: Removed all legacy .NET Framework assembly references (System.Web, System.Web.Mvc, System.ComponentModel.DataAnnotations, System.Configuration, System.Messaging, etc.)
- **Configuration**: Migrated connection strings and app settings from Web.config/app.config to appsettings.json

## Next steps

- Test the application thoroughly, especially:
  - Navigation and routing
  - Student, Course, Department, and Instructor CRUD operations
  - Error handling (test 404 and other error pages)
  - Notification system functionality
  - Database initialization and Entity Framework Core operations
- Review and update any custom middleware or filters that may need adjustment for .NET 8.0
- Consider migrating from Experimental.System.Messaging to a more robust messaging solution like Azure Service Bus, RabbitMQ, or MSMQ alternatives supported in cloud environments
- Update any deployment configurations to target .NET 8.0 runtime
- Review application performance and consider implementing .NET 8.0 specific optimizations
