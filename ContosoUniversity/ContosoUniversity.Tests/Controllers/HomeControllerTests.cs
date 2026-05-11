using System;
using ContosoUniversity.Controllers;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Controllers
{
    public class HomeControllerTests
    {
        private readonly Mock<NotificationService> _mockNotificationService;
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose, new object[] { null });
            _controller = new HomeController(_mockNotificationService.Object);
        }

        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Act
            var result = _controller.Index();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public void Contact_ReturnsViewResult()
        {
            // Act
            var result = _controller.Contact();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            _controller.ViewBag.Message.Should().Be("Your contact page.");
        }

        [Fact]
        public void Error_ReturnsViewResult()
        {
            // Act
            var result = _controller.Error();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public void StatusErrorCode_WithCode404_ReturnsViewWith404Model()
        {
            // Act
            var result = _controller.StatusErrorCode(404);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.ViewName.Should().Be("StatusErrorCode");
            viewResult.Model.Should().Be(404);
        }

        [Fact]
        public void StatusErrorCode_WithCode500_ReturnsViewWith500Model()
        {
            // Act
            var result = _controller.StatusErrorCode(500);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().Be(500);
        }

        [Fact]
        public void Unauthorized_ReturnsViewResult()
        {
            // Act
            var result = _controller.Unauthorized();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            _controller.ViewBag.Message.Should().Be("You don't have permission to access this resource.");
        }
    }
}
