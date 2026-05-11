using System;
using System.Collections.Generic;
using System.Linq;
using ContosoUniversity.Controllers;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Controllers
{
    public class DepartmentsControllerTests : IDisposable
    {
        private readonly SchoolContext _context;
        private readonly Mock<NotificationService> _mockNotificationService;
        private readonly DepartmentsController _controller;

        public DepartmentsControllerTests()
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);
            _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose, new object[] { null });
            _controller = new DepartmentsController(_mockNotificationService.Object);

            var dbField = typeof(BaseController).GetField("db",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            dbField?.SetValue(_controller, _context);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var instructor = new Instructor
            {
                ID = 1,
                FirstMidName = "Kim",
                LastName = "Abercrombie",
                HireDate = DateTime.Parse("1995-03-11")
            };

            var departments = new List<Department>
            {
                new Department { DepartmentID = 1, Name = "English", Budget = 350000, StartDate = DateTime.Parse("2007-09-01"), InstructorID = 1 },
                new Department { DepartmentID = 2, Name = "Mathematics", Budget = 100000, StartDate = DateTime.Parse("2007-09-01"), InstructorID = 1 },
                new Department { DepartmentID = 3, Name = "Engineering", Budget = 350000, StartDate = DateTime.Parse("2007-09-01"), InstructorID = 1 }
            };

            _context.Instructors.Add(instructor);
            _context.Departments.AddRange(departments);
            _context.SaveChanges();
        }

        [Fact]
        public void Index_ReturnsViewResult_WithListOfDepartments()
        {
            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<List<Department>>().Subject;
            model.Should().HaveCount(3);
        }

        [Fact]
        public void Details_WithValidId_ReturnsViewWithDepartment()
        {
            // Act
            var result = _controller.Details(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Department>().Subject;
            model.Name.Should().Be("English");
        }

        [Fact]
        public void Details_WithNullId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.Details(null);

            // Assert
            result.Should().BeOfType<StatusCodeResult>()
                .Which.StatusCode.Should().Be(400);
        }

        [Fact]
        public void Create_Get_ReturnsView()
        {
            // Act
            var result = _controller.Create();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public void Create_Post_WithValidModel_AddsDepartmentAndRedirects()
        {
            // Arrange
            var department = new Department
            {
                Name = "Computer Science",
                Budget = 250000,
                StartDate = DateTime.Parse("2020-09-01"),
                InstructorID = 1
            };

            // Act
            var result = _controller.Create(department);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Departments.Should().HaveCount(4);
            _context.Departments.Any(d => d.Name == "Computer Science").Should().BeTrue();
        }

        [Fact]
        public void Edit_Get_WithValidId_ReturnsViewWithDepartment()
        {
            // Act
            var result = _controller.Edit(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Department>().Subject;
            model.DepartmentID.Should().Be(1);
        }

        [Fact]
        public void Edit_Post_WithValidModel_UpdatesDepartmentAndRedirects()
        {
            // Arrange
            var department = _context.Departments.Find(1);
            department.Name = "Updated English";
            department.RowVersion = _context.Entry(department).Property(d => d.RowVersion).OriginalValue;

            // Act
            var result = _controller.Edit(department);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            var updatedDepartment = _context.Departments.Find(1);
            updatedDepartment.Name.Should().Be("Updated English");
        }

        [Fact]
        public void Delete_Get_WithValidId_ReturnsViewWithDepartment()
        {
            // Act
            var result = _controller.Delete(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Department>().Subject;
            model.DepartmentID.Should().Be(1);
        }

        [Fact]
        public void DeleteConfirmed_WithValidId_DeletesDepartmentAndRedirects()
        {
            // Act
            var result = _controller.DeleteConfirmed(1);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Departments.Should().HaveCount(2);
            _context.Departments.Find(1).Should().BeNull();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
