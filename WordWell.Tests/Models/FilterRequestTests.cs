using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Models
{
    /// <summary>
    /// Unit tests for the filter request model classes
    /// These tests verify that the filter request models work correctly
    /// </summary>
    public class PaginationRequestTests
    {
        [Fact]
        public void PaginationRequest_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var paginationRequest = new PaginationRequest();

            // Assert
            paginationRequest.PageNumber.Should().Be(1);
            paginationRequest.PageSize.Should().Be(10);
            paginationRequest.SortBy.Should().BeNull();
            paginationRequest.SortOrder.Should().Be("asc");
        }

        [Fact]
        public void PaginationRequest_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var pageNumber = 2;
            var pageSize = 20;
            var sortBy = "name";
            var sortOrder = "desc";

            // Act
            var paginationRequest = new PaginationRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            // Assert
            paginationRequest.PageNumber.Should().Be(pageNumber);
            paginationRequest.PageSize.Should().Be(pageSize);
            paginationRequest.SortBy.Should().Be(sortBy);
            paginationRequest.SortOrder.Should().Be(sortOrder);
        }
    }

    public class UserFilterRequestTests
    {
        [Fact]
        public void UserFilterRequest_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var userFilterRequest = new UserFilterRequest();

            // Assert
            userFilterRequest.Id.Should().BeNull();
            userFilterRequest.Username.Should().BeNull();
            userFilterRequest.Email.Should().BeNull();
            userFilterRequest.Role.Should().BeNull();
            userFilterRequest.PageNumber.Should().Be(1);
            userFilterRequest.PageSize.Should().Be(10);
            userFilterRequest.SortBy.Should().BeNull();
            userFilterRequest.SortOrder.Should().Be("asc");
        }

        [Fact]
        public void UserFilterRequest_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var id = 1;
            var username = "testuser";
            var email = "test@example.com";
            var role = "Admin";
            var pageNumber = 2;
            var pageSize = 20;
            var sortBy = "username";
            var sortOrder = "desc";

            // Act
            var userFilterRequest = new UserFilterRequest
            {
                Id = id,
                Username = username,
                Email = email,
                Role = role,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            // Assert
            userFilterRequest.Id.Should().Be(id);
            userFilterRequest.Username.Should().Be(username);
            userFilterRequest.Email.Should().Be(email);
            userFilterRequest.Role.Should().Be(role);
            userFilterRequest.PageNumber.Should().Be(pageNumber);
            userFilterRequest.PageSize.Should().Be(pageSize);
            userFilterRequest.SortBy.Should().Be(sortBy);
            userFilterRequest.SortOrder.Should().Be(sortOrder);
        }

        [Fact]
        public void UserFilterRequest_ShouldBeCreatedWithTestDataBuilder()
        {
            // Arrange & Act
            var userFilterRequest = TestDataBuilder.CreateUserFilterRequest();

            // Assert
            userFilterRequest.Should().NotBeNull();
            userFilterRequest.Id.Should().BeNull();
            userFilterRequest.Username.Should().BeNull();
            userFilterRequest.Email.Should().BeNull();
            userFilterRequest.Role.Should().BeNull();
            userFilterRequest.PageNumber.Should().Be(1);
            userFilterRequest.PageSize.Should().Be(10);
            userFilterRequest.SortBy.Should().BeNull();
            userFilterRequest.SortOrder.Should().Be("asc");
        }

        [Fact]
        public void UserFilterRequest_ShouldBeCreatedWithCustomValues()
        {
            // Arrange
            var id = 999;
            var username = "customuser";
            var email = "custom@example.com";
            var role = "Author";
            var pageNumber = 3;
            var pageSize = 25;
            var sortBy = "email";
            var sortOrder = "desc";

            // Act
            var userFilterRequest = TestDataBuilder.CreateUserFilterRequest(id, username, email, role, pageNumber, pageSize, sortBy, sortOrder);

            // Assert
            userFilterRequest.Id.Should().Be(id);
            userFilterRequest.Username.Should().Be(username);
            userFilterRequest.Email.Should().Be(email);
            userFilterRequest.Role.Should().Be(role);
            userFilterRequest.PageNumber.Should().Be(pageNumber);
            userFilterRequest.PageSize.Should().Be(pageSize);
            userFilterRequest.SortBy.Should().Be(sortBy);
            userFilterRequest.SortOrder.Should().Be(sortOrder);
        }
    }

    public class BookFilterRequestTests
    {
        [Fact]
        public void BookFilterRequest_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var bookFilterRequest = new BookFilterRequest();

            // Assert
            bookFilterRequest.Id.Should().BeNull();
            bookFilterRequest.Title.Should().BeNull();
            bookFilterRequest.Author.Should().BeNull();
            bookFilterRequest.Description.Should().BeNull();
            bookFilterRequest.Genre.Should().BeNull();
            bookFilterRequest.Publisher.Should().BeNull();
            bookFilterRequest.PublicationYear.Should().BeNull();
            bookFilterRequest.MinPublicationYear.Should().BeNull();
            bookFilterRequest.MaxPublicationYear.Should().BeNull();
            bookFilterRequest.PageNumber.Should().Be(1);
            bookFilterRequest.PageSize.Should().Be(10);
            bookFilterRequest.SortBy.Should().BeNull();
            bookFilterRequest.SortOrder.Should().Be("asc");
        }

        [Fact]
        public void BookFilterRequest_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var id = "1";
            var title = "Test Book";
            var author = "Test Author";
            var description = "Test Description";
            var genre = "Fiction";
            var publisher = "Test Publisher";
            var publicationYear = 2023;
            var minPublicationYear = 2020;
            var maxPublicationYear = 2025;
            var pageNumber = 2;
            var pageSize = 20;
            var sortBy = "title";
            var sortOrder = "desc";

            // Act
            var bookFilterRequest = new BookFilterRequest
            {
                Id = id,
                Title = title,
                Author = author,
                Description = description,
                Genre = genre,
                Publisher = publisher,
                PublicationYear = publicationYear,
                MinPublicationYear = minPublicationYear,
                MaxPublicationYear = maxPublicationYear,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            // Assert
            bookFilterRequest.Id.Should().Be(id);
            bookFilterRequest.Title.Should().Be(title);
            bookFilterRequest.Author.Should().Be(author);
            bookFilterRequest.Description.Should().Be(description);
            bookFilterRequest.Genre.Should().Be(genre);
            bookFilterRequest.Publisher.Should().Be(publisher);
            bookFilterRequest.PublicationYear.Should().Be(publicationYear);
            bookFilterRequest.MinPublicationYear.Should().Be(minPublicationYear);
            bookFilterRequest.MaxPublicationYear.Should().Be(maxPublicationYear);
            bookFilterRequest.PageNumber.Should().Be(pageNumber);
            bookFilterRequest.PageSize.Should().Be(pageSize);
            bookFilterRequest.SortBy.Should().Be(sortBy);
            bookFilterRequest.SortOrder.Should().Be(sortOrder);
        }

        [Fact]
        public void BookFilterRequest_ShouldBeCreatedWithTestDataBuilder()
        {
            // Arrange & Act
            var bookFilterRequest = TestDataBuilder.CreateBookFilterRequest();

            // Assert
            bookFilterRequest.Should().NotBeNull();
            bookFilterRequest.Id.Should().BeNull();
            bookFilterRequest.Title.Should().BeNull();
            bookFilterRequest.Author.Should().BeNull();
            bookFilterRequest.Genre.Should().BeNull();
            bookFilterRequest.Publisher.Should().BeNull();
            bookFilterRequest.PublicationYear.Should().BeNull();
            bookFilterRequest.PageNumber.Should().Be(1);
            bookFilterRequest.PageSize.Should().Be(10);
            bookFilterRequest.SortBy.Should().BeNull();
            bookFilterRequest.SortOrder.Should().Be("asc");
        }

        [Fact]
        public void BookFilterRequest_ShouldBeCreatedWithCustomValues()
        {
            // Arrange
            var id = "999";
            var title = "Custom Book";
            var author = "Custom Author";
            var genre = "Mystery";
            var publisher = "Custom Publisher";
            var publicationYear = 2024;
            var pageNumber = 3;
            var pageSize = 25;
            var sortBy = "author";
            var sortOrder = "desc";

            // Act
            var bookFilterRequest = TestDataBuilder.CreateBookFilterRequest(id, title, author, genre, publisher, publicationYear, pageNumber, pageSize, sortBy, sortOrder);

            // Assert
            bookFilterRequest.Id.Should().Be(id);
            bookFilterRequest.Title.Should().Be(title);
            bookFilterRequest.Author.Should().Be(author);
            bookFilterRequest.Genre.Should().Be(genre);
            bookFilterRequest.Publisher.Should().Be(publisher);
            bookFilterRequest.PublicationYear.Should().Be(publicationYear);
            bookFilterRequest.PageNumber.Should().Be(pageNumber);
            bookFilterRequest.PageSize.Should().Be(pageSize);
            bookFilterRequest.SortBy.Should().Be(sortBy);
            bookFilterRequest.SortOrder.Should().Be(sortOrder);
        }
    }
}
