using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Models
{
    /// <summary>
    /// Unit tests for the Book model class
    /// These tests verify that the Book model works correctly
    /// </summary>
    public class BookTests
    {
        [Fact]
        public void Book_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var book = new Book();

            // Assert
            book.Id.Should().Be(string.Empty);
            book.Title.Should().Be(string.Empty);
            book.Author.Should().Be(string.Empty);
            book.Description.Should().Be(string.Empty);
            book.Genre.Should().Be(string.Empty);
            book.Publisher.Should().Be(string.Empty);
            book.PublicationYear.Should().Be(0);
        }

        [Fact]
        public void Book_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var id = "1";
            var title = "Test Book";
            var author = "Test Author";
            var description = "Test Description";
            var genre = "Fiction";
            var publisher = "Test Publisher";
            var publicationYear = 2023;

            // Act
            var book = new Book
            {
                Id = id,
                Title = title,
                Author = author,
                Description = description,
                Genre = genre,
                Publisher = publisher,
                PublicationYear = publicationYear
            };

            // Assert
            book.Id.Should().Be(id);
            book.Title.Should().Be(title);
            book.Author.Should().Be(author);
            book.Description.Should().Be(description);
            book.Genre.Should().Be(genre);
            book.Publisher.Should().Be(publisher);
            book.PublicationYear.Should().Be(publicationYear);
        }

        [Fact]
        public void Book_ShouldBeCreatedWithTestDataBuilder()
        {
            // Arrange & Act
            var book = TestDataBuilder.CreateBook();

            // Assert
            book.Should().NotBeNull();
            book.Id.Should().Be("1");
            book.Title.Should().Be("Test Book");
            book.Author.Should().Be("Test Author");
            book.Description.Should().Be("Test Description");
            book.Genre.Should().Be("Fiction");
            book.Publisher.Should().Be("Test Publisher");
            book.PublicationYear.Should().Be(2023);
        }

        [Fact]
        public void Book_ShouldBeCreatedWithCustomValues()
        {
            // Arrange
            var id = "999";
            var title = "Custom Book";
            var author = "Custom Author";
            var description = "Custom Description";
            var genre = "Mystery";
            var publisher = "Custom Publisher";
            var publicationYear = 2024;

            // Act
            var book = TestDataBuilder.CreateBook(id, title, author, description, genre, publisher, publicationYear);

            // Assert
            book.Id.Should().Be(id);
            book.Title.Should().Be(title);
            book.Author.Should().Be(author);
            book.Description.Should().Be(description);
            book.Genre.Should().Be(genre);
            book.Publisher.Should().Be(publisher);
            book.PublicationYear.Should().Be(publicationYear);
        }

        [Theory]
        [InlineData("1", "Book 1", "Author 1", "Description 1", "Fiction", "Publisher 1", 2020)]
        [InlineData("2", "Book 2", "Author 2", "Description 2", "Non-Fiction", "Publisher 2", 2021)]
        [InlineData("3", "Book 3", "Author 3", "Description 3", "Mystery", "Publisher 3", 2022)]
        public void Book_ShouldHandleDifferentValues(string id, string title, string author, string description, string genre, string publisher, int publicationYear)
        {
            // Arrange & Act
            var book = TestDataBuilder.CreateBook(id, title, author, description, genre, publisher, publicationYear);

            // Assert
            book.Id.Should().Be(id);
            book.Title.Should().Be(title);
            book.Author.Should().Be(author);
            book.Description.Should().Be(description);
            book.Genre.Should().Be(genre);
            book.Publisher.Should().Be(publisher);
            book.PublicationYear.Should().Be(publicationYear);
        }
    }
}
