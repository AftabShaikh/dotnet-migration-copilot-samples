# ContosoUniversity Test Suite

This test suite provides comprehensive testing for the ContosoUniversity application after its upgrade to .NET 8.0.

## Test Categories

### 1. Controller Tests

#### StudentsControllerTests
- **Index**: Tests listing, searching, sorting, and pagination of students
- **Details**: Tests viewing student details with valid/invalid IDs
- **Create**: Tests student creation with valid and invalid data
- **Edit**: Tests student updating
- **Delete**: Tests student deletion

#### CoursesControllerTests
- **Index**: Tests course listing with department relationships
- **Details**: Tests viewing course details
- **Create**: Tests course creation with file uploads
- **Edit**: Tests course updating
- **Delete**: Tests course deletion

#### DepartmentsControllerTests
- **Index**: Tests department listing with administrator relationships
- **Details**: Tests viewing department details
- **Create**: Tests department creation
- **Edit**: Tests department updating with concurrency handling
- **Delete**: Tests department deletion

#### InstructorsControllerTests
- **Index**: Tests instructor listing with courses and enrollments
- **Details**: Tests viewing instructor details
- **Create**: Tests instructor creation with course assignments
- **Edit**: Tests instructor updating with course assignments
- **Delete**: Tests instructor deletion and department cleanup

#### HomeControllerTests
- **Index**: Tests home page rendering
- **Contact**: Tests contact page
- **Error**: Tests error page rendering
- **StatusErrorCode**: Tests status code error pages (404, 500, etc.)

#### NotificationsControllerTests
- **GetNotifications**: Tests notification retrieval
- **MarkAsRead**: Tests marking notifications as read

### 2. Data Layer Tests

#### DbInitializerTests
- Tests database seeding with initial data
- Tests that existing data is not overwritten
- Tests relationship creation (enrollments, course assignments, office assignments)

#### SchoolContextTests
- Tests CRUD operations for all entities (Student, Course, Department, Instructor)
- Tests relationship creation (Enrollment, CourseAssignment)
- Tests Entity Framework Core features (RowVersion for concurrency)

### 3. Integration Tests

#### RoutingTests
- Tests all major routes in the application
- Tests default route behavior
- Tests invalid routes return 404
- Tests navigation to all CRUD pages

#### ErrorHandlingTests
- Tests 404 error handling for non-existent pages
- Tests 404 error handling for invalid entity IDs
- Tests error page rendering
- Tests status code error pages

## Running the Tests

### Run all tests:
```bash
dotnet test
```

### Run tests for a specific category:
```bash
dotnet test --filter "FullyQualifiedName~Controllers"
dotnet test --filter "FullyQualifiedName~Data"
dotnet test --filter "FullyQualifiedName~Integration"
```

### Run tests for a specific controller:
```bash
dotnet test --filter "FullyQualifiedName~StudentsControllerTests"
```

### Run with detailed output:
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run with code coverage:
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Test Infrastructure

### Technologies Used
- **xUnit**: Test framework
- **FluentAssertions**: Fluent assertion library for readable tests
- **Moq**: Mocking framework for dependencies
- **Microsoft.EntityFrameworkCore.InMemory**: In-memory database for testing
- **Microsoft.AspNetCore.Mvc.Testing**: Integration testing support

### Test Patterns
- **Arrange-Act-Assert**: Standard test structure
- **Test Fixtures**: Shared setup using `IClassFixture<>` and `IDisposable`
- **In-Memory Database**: Each test uses a unique in-memory database to ensure isolation
- **Mocking**: NotificationService is mocked to avoid dependencies on external systems

## Coverage Areas

? Navigation and routing  
? Student CRUD operations  
? Course CRUD operations  
? Department CRUD operations  
? Instructor CRUD operations  
? Error handling (404, 500, etc.)  
? Notification system functionality  
? Database initialization  
? Entity Framework Core operations  
? Relationship management  
? Concurrency handling (Department RowVersion)  

## Known Limitations

- **NotificationService**: Currently mocked because Experimental.System.Messaging may not work in test environments
- **File Upload Testing**: Course file upload tests use null files; actual file testing would require additional setup
- **Authentication**: Not tested as the application doesn't have authentication implemented
- **UI Testing**: These are backend/controller tests; UI testing would require Selenium or similar tools

## Future Enhancements

- Add performance tests
- Add load tests
- Add UI automation tests
- Add API endpoint tests if APIs are added
- Add more edge case scenarios
- Add tests for concurrent database operations
