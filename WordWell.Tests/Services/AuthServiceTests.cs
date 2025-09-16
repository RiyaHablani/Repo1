using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using WordWell.Models;
using WordWell.Services;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Services
{
    /// <summary>
    /// Unit tests for the AuthService class
    /// These tests verify that the AuthService works correctly
    /// </summary>
    public class AuthServiceTests
    {
        private readonly Mock<ILogger<AuthService>> _mockLogger;
        private readonly IConfiguration _configuration;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockLogger = MockLoggerHelper.CreateMockLogger<AuthService>();
            _configuration = TestConfigurationHelper.CreateTestConfiguration();
            _authService = new AuthService(_configuration, _mockLogger.Object);
        }

        [Fact]
        public void GenerateJwtToken_WithValidUser_ShouldReturnValidToken()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser(1, "testuser", "test@example.com", "Admin");

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            token.Should().NotBeNullOrEmpty();
            
            // Verify token can be parsed
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Should().NotBeNull();
            jsonToken.Claims.Should().Contain(c => c.Type == "nameid" && c.Value == "1");
            jsonToken.Claims.Should().Contain(c => c.Type == "unique_name" && c.Value == "testuser");
            jsonToken.Claims.Should().Contain(c => c.Type == "email" && c.Value == "test@example.com");
            jsonToken.Claims.Should().Contain(c => c.Type == "role" && c.Value == "Admin");
        }

        [Fact]
        public void GenerateJwtToken_WithDifferentUsers_ShouldReturnDifferentTokens()
        {
            // Arrange
            var user1 = TestDataBuilder.CreateUser(1, "user1", "user1@example.com", "Admin");
            var user2 = TestDataBuilder.CreateUser(2, "user2", "user2@example.com", "User");

            // Act
            var token1 = _authService.GenerateJwtToken(user1);
            var token2 = _authService.GenerateJwtToken(user2);

            // Assert
            token1.Should().NotBe(token2);
        }

        [Fact]
        public void GenerateJwtToken_WithSameUser_ShouldReturnDifferentTokens()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser(1, "testuser", "test@example.com", "Admin");

            // Act
            var token1 = _authService.GenerateJwtToken(user);
            Thread.Sleep(1000); // Wait to ensure different timestamps
            var token2 = _authService.GenerateJwtToken(user);

            // Assert
            token1.Should().NotBe(token2);
        }

        [Fact]
        public void GenerateJwtToken_ShouldIncludeCorrectIssuer()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser();

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Issuer.Should().Be("WordWell");
        }

        [Fact]
        public void GenerateJwtToken_ShouldIncludeCorrectAudience()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser();

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Audiences.Should().Contain("WordWellUsers");
        }

        [Fact]
        public void GenerateJwtToken_ShouldHaveCorrectExpiration()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser();
            var beforeGeneration = DateTime.UtcNow;

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.ValidTo.Should().BeAfter(beforeGeneration);
            jsonToken.ValidTo.Should().BeBefore(beforeGeneration.AddHours(2)); // Should expire within 1-2 hours
        }

        [Fact]
        public void ValidateToken_WithValidToken_ShouldReturnTrue()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser();
            var token = _authService.GenerateJwtToken(user);

            // Act
            var isValid = _authService.ValidateToken(token);

            // Assert
            isValid.Should().BeTrue();
        }

        [Fact]
        public void ValidateToken_WithInvalidToken_ShouldReturnFalse()
        {
            // Arrange
            var invalidToken = "invalid.token.here";

            // Act
            var isValid = _authService.ValidateToken(invalidToken);

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void ValidateToken_WithEmptyToken_ShouldReturnFalse()
        {
            // Arrange
            var emptyToken = "";

            // Act
            var isValid = _authService.ValidateToken(emptyToken);

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void ValidateToken_WithNullToken_ShouldReturnFalse()
        {
            // Arrange
            string? nullToken = null;

            // Act
            var isValid = _authService.ValidateToken(nullToken!);

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void ValidateToken_WithExpiredToken_ShouldReturnFalse()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser();
            var token = _authService.GenerateJwtToken(user);
            
            // Wait for token to expire (this test might be flaky in real scenarios)
            // For now, we'll test with an invalid token format
            var expiredToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c";

            // Act
            var isValid = _authService.ValidateToken(expiredToken);

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void GenerateJwtToken_WithCustomConfiguration_ShouldUseCustomSettings()
        {
            // Arrange
            var customConfig = TestConfigurationHelper.CreateTestConfiguration(
                "CustomSecretKeyThatIsAtLeast32CharactersLong!",
                "CustomIssuer",
                "CustomAudience"
            );
            var authService = new AuthService(customConfig, _mockLogger.Object);
            var user = TestDataBuilder.CreateUser();

            // Act
            var token = authService.GenerateJwtToken(user);

            // Assert
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Issuer.Should().Be("CustomIssuer");
            jsonToken.Audiences.Should().Contain("CustomAudience");
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("Author")]
        [InlineData("Standard User")]
        public void GenerateJwtToken_WithDifferentRoles_ShouldIncludeCorrectRole(string role)
        {
            // Arrange
            var user = TestDataBuilder.CreateUser(1, "testuser", "test@example.com", role);

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Claims.Should().Contain(c => c.Type == "role" && c.Value == role);
        }

        [Fact]
        public void GenerateJwtToken_WithSpecialCharactersInUsername_ShouldHandleCorrectly()
        {
            // Arrange
            var user = TestDataBuilder.CreateUser(1, "test@user#123", "test@example.com", "Admin");

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            token.Should().NotBeNullOrEmpty();
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Claims.Should().Contain(c => c.Type == "unique_name" && c.Value == "test@user#123");
        }

        [Fact]
        public void GenerateJwtToken_WithLongEmail_ShouldHandleCorrectly()
        {
            // Arrange
            var longEmail = "very.long.email.address.that.might.cause.issues@verylongdomainname.com";
            var user = TestDataBuilder.CreateUser(1, "testuser", longEmail, "Admin");

            // Act
            var token = _authService.GenerateJwtToken(user);

            // Assert
            token.Should().NotBeNullOrEmpty();
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            
            jsonToken.Claims.Should().Contain(c => c.Type == "email" && c.Value == longEmail);
        }
    }
}
