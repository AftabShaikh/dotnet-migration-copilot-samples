using System;
using System.Collections.Generic;
using System.Linq;
using ContosoUniversity.Controllers;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Controllers
{
    public class CoursesControllerTests : IDisposable
    {
        private readonly SchoolContext _context;
        private readonly Mock<NotificationService> _mockNotificationService;
        private readonly CoursesController _controller;

        public CoursesControllerTests()
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);
            _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose, new object[] { null });
            _controller = new CoursesController(_mockNotificationService.Object);

            var dbField = typeof(BaseController).GetField("db",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            dbField?.SetValue(_controller, _context);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var department = new Department
            {
                DepartmentID = 1,
                Name = "Engineering",
                Budget = 350000,
                StartDate = DateTime.Parse("2007-09-01")
            };

            var courses = new List<Course>
            {
                new Course { CourseID = 1050, Title = "Chemistry", Credits = 3, DepartmentID = 1 },
                new Course { CourseID = 4022, Title = "Microeconomics", Credits = 3, DepartmentID = 1 },
                new Course { CourseID = 4041, Title = "Macroeconomics", Credits = 3, DepartmentID = 1 }
            };

            _context.Departments.Add(department);
            _context.Courses.AddRange(courses);
            _context.SaveChanges();
        }

        [Fact]
        public void Index_ReturnsViewResult_WithListOfCourses()
        {
            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<List<Course>>().Subject;
            model.Should().HaveCount(3);
        }

        [Fact]
        public void Details_WithValidId_ReturnsViewWithCourse()
        {
            // Act
            var result = _controller.Details(1050);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Course>().Subject;
            model.Title.Should().Be("Chemistry");
            model.Department.Should().NotBeNull();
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
        public void Create_Get_ReturnsViewWithDepartmentList()
        {
            // Act
            var result = _controller.Create();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            _controller.ViewBag.DepartmentID.Should().BeOfType<SelectList>();
        }

        [Fact]
        public void Create_Post_WithValidModel_AddsCoursesAndRedirects()
        {
            // Arrange
            var course = new Course
            {
                CourseID = 5000,
                Title = "Test Course",
                Credits = 4,
                DepartmentID = 1
            };

            // Act
            var result = _controller.Create(course, null);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Courses.Should().HaveCount(4);
            _context.Courses.Any(c => c.CourseID == 5000).Should().BeTrue();
        }

        [Fact]
        public void Edit_Get_WithValidId_ReturnsViewWithCourse()
        {
            // Act
            var result = _controller.Edit(1050);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Course>().Subject;
            model.CourseID.Should().Be(1050);
        }

        [Fact]
        public void Edit_Post_WithValidModel_UpdatesCourseAndRedirects()
        {
            // Arrange
            var course = _context.Courses.Find(1050);
            course.Title = "Updated Chemistry";

            // Act
            var result = _controller.Edit(course, null);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            var updatedCourse = _context.Courses.Find(1050);
            updatedCourse.Title.Should().Be("Updated Chemistry");
        }

        [Fact]
        public void Delete_Get_WithValidId_ReturnsViewWithCourse()
        {
            // Act
            var result = _controller.Delete(1050);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Course>().Subject;
            model.CourseID.Should().Be(1050);
        }

        [Fact]
        public void DeleteConfirmed_WithValidId_DeletesCourseAndRedirects()
        {
            // Act
            var result = _controller.DeleteConfirmed(1050);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Courses.Should().HaveCount(2);
            _context.Courses.Find(1050).Should().BeNull();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
