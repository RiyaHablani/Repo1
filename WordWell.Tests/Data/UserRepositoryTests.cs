using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WordWell.Data;
using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Data
{
    /// <summary>
    /// Unit tests for the UserRepository class
    /// These tests verify that the UserRepository works correctly with EF Core
    /// </summary>
    public class UserRepositoryTests : IDisposable
    {
        private readonly Mock<ILogger<UserRepository>> _mockLogger;
        private readonly WordWellDbContext _context;
        private readonly UserRepository _userRepository;

        public UserRepositoryTests()
        {
            _mockLogger = MockLoggerHelper.CreateMockLogger<UserRepository>();
            
            // Create in-memory database for testing
            var options = new DbContextOptionsBuilder<WordWellDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new WordWellDbContext(options);
            _userRepository = new UserRepository(_context, _mockLogger.Object);
            
            // Seed test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            var testUsers = new List<User>
            {
                new User { Id = 1, Username = "admin", Email = "admin@wordwell.com", Password = "admin123", Role = "Admin" },
                new User { Id = 2, Username = "author1", Email = "author1@wordwell.com", Password = "author123", Role = "Author" },
                new User { Id = 3, Username = "author2", Email = "author2@wordwell.com", Password = "author456", Role = "Author" },
                new User { Id = 4, Username = "user1", Email = "user1@wordwell.com", Password = "user123", Role = "User" },
                new User { Id = 5, Username = "user2", Email = "user2@wordwell.com", Password = "user456", Role = "User" }
            };

            _context.Users.AddRange(testUsers);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        [Fact]
        public void GetAllUsers_ShouldReturnAllUsers()
        {
            // Act
            var users = _userRepository.GetAllUsers();

            // Assert
            users.Should().NotBeNull();
            users.Should().HaveCount(5); // Based on the static data in UserRepository
            users.Should().Contain(u => u.Username == "admin");
            users.Should().Contain(u => u.Username == "author1");
            users.Should().Contain(u => u.Username == "author2");
            users.Should().Contain(u => u.Username == "user1");
            users.Should().Contain(u => u.Username == "user2");
        }

        [Fact]
        public void GetUserById_WithValidId_ShouldReturnUser()
        {
            // Arrange
            var validId = 1;

            // Act
            var user = _userRepository.GetUserById(validId);

            // Assert
            user.Should().NotBeNull();
            user!.Id.Should().Be(validId);
            user.Username.Should().Be("admin");
            user.Email.Should().Be("admin@wordwell.com");
            user.Role.Should().Be("Admin");
        }

        [Fact]
        public void GetUserById_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var invalidId = 999;

            // Act
            var user = _userRepository.GetUserById(invalidId);

            // Assert
            user.Should().BeNull();
        }

        [Fact]
        public void GetAllRoles_ShouldReturnAllRoles()
        {
            // Act
            var roles = _userRepository.GetAllRoles();

            // Assert
            roles.Should().NotBeNull();
            roles.Should().HaveCount(3);
            roles.Should().Contain("Admin");
            roles.Should().Contain("Author");
            roles.Should().Contain("Standard User");
        }

        [Fact]
        public void GetUsersWithFilter_WithNoFilters_ShouldReturnAllUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest();

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.TotalCount.Should().Be(5);
            result.PageNumber.Should().Be(1);
            result.PageSize.Should().Be(10);
        }

        [Fact]
        public void GetUsersWithFilter_WithIdFilter_ShouldReturnMatchingUser()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(id: 1);

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Id.Should().Be(1);
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetUsersWithFilter_WithUsernameFilter_ShouldReturnMatchingUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(username: "author");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(2);
            result.Data.Should().OnlyContain(u => u.Username.Contains("author"));
            result.TotalCount.Should().Be(2);
        }

        [Fact]
        public void GetUsersWithFilter_WithEmailFilter_ShouldReturnMatchingUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(email: "wordwell.com");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().OnlyContain(u => u.Email.Contains("wordwell.com"));
            result.TotalCount.Should().Be(5);
        }

        [Fact]
        public void GetUsersWithFilter_WithRoleFilter_ShouldReturnMatchingUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(role: "Admin");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Role.Should().Be("Admin");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetUsersWithFilter_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(pageNumber: 2, pageSize: 2);

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(2);
            result.TotalCount.Should().Be(5);
            result.PageNumber.Should().Be(2);
            result.PageSize.Should().Be(2);
        }

        [Fact]
        public void GetUsersWithFilter_WithSorting_ShouldReturnSortedUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(sortBy: "username", sortOrder: "desc");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInDescendingOrder(u => u.Username);
        }

        [Fact]
        public void GetUsersWithFilter_WithSortingById_ShouldReturnSortedUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(sortBy: "id", sortOrder: "asc");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(u => u.Id);
        }

        [Fact]
        public void GetUsersWithFilter_WithSortingByEmail_ShouldReturnSortedUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(sortBy: "email", sortOrder: "desc");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInDescendingOrder(u => u.Email);
        }

        [Fact]
        public void GetUsersWithFilter_WithSortingByRole_ShouldReturnSortedUsers()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(sortBy: "role", sortOrder: "asc");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(u => u.Role);
        }

        [Fact]
        public void GetUsersWithFilter_WithInvalidSortBy_ShouldUseDefaultSorting()
        {
            // Arrange
            var filter = TestDataBuilder.CreateUserFilterRequest(sortBy: "invalid");

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(u => u.Id);
        }

        [Fact]
        public void GetUsersWithFilter_WithEmptyFilters_ShouldReturnAllUsers()
        {
            // Arrange
            var filter = new UserFilterRequest
            {
                Id = null,
                Username = null,
                Email = null,
                Role = null,
                PageNumber = 1,
                PageSize = 10,
                SortBy = null,
                SortOrder = "asc"
            };

            // Act
            var result = _userRepository.GetUsersWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.TotalCount.Should().Be(5);
        }
    }
}
