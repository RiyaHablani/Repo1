using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Models
{
    /// <summary>
    /// Unit tests for the User model class
    /// These tests verify that the User model works correctly
    /// </summary>
    public class UserTests
    {
        [Fact]
        public void User_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var user = new User();

            // Assert
            user.Id.Should().Be(0);
            user.Username.Should().Be(string.Empty);
            user.Email.Should().Be(string.Empty);
            user.Role.Should().Be(string.Empty);
        }

        [Fact]
        public void User_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var id = 1;
            var username = "testuser";
            var email = "test@example.com";
            var role = "Admin";

            // Act
            var user = new User
            {
                Id = id,
                Username = username,
                Email = email,
                Role = role
            };

            // Assert
            user.Id.Should().Be(id);
            user.Username.Should().Be(username);
            user.Email.Should().Be(email);
            user.Role.Should().Be(role);
        }

        [Fact]
        public void User_ShouldBeCreatedWithTestDataBuilder()
        {
            // Arrange & Act
            var user = TestDataBuilder.CreateUser();

            // Assert
            user.Should().NotBeNull();
            user.Id.Should().Be(1);
            user.Username.Should().Be("testuser");
            user.Email.Should().Be("test@example.com");
            user.Role.Should().Be("Standard User");
        }

        [Fact]
        public void User_ShouldBeCreatedWithCustomValues()
        {
            // Arrange
            var id = 999;
            var username = "customuser";
            var email = "custom@example.com";
            var role = "Author";

            // Act
            var user = TestDataBuilder.CreateUser(id, username, email, role);

            // Assert
            user.Id.Should().Be(id);
            user.Username.Should().Be(username);
            user.Email.Should().Be(email);
            user.Role.Should().Be(role);
        }

        [Theory]
        [InlineData(1, "user1", "user1@test.com", "Admin")]
        [InlineData(2, "user2", "user2@test.com", "Author")]
        [InlineData(3, "user3", "user3@test.com", "Standard User")]
        public void User_ShouldHandleDifferentValues(int id, string username, string email, string role)
        {
            // Arrange & Act
            var user = TestDataBuilder.CreateUser(id, username, email, role);

            // Assert
            user.Id.Should().Be(id);
            user.Username.Should().Be(username);
            user.Email.Should().Be(email);
            user.Role.Should().Be(role);
        }
    }
}
