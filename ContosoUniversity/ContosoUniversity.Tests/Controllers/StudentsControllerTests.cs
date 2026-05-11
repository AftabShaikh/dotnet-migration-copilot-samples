using System;
using System.Collections.Generic;
using System.Linq;
using ContosoUniversity.Controllers;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Controllers
{
    public class StudentsControllerTests : IDisposable
    {
        private readonly SchoolContext _context;
        private readonly NotificationService _notificationService;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);

            // Setup configuration for NotificationService
            var inMemorySettings = new Dictionary<string, string> {
                {"NotificationQueuePath", @".\Private$\TestQueue"}
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _notificationService = new NotificationService(configuration);
            _controller = new StudentsController(_notificationService);

            // Use reflection to set the protected db field
            var dbField = typeof(BaseController).GetField("db", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            dbField?.SetValue(_controller, _context);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var students = new List<Student>
            {
                new Student { ID = 1, FirstMidName = "Carson", LastName = "Alexander", EnrollmentDate = DateTime.Parse("2019-09-01") },
                new Student { ID = 2, FirstMidName = "Meredith", LastName = "Alonso", EnrollmentDate = DateTime.Parse("2017-09-01") },
                new Student { ID = 3, FirstMidName = "Arturo", LastName = "Anand", EnrollmentDate = DateTime.Parse("2018-09-01") }
            };

            _context.Students.AddRange(students);
            _context.SaveChanges();
        }

        [Fact]
        public void Index_ReturnsViewResult_WithListOfStudents()
        {
            // Act
            var result = _controller.Index(null, null, null, null);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<PaginatedList<Student>>().Subject;
            model.Should().HaveCount(3);
        }

        [Fact]
        public void Index_WithSearchString_ReturnsFilteredStudents()
        {
            // Act
            var result = _controller.Index(null, null, "Alexander", 1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<PaginatedList<Student>>().Subject;
            model.Should().HaveCount(1);
            model.First().LastName.Should().Be("Alexander");
        }

        [Fact]
        public void Index_WithSortOrder_ReturnsSortedStudents()
        {
            // Act
            var result = _controller.Index("name_desc", null, null, null);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<PaginatedList<Student>>().Subject;
            model.First().LastName.Should().Be("Anand");
        }

        [Fact]
        public void Details_WithValidId_ReturnsViewResult()
        {
            // Act
            var result = _controller.Details(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Student>().Subject;
            model.LastName.Should().Be("Alexander");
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
        public void Details_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = _controller.Details(999);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public void Create_Get_ReturnsViewWithNewStudent()
        {
            // Act
            var result = _controller.Create();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Student>().Subject;
            model.EnrollmentDate.Date.Should().Be(DateTime.Today);
        }

        [Fact]
        public void Create_Post_WithValidModel_AddsStudentAndRedirects()
        {
            // Arrange
            var student = new Student
            {
                FirstMidName = "Test",
                LastName = "Student",
                EnrollmentDate = DateTime.Parse("2020-09-01")
            };

            // Act
            var result = _controller.Create(student);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Students.Should().HaveCount(4);
            _context.Students.Any(s => s.LastName == "Student").Should().BeTrue();
        }

        [Fact]
        public void Create_Post_WithInvalidDate_ReturnsViewWithError()
        {
            // Arrange
            var student = new Student
            {
                FirstMidName = "Test",
                LastName = "Student",
                EnrollmentDate = DateTime.MinValue
            };

            // Act
            var result = _controller.Create(student);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            _controller.ModelState.IsValid.Should().BeFalse();
            _controller.ModelState["EnrollmentDate"].Errors.Should().NotBeEmpty();
        }

        [Fact]
        public void Edit_Get_WithValidId_ReturnsViewWithStudent()
        {
            // Act
            var result = _controller.Edit(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Student>().Subject;
            model.ID.Should().Be(1);
        }

        [Fact]
        public void Edit_Post_WithValidModel_UpdatesStudentAndRedirects()
        {
            // Arrange
            var student = _context.Students.Find(1);
            student.LastName = "Updated";

            // Act
            var result = _controller.Edit(student);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            var updatedStudent = _context.Students.Find(1);
            updatedStudent.LastName.Should().Be("Updated");
        }

        [Fact]
        public void Delete_Get_WithValidId_ReturnsViewWithStudent()
        {
            // Act
            var result = _controller.Delete(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Student>().Subject;
            model.ID.Should().Be(1);
        }

        [Fact]
        public void DeleteConfirmed_WithValidId_DeletesStudentAndRedirects()
        {
            // Act
            var result = _controller.DeleteConfirmed(1);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Students.Should().HaveCount(2);
            _context.Students.Find(1).Should().BeNull();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
