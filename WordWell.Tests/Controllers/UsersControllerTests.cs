using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WordWell.Controllers;
using WordWell.Data;
using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Controllers
{
    /// <summary>
    /// Unit tests for the UsersController class
    /// These tests verify that the UsersController works correctly
    /// </summary>
    public class UsersControllerTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<ILogger<UsersController>> _mockLogger;
        private readonly UsersController _usersController;

        public UsersControllerTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockLogger = MockLoggerHelper.CreateMockLogger<UsersController>();
            _usersController = new UsersController(_mockUserRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public void GetUsers_WithNoFilters_ShouldReturnAllUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var pagedResult = TestDataBuilder.CreatePagedResult(users, users.Count, 1, 10);

            _mockUserRepository.Setup(x => x.GetUsersWithFilter(It.IsAny<UserFilterRequest>()))
                .Returns(pagedResult);

            // Act
            var result = _usersController.GetUsers();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<PagedResult<User>>();
        }

        [Fact]
        public void GetUsers_WithFilters_ShouldReturnFilteredUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var filteredUsers = users.Where(u => u.Role.Contains("Admin")).ToList();
            var pagedResult = TestDataBuilder.CreatePagedResult(filteredUsers, filteredUsers.Count, 1, 10);

            _mockUserRepository.Setup(x => x.GetUsersWithFilter(It.IsAny<UserFilterRequest>()))
                .Returns(pagedResult);

            // Act
            var result = _usersController.GetUsers(role: "Admin");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetUsers_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockUserRepository.Setup(x => x.GetUsersWithFilter(It.IsAny<UserFilterRequest>()))
                .Throws(new Exception("Database error"));

            // Act
            var result = _usersController.GetUsers();

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
            objectResult.Value.Should().Be("An error occurred while processing your request");
        }

        [Fact]
        public void SearchUsersByUsername_WithValidUsername_ShouldReturnMatchingUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var searchResults = users.Where(u => u.Username.Contains("admin")).ToList();

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _usersController.SearchUsersByUsername("admin");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<User>>();
        }

        [Fact]
        public void SearchUsersByUsername_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockUserRepository.Setup(x => x.GetAllUsers())
                .Throws(new Exception("Database error"));

            // Act
            var result = _usersController.SearchUsersByUsername("admin");

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void SearchUsersByRole_WithValidRole_ShouldReturnMatchingUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var searchResults = users.Where(u => u.Role.Contains("Admin")).ToList();

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _usersController.SearchUsersByRole("Admin");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<User>>();
        }

        [Fact]
        public void SearchUsersByRole_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockUserRepository.Setup(x => x.GetAllUsers())
                .Throws(new Exception("Database error"));

            // Act
            var result = _usersController.SearchUsersByRole("Admin");

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void GetUserById_WithValidId_ShouldReturnUser()
        {
            // Arrange
            var userId = 1;
            var user = TestDataBuilder.CreateUser(userId, "admin", "admin@wordwell.com", "Admin");

            _mockUserRepository.Setup(x => x.GetUserById(userId)).Returns(user);

            // Act
            var result = _usersController.GetUserById(userId);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<User>();
        }

        [Fact]
        public void GetUserById_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var userId = 999;

            _mockUserRepository.Setup(x => x.GetUserById(userId)).Returns((User?)null);

            // Act
            var result = _usersController.GetUserById(userId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be($"User with ID {userId} not found.");
        }

        [Fact]
        public void GetUserById_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var userId = 1;

            _mockUserRepository.Setup(x => x.GetUserById(userId))
                .Throws(new Exception("Database error"));

            // Act
            var result = _usersController.GetUserById(userId);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void GetAllRoles_ShouldReturnAllRoles()
        {
            // Arrange
            var roles = new List<string> { "Admin", "Author", "Standard User" };

            _mockUserRepository.Setup(x => x.GetAllRoles()).Returns(roles);

            // Act
            var result = _usersController.GetAllRoles();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<string>>();
        }

        [Fact]
        public void GetAllRoles_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockUserRepository.Setup(x => x.GetAllRoles())
                .Throws(new Exception("Database error"));

            // Act
            var result = _usersController.GetAllRoles();

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Theory]
        [InlineData(1, "admin", "admin@wordwell.com", "Admin")]
        [InlineData(2, "author1", "author1@wordwell.com", "Author")]
        [InlineData(3, "user1", "user1@wordwell.com", "Standard User")]
        public void GetUsers_WithDifferentFilters_ShouldCallRepositoryWithCorrectFilter(int? id, string? username, string? email, string? role)
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var pagedResult = TestDataBuilder.CreatePagedResult(users, users.Count, 1, 10);

            _mockUserRepository.Setup(x => x.GetUsersWithFilter(It.IsAny<UserFilterRequest>()))
                .Returns(pagedResult);

            // Act
            _usersController.GetUsers(id, username, email, role);

            // Assert
            _mockUserRepository.Verify(x => x.GetUsersWithFilter(It.Is<UserFilterRequest>(f => 
                f.Id == id && 
                f.Username == username && 
                f.Email == email && 
                f.Role == role)), Times.Once);
        }

        [Theory]
        [InlineData(1, 10, "username", "asc")]
        [InlineData(2, 20, "email", "desc")]
        [InlineData(3, 5, "role", "asc")]
        public void GetUsers_WithPaginationAndSorting_ShouldCallRepositoryWithCorrectParameters(int pageNumber, int pageSize, string? sortBy, string? sortOrder)
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var pagedResult = TestDataBuilder.CreatePagedResult(users, users.Count, pageNumber, pageSize);

            _mockUserRepository.Setup(x => x.GetUsersWithFilter(It.IsAny<UserFilterRequest>()))
                .Returns(pagedResult);

            // Act
            _usersController.GetUsers(pageNumber: pageNumber, pageSize: pageSize, sortBy: sortBy, sortOrder: sortOrder);

            // Assert
            _mockUserRepository.Verify(x => x.GetUsersWithFilter(It.Is<UserFilterRequest>(f => 
                f.PageNumber == pageNumber && 
                f.PageSize == pageSize && 
                f.SortBy == sortBy && 
                f.SortOrder == sortOrder)), Times.Once);
        }

        [Fact]
        public void SearchUsersByUsername_WithCaseInsensitiveSearch_ShouldReturnMatchingUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var searchResults = users.Where(u => u.Username.ToLower().Contains("ADMIN".ToLower())).ToList();

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _usersController.SearchUsersByUsername("ADMIN");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            var returnedUsers = okResult!.Value as List<User>;
            returnedUsers.Should().NotBeNull();
            returnedUsers!.Should().HaveCount(1);
            returnedUsers.First().Username.Should().Be("admin");
        }

        [Fact]
        public void SearchUsersByRole_WithCaseInsensitiveSearch_ShouldReturnMatchingUsers()
        {
            // Arrange
            var users = TestDataBuilder.CreateTestUsers();
            var searchResults = users.Where(u => u.Role.ToLower().Contains("admin".ToLower())).ToList();

            _mockUserRepository.Setup(x => x.GetAllUsers()).Returns(users);

            // Act
            var result = _usersController.SearchUsersByRole("admin");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            var returnedUsers = okResult!.Value as List<User>;
            returnedUsers.Should().NotBeNull();
            returnedUsers!.Should().HaveCount(1);
            returnedUsers.First().Role.Should().Be("Admin");
        }
    }
}
