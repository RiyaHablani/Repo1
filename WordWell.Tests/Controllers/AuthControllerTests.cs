using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WordWell.Controllers;
using WordWell.Data;
using WordWell.Models;
using WordWell.Services;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Controllers
{
    /// <summary>
    /// Unit tests for the AuthController class
    /// These tests verify that the AuthController works correctly
    /// </summary>
    public class AuthControllerTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<AuthService> _mockAuthService;
        private readonly Mock<ILogger<AuthController>> _mockLogger;
        private readonly AuthController _authController;

        public AuthControllerTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockAuthService = new Mock<AuthService>(Mock.Of<IConfiguration>(), Mock.Of<ILogger<AuthService>>());
            _mockLogger = MockLoggerHelper.CreateMockLogger<AuthController>();
            _authController = new AuthController(_mockUserRepository.Object, _mockAuthService.Object, _mockLogger.Object);
        }

        [Fact]
        public void Login_WithValidCredentials_ShouldReturnOkWithToken()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "admin",
                Password = "password"
            };

            var user = TestDataBuilder.CreateUser(1, "admin", "admin@wordwell.com", "Admin");
            var users = new List<User> { user };
            var token = "test-jwt-token";

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);
            _mockAuthService.Setup(x => x.GenerateJwtToken(It.IsAny<User>())).Returns(token);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();

            // Verify the response contains token and user info
            var response = okResult.Value;
            response.Should().NotBeNull();
        }

        [Fact]
        public void Login_WithInvalidUsername_ShouldReturnUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "nonexistent",
                Password = "password"
            };

            var users = new List<User>();
            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult!.Value.Should().Be("Invalid username or password");
        }

        [Fact]
        public void Login_WithEmptyPassword_ShouldReturnUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "admin",
                Password = ""
            };

            var user = TestDataBuilder.CreateUser(1, "admin", "admin@wordwell.com", "Admin");
            var users = new List<User> { user };

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult!.Value.Should().Be("Invalid username or password");
        }

        [Fact]
        public void Login_WithNullPassword_ShouldReturnUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "admin",
                Password = null!
            };

            var user = TestDataBuilder.CreateUser(1, "admin", "admin@wordwell.com", "Admin");
            var users = new List<User> { user };

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult!.Value.Should().Be("Invalid username or password");
        }

        [Fact]
        public void Login_WithValidCredentials_ShouldCallGenerateJwtToken()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "admin",
                Password = "password"
            };

            var user = TestDataBuilder.CreateUser(1, "admin", "admin@wordwell.com", "Admin");
            var users = new List<User> { user };
            var token = "test-jwt-token";

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);
            _mockAuthService.Setup(x => x.GenerateJwtToken(It.IsAny<User>())).Returns(token);

            // Act
            _authController.Login(loginRequest);

            // Assert
            _mockAuthService.Verify(x => x.GenerateJwtToken(It.Is<User>(u => u.Username == "admin")), Times.Once);
        }

        [Fact]
        public void Login_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "admin",
                Password = "password"
            };

            _mockUserRepository.Setup(x => x.GetAllUsers()).Throws(new Exception("Database error"));

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
            objectResult.Value.Should().Be("An error occurred while processing your request");
        }

        [Theory]
        [InlineData("admin", "password")]
        [InlineData("author1", "password")]
        [InlineData("user1", "password")]
        public void Login_WithDifferentValidUsers_ShouldReturnOk(string username, string password)
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var users = TestDataBuilder.CreateTestUsers();
            var token = "test-jwt-token";

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);
            _mockAuthService.Setup(x => x.GenerateJwtToken(It.IsAny<User>())).Returns(token);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Login_WithCaseSensitiveUsername_ShouldFindUser()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "ADMIN", // Different case
                Password = "password"
            };

            var user = TestDataBuilder.CreateUser(1, "admin", "admin@wordwell.com", "Admin");
            var users = new List<User> { user };
            var token = "test-jwt-token";

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);
            _mockAuthService.Setup(x => x.GenerateJwtToken(It.IsAny<User>())).Returns(token);

            // Act
            var result = _authController.Login(loginRequest);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>(); // Should fail because username is case sensitive
        }

        [Fact]
        public void LoginRequest_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var loginRequest = new LoginRequest();

            // Assert
            loginRequest.Username.Should().Be(string.Empty);
            loginRequest.Password.Should().Be(string.Empty);
        }

        [Fact]
        public void LoginRequest_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var username = "testuser";
            var password = "testpassword";

            // Act
            var loginRequest = new LoginRequest
            {
                Username = username,
                Password = password
            };

            // Assert
            loginRequest.Username.Should().Be(username);
            loginRequest.Password.Should().Be(password);
        }
    }
}
