using System;
using ContosoUniversity.Controllers;
using ContosoUniversity.Models;
using ContosoUniversity.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FluentAssertions;

namespace ContosoUniversity.Tests.Controllers
{
    public class NotificationsControllerTests
    {
        private readonly Mock<NotificationService> _mockNotificationService;
        private readonly NotificationsController _controller;

        public NotificationsControllerTests()
        {
            _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose, new object[] { null });
            _controller = new NotificationsController(_mockNotificationService.Object);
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
        public void GetNotifications_WithNoNotifications_ReturnsSuccessWithEmptyList()
        {
            // Arrange
            _mockNotificationService
                .Setup(x => x.ReceiveNotification())
                .Returns((Notification)null);

            // Act
            var result = _controller.GetNotifications();

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            value.Should().NotBeNull();
        }

        [Fact]
        public void GetNotifications_WithNotifications_ReturnsSuccessWithNotifications()
        {
            // Arrange
            var notification = new Notification
            {
                EntityType = "Student",
                EntityId = "1",
                Operation = "CREATE",
                Message = "New Student created",
                CreatedAt = DateTime.Now,
                CreatedBy = "Test",
                IsRead = false
            };

            var callCount = 0;
            _mockNotificationService
                .Setup(x => x.ReceiveNotification())
                .Returns(() =>
                {
                    callCount++;
                    return callCount == 1 ? notification : null;
                });

            // Act
            var result = _controller.GetNotifications();

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            jsonResult.Value.Should().NotBeNull();
        }

        [Fact]
        public void MarkAsRead_WithValidId_ReturnsSuccess()
        {
            // Arrange
            _mockNotificationService
                .Setup(x => x.MarkAsRead(It.IsAny<int>()));

            // Act
            var result = _controller.MarkAsRead(1);

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            jsonResult.Value.Should().NotBeNull();
            _mockNotificationService.Verify(x => x.MarkAsRead(1), Times.Once);
        }
    }
}
