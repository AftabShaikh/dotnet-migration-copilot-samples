using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Integration
{
    public class RoutingTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public RoutingTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Home")]
        [InlineData("/Home/Index")]
        public async Task Get_HomeEndpoints_ReturnsSuccessAndCorrectContentType(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.EnsureSuccessStatusCode();
            response.Content.Headers.ContentType.ToString().Should().Contain("text/html");
        }

        [Theory]
        [InlineData("/Home/About")]
        [InlineData("/Home/Contact")]
        public async Task Get_HomePages_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Theory]
        [InlineData("/Students")]
        [InlineData("/Students/Index")]
        public async Task Get_StudentsIndex_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Theory]
        [InlineData("/Courses")]
        [InlineData("/Courses/Index")]
        public async Task Get_CoursesIndex_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Theory]
        [InlineData("/Departments")]
        [InlineData("/Departments/Index")]
        public async Task Get_DepartmentsIndex_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Theory]
        [InlineData("/Instructors")]
        [InlineData("/Instructors/Index")]
        public async Task Get_InstructorsIndex_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Get_InvalidRoute_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/InvalidController/InvalidAction");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Theory]
        [InlineData("/Students/Create")]
        [InlineData("/Courses/Create")]
        [InlineData("/Departments/Create")]
        [InlineData("/Instructors/Create")]
        public async Task Get_CreatePages_ReturnsSuccess(string url)
        {
            // Act
            var response = await _client.GetAsync(url);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Get_DefaultRoute_RedirectsToHome()
        {
            // Act
            var response = await _client.GetAsync("/");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Contoso University");
        }
    }
}
