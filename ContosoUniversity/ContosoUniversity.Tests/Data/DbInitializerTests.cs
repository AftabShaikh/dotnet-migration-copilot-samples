using System;
using System.Linq;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Data
{
    public class DbInitializerTests : IDisposable
    {
        private readonly SchoolContext _context;

        public DbInitializerTests()
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);
        }

        [Fact]
        public void Initialize_WithEmptyDatabase_SeedsData()
        {
            // Act
            DbInitializer.Initialize(_context);

            // Assert
            _context.Students.Should().NotBeEmpty();
            _context.Courses.Should().NotBeEmpty();
            _context.Departments.Should().NotBeEmpty();
            _context.Instructors.Should().NotBeEmpty();
        }

        [Fact]
        public void Initialize_WithExistingData_DoesNotSeed()
        {
            // Arrange
            _context.Students.Add(new Student
            {
                FirstMidName = "Test",
                LastName = "Student",
                EnrollmentDate = DateTime.Now
            });
            _context.SaveChanges();

            var initialCount = _context.Students.Count();

            // Act
            DbInitializer.Initialize(_context);

            // Assert
            _context.Students.Count().Should().Be(initialCount);
        }

        [Fact]
        public void Initialize_CreatesStudentsWithEnrollments()
        {
            // Act
            DbInitializer.Initialize(_context);

            // Assert
            var studentsWithEnrollments = _context.Students
                .Include(s => s.Enrollments)
                .Where(s => s.Enrollments.Any())
                .ToList();

            studentsWithEnrollments.Should().NotBeEmpty();
        }

        [Fact]
        public void Initialize_CreatesInstructorsWithCourses()
        {
            // Act
            DbInitializer.Initialize(_context);

            // Assert
            var instructorsWithCourses = _context.Instructors
                .Include(i => i.CourseAssignments)
                .Where(i => i.CourseAssignments.Any())
                .ToList();

            instructorsWithCourses.Should().NotBeEmpty();
        }

        [Fact]
        public void Initialize_CreatesInstructorsWithOfficeAssignments()
        {
            // Act
            DbInitializer.Initialize(_context);

            // Assert
            var instructorsWithOffices = _context.Instructors
                .Include(i => i.OfficeAssignment)
                .Where(i => i.OfficeAssignment != null)
                .ToList();

            instructorsWithOffices.Should().NotBeEmpty();
        }

        [Fact]
        public void Initialize_CreatesDepartmentsWithAdministrators()
        {
            // Act
            DbInitializer.Initialize(_context);

            // Assert
            var departmentsWithAdmins = _context.Departments
                .Where(d => d.InstructorID != null)
                .ToList();

            departmentsWithAdmins.Should().NotBeEmpty();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
