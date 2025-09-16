using Microsoft.Extensions.Configuration;

namespace WordWell.Tests.Utilities
{
    /// <summary>
    /// Helper class to create test configurations
    /// This makes it easy to create configuration objects for testing
    /// </summary>
    public static class TestConfigurationHelper
    {
        /// <summary>
        /// Creates a test configuration with JWT settings
        /// </summary>
        public static IConfiguration CreateTestConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:SecretKey"] = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
                    ["JwtSettings:Issuer"] = "WordWell",
                    ["JwtSettings:Audience"] = "WordWellUsers"
                })
                .Build();

            return configuration;
        }

        /// <summary>
        /// Creates a test configuration with custom JWT settings
        /// </summary>
        public static IConfiguration CreateTestConfiguration(string secretKey, string issuer, string audience)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:SecretKey"] = secretKey,
                    ["JwtSettings:Issuer"] = issuer,
                    ["JwtSettings:Audience"] = audience
                })
                .Build();

            return configuration;
        }

        /// <summary>
        /// Creates a test configuration with connection string
        /// </summary>
        public static IConfiguration CreateTestConfigurationWithConnectionString()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Server=(localdb)\\mssqllocaldb;Database=WordWellTest;Trusted_Connection=true;MultipleActiveResultSets=true",
                    ["JwtSettings:SecretKey"] = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
                    ["JwtSettings:Issuer"] = "WordWell",
                    ["JwtSettings:Audience"] = "WordWellUsers"
                })
                .Build();

            return configuration;
        }
    }
}

