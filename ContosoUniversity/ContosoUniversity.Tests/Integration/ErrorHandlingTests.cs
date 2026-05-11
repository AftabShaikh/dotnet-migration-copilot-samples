using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Integration
{
    public class ErrorHandlingTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ErrorHandlingTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
        }

        [Fact]
        public async Task Get_NonExistentPage_Returns404()
        {
            // Act
            var response = await _client.GetAsync("/NonExistent/Page");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_StudentDetails_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/Students/Details/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_CourseDetails_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/Courses/Details/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_DepartmentDetails_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/Departments/Details/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_InstructorDetails_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/Instructors/Details/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Get_ErrorPage_ReturnsSuccess()
        {
            // Act
            var response = await _client.GetAsync("/Home/Error");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Error");
        }

        [Theory]
        [InlineData(404)]
        [InlineData(500)]
        [InlineData(403)]
        public async Task Get_StatusErrorCodePage_WithCode_ReturnsSuccess(int statusCode)
        {
            // Act
            var response = await _client.GetAsync($"/Home/StatusErrorCode?code={statusCode}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Error");
        }
    }
}
