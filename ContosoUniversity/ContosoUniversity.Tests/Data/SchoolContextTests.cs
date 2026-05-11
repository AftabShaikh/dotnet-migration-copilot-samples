using System;
using System.Linq;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Data
{
    public class SchoolContextTests : IDisposable
    {
        private readonly SchoolContext _context;

        public SchoolContextTests()
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SchoolContext(options);
        }

        [Fact]
        public void CanAddStudent()
        {
            // Arrange
            var student = new Student
            {
                FirstMidName = "Test",
                LastName = "Student",
                EnrollmentDate = DateTime.Parse("2020-09-01")
            };

            // Act
            _context.Students.Add(student);
            _context.SaveChanges();

            // Assert
            var savedStudent = _context.Students.FirstOrDefault(s => s.LastName == "Student");
            savedStudent.Should().NotBeNull();
            savedStudent.FirstMidName.Should().Be("Test");
        }

        [Fact]
        public void CanAddCourse()
        {
            // Arrange
            var course = new Course
            {
                CourseID = 1050,
                Title = "Chemistry",
                Credits = 3
            };

            // Act
            _context.Courses.Add(course);
            _context.SaveChanges();

            // Assert
            var savedCourse = _context.Courses.Find(1050);
            savedCourse.Should().NotBeNull();
            savedCourse.Title.Should().Be("Chemistry");
        }

        [Fact]
        public void CanAddDepartment()
        {
            // Arrange
            var department = new Department
            {
                Name = "Engineering",
                Budget = 350000,
                StartDate = DateTime.Parse("2007-09-01")
            };

            // Act
            _context.Departments.Add(department);
            _context.SaveChanges();

            // Assert
            var savedDepartment = _context.Departments.FirstOrDefault(d => d.Name == "Engineering");
            savedDepartment.Should().NotBeNull();
            savedDepartment.Budget.Should().Be(350000);
        }

        [Fact]
        public void CanAddInstructor()
        {
            // Arrange
            var instructor = new Instructor
            {
                FirstMidName = "Kim",
                LastName = "Abercrombie",
                HireDate = DateTime.Parse("1995-03-11")
            };

            // Act
            _context.Instructors.Add(instructor);
            _context.SaveChanges();

            // Assert
            var savedInstructor = _context.Instructors.FirstOrDefault(i => i.LastName == "Abercrombie");
            savedInstructor.Should().NotBeNull();
            savedInstructor.FirstMidName.Should().Be("Kim");
        }

        [Fact]
        public void CanCreateEnrollment()
        {
            // Arrange
            var student = new Student
            {
                FirstMidName = "Test",
                LastName = "Student",
                EnrollmentDate = DateTime.Parse("2020-09-01")
            };

            var course = new Course
            {
                CourseID = 1050,
                Title = "Chemistry",
                Credits = 3
            };

            _context.Students.Add(student);
            _context.Courses.Add(course);
            _context.SaveChanges();

            var enrollment = new Enrollment
            {
                CourseID = course.CourseID,
                StudentID = student.ID,
                Grade = Grade.A
            };

            // Act
            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            // Assert
            var savedEnrollment = _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefault();

            savedEnrollment.Should().NotBeNull();
            savedEnrollment.Student.LastName.Should().Be("Student");
            savedEnrollment.Course.Title.Should().Be("Chemistry");
            savedEnrollment.Grade.Should().Be(Grade.A);
        }

        [Fact]
        public void CanCreateCourseAssignment()
        {
            // Arrange
            var instructor = new Instructor
            {
                FirstMidName = "Kim",
                LastName = "Abercrombie",
                HireDate = DateTime.Parse("1995-03-11")
            };

            var course = new Course
            {
                CourseID = 1050,
                Title = "Chemistry",
                Credits = 3
            };

            _context.Instructors.Add(instructor);
            _context.Courses.Add(course);
            _context.SaveChanges();

            var courseAssignment = new CourseAssignment
            {
                InstructorID = instructor.ID,
                CourseID = course.CourseID
            };

            // Act
            _context.CourseAssignments.Add(courseAssignment);
            _context.SaveChanges();

            // Assert
            var savedAssignment = _context.CourseAssignments
                .Include(ca => ca.Instructor)
                .Include(ca => ca.Course)
                .FirstOrDefault();

            savedAssignment.Should().NotBeNull();
            savedAssignment.Instructor.LastName.Should().Be("Abercrombie");
            savedAssignment.Course.Title.Should().Be("Chemistry");
        }

        [Fact(Skip = "RowVersion is not automatically set by InMemory database")]
        public void Department_RowVersion_IsSetOnCreate()
        {
            // Arrange
            var department = new Department
            {
                Name = "Engineering",
                Budget = 350000,
                StartDate = DateTime.Parse("2007-09-01")
            };

            // Act
            _context.Departments.Add(department);
            _context.SaveChanges();

            // Assert
            var savedDepartment = _context.Departments.FirstOrDefault();
            savedDepartment.RowVersion.Should().NotBeNull();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
