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
    public class InstructorsControllerTests : IDisposable
    {
        private readonly SchoolContext _context;
        private readonly Mock<NotificationService> _mockNotificationService;
        private readonly InstructorsController _controller;

        public InstructorsControllerTests()
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);
            _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose, new object[] { null });
            _controller = new InstructorsController(_mockNotificationService.Object);

            var dbField = typeof(BaseController).GetField("db",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            dbField?.SetValue(_controller, _context);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var courses = new List<Course>
            {
                new Course { CourseID = 1050, Title = "Chemistry", Credits = 3 },
                new Course { CourseID = 4022, Title = "Microeconomics", Credits = 3 }
            };

            var instructors = new List<Instructor>
            {
                new Instructor
                {
                    ID = 1,
                    FirstMidName = "Kim",
                    LastName = "Abercrombie",
                    HireDate = DateTime.Parse("1995-03-11"),
                    OfficeAssignment = new OfficeAssignment { Location = "Smith 17" }
                },
                new Instructor
                {
                    ID = 2,
                    FirstMidName = "Fadi",
                    LastName = "Fakhouri",
                    HireDate = DateTime.Parse("2002-07-06"),
                    OfficeAssignment = new OfficeAssignment { Location = "Gowan 27" }
                }
            };

            _context.Courses.AddRange(courses);
            _context.Instructors.AddRange(instructors);
            _context.SaveChanges();

            // Add course assignments
            var courseAssignments = new List<CourseAssignment>
            {
                new CourseAssignment { CourseID = 1050, InstructorID = 1 },
                new CourseAssignment { CourseID = 4022, InstructorID = 2 }
            };

            _context.CourseAssignments.AddRange(courseAssignments);
            _context.SaveChanges();
        }

        [Fact]
        public void Index_ReturnsViewResult_WithInstructors()
        {
            // Act
            var result = _controller.Index(null, null);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<ContosoUniversity.Models.SchoolViewModels.InstructorIndexData>().Subject;
            model.Instructors.Should().HaveCount(2);
        }

        [Fact]
        public void Index_WithInstructorId_LoadsCourses()
        {
            // Act
            var result = _controller.Index(1, null);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<ContosoUniversity.Models.SchoolViewModels.InstructorIndexData>().Subject;
            model.Courses.Should().NotBeNull();
            model.Courses.Should().HaveCount(1);
        }

        [Fact]
        public void Details_WithValidId_ReturnsViewWithInstructor()
        {
            // Act
            var result = _controller.Details(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Instructor>().Subject;
            model.LastName.Should().Be("Abercrombie");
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
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Instructor>().Subject;
            model.CourseAssignments.Should().NotBeNull();
        }

        [Fact]
        public void Create_Post_WithValidModel_AddsInstructorAndRedirects()
        {
            // Arrange
            var instructor = new Instructor
            {
                FirstMidName = "Roger",
                LastName = "Harui",
                HireDate = DateTime.Parse("1998-07-01")
            };

            // Act
            var result = _controller.Create(instructor, null);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Instructors.Should().HaveCount(3);
        }

        [Fact]
        public void Delete_Get_WithValidId_ReturnsViewWithInstructor()
        {
            // Act
            var result = _controller.Delete(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<Instructor>().Subject;
            model.ID.Should().Be(1);
        }

        [Fact]
        public void DeleteConfirmed_WithValidId_DeletesInstructorAndRedirects()
        {
            // Act
            var result = _controller.DeleteConfirmed(1);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _context.Instructors.Should().HaveCount(1);
            _context.Instructors.Find(1).Should().BeNull();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
