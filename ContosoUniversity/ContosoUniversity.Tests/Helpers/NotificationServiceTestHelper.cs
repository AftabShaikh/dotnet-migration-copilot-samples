using System.Collections.Generic;
using ContosoUniversity.Services;
using Microsoft.Extensions.Configuration;

namespace ContosoUniversity.Tests.Helpers
{
    public static class NotificationServiceTestHelper
    {
        public static NotificationService CreateTestNotificationService()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"NotificationQueuePath", @".\Private$\TestQueue"}
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            return new NotificationService(configuration);
        }
    }
}
