using System;
using ContosoUniversity.Models;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ContosoUniversity.Services
{
    public class NotificationService : IDisposable
    {
        private readonly string _queuePath;
        private readonly ILogger<NotificationService> _logger;
        private readonly bool _isAvailable;
        private object _queue; // Using object to avoid compile-time dependency

        public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
        {
            _logger = logger;
            _queuePath = configuration["NotificationQueuePath"] ?? @".\Private$\ContosoUniversityNotifications";
            _isAvailable = false;

            try
            {
                // Try to use System.Messaging if available
                var messagingAssembly = System.Reflection.Assembly.Load("System.Messaging");
                if (messagingAssembly != null)
                {
                    var messageQueueType = messagingAssembly.GetType("System.Messaging.MessageQueue");
                    var existsMethod = messageQueueType.GetMethod("Exists", new[] { typeof(string) });

                    bool queueExists = (bool)existsMethod.Invoke(null, new object[] { _queuePath });

                    if (!queueExists)
                    {
                        var createMethod = messageQueueType.GetMethod("Create", new[] { typeof(string) });
                        _queue = createMethod.Invoke(null, new object[] { _queuePath });

                        var setPermissionsMethod = messageQueueType.GetMethod("SetPermissions", 
                            new[] { typeof(string), messagingAssembly.GetType("System.Messaging.MessageQueueAccessRights") });
                        var fullControlValue = Enum.Parse(messagingAssembly.GetType("System.Messaging.MessageQueueAccessRights"), "FullControl");
                        setPermissionsMethod.Invoke(_queue, new object[] { "Everyone", fullControlValue });
                    }
                    else
                    {
                        _queue = Activator.CreateInstance(messageQueueType, _queuePath);
                    }

                    // Set formatter
                    var xmlFormatterType = messagingAssembly.GetType("System.Messaging.XmlMessageFormatter");
                    var formatter = Activator.CreateInstance(xmlFormatterType, new object[] { new Type[] { typeof(string) } });
                    var formatterProperty = messageQueueType.GetProperty("Formatter");
                    formatterProperty.SetValue(_queue, formatter);

                    _isAvailable = true;
                    _logger.LogInformation("Notification service initialized successfully with MSMQ");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MSMQ is not available. Notifications will be logged instead. Error: {Message}", ex.Message);
                _isAvailable = false;
            }
        }

        public void SendNotification(string entityType, string entityId, EntityOperation operation, string userName = null)
        {
            SendNotification(entityType, entityId, null, operation, userName);
        }

        public void SendNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation, string userName = null)
        {
            try
            {
                var notification = new Notification
                {
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                if (_isAvailable && _queue != null)
                {
                    var jsonMessage = JsonConvert.SerializeObject(notification);

                    var messagingAssembly = System.Reflection.Assembly.Load("System.Messaging");
                    var messageType = messagingAssembly.GetType("System.Messaging.Message");
                    var message = Activator.CreateInstance(messageType, jsonMessage);

                    var labelProperty = messageType.GetProperty("Label");
                    labelProperty.SetValue(message, $"{entityType} {operation}");

                    var priorityProperty = messageType.GetProperty("Priority");
                    var priorityEnum = messagingAssembly.GetType("System.Messaging.MessagePriority");
                    var normalPriority = Enum.Parse(priorityEnum, "Normal");
                    priorityProperty.SetValue(message, normalPriority);

                    var sendMethod = _queue.GetType().GetMethod("Send", new[] { messageType });
                    sendMethod.Invoke(_queue, new[] { message });

                    _logger.LogInformation("Notification sent: {Message}", notification.Message);
                }
                else
                {
                    // Fallback: Just log the notification
                    _logger.LogInformation("Notification (MSMQ unavailable): {Message} by {User}", notification.Message, notification.CreatedBy);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send notification: {Message}", ex.Message);
            }
        }

        public Notification ReceiveNotification()
        {
            if (!_isAvailable || _queue == null)
            {
                return null;
            }

            try
            {
                var receiveMethod = _queue.GetType().GetMethod("Receive", new[] { typeof(TimeSpan) });
                var message = receiveMethod.Invoke(_queue, new object[] { TimeSpan.FromSeconds(1) });

                var bodyProperty = message.GetType().GetProperty("Body");
                var jsonContent = bodyProperty.GetValue(message).ToString();

                return JsonConvert.DeserializeObject<Notification>(jsonContent);
            }
            catch (Exception ex)
            {
                // Check if it's a timeout exception
                if (ex.InnerException?.GetType().Name == "MessageQueueException")
                {
                    return null;
                }

                _logger.LogError(ex, "Failed to receive notification: {Message}", ex.Message);
                return null;
            }
        }

        public void MarkAsRead(int notificationId)
        {
            _logger.LogInformation("Notification {Id} marked as read", notificationId);
        }

        private string GenerateMessage(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName) 
                ? $"{entityType} '{entityDisplayName}'" 
                : $"{entityType} (ID: {entityId})";

            switch (operation)
            {
                case EntityOperation.CREATE:
                    return $"New {displayText} has been created";
                case EntityOperation.UPDATE:
                    return $"{displayText} has been updated";
                case EntityOperation.DELETE:
                    return $"{displayText} has been deleted";
                default:
                    return $"{displayText} operation: {operation}";
            }
        }

        public void Dispose()
        {
            if (_queue != null && _queue is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
