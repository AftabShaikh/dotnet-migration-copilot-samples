using Microsoft.Extensions.Configuration;

namespace ContosoUniversity.Helpers
{
    public static class AzureAdHelper
    {
        private static bool? _isConfigured;
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static bool IsAzureAdConfigured()
        {
            if (_isConfigured.HasValue)
                return _isConfigured.Value;

            if (_configuration == null)
                return false;

            var azureAdSection = _configuration.GetSection("AzureAd");
            var tenantId = azureAdSection["TenantId"];
            var clientId = azureAdSection["ClientId"];

            _isConfigured = !string.IsNullOrWhiteSpace(tenantId) && 
                           !string.IsNullOrWhiteSpace(clientId) &&
                           !tenantId.StartsWith("Enter") && 
                           !clientId.StartsWith("Enter");

            return _isConfigured.Value;
        }
    }
}
