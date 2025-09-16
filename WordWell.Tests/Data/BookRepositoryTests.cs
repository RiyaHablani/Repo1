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
    /// Unit tests for the BookRepository class
    /// These tests verify that the BookRepository works correctly with EF Core
    /// </summary>
    public class BookRepositoryTests : IDisposable
    {
        private readonly Mock<ILogger<BookRepository>> _mockLogger;
        private readonly WordWellDbContext _context;
        private readonly BookRepository _bookRepository;

        public BookRepositoryTests()
        {
            _mockLogger = MockLoggerHelper.CreateMockLogger<BookRepository>();
            
            // Create in-memory database for testing
            var options = new DbContextOptionsBuilder<WordWellDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new WordWellDbContext(options);
            _bookRepository = new BookRepository(_context, _mockLogger.Object);
            
            // Seed test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            var testBooks = new List<Book>
            {
                new Book { Id = "1", Title = "The Great Adventure", Author = "John Doe", Description = "An exciting adventure story", Genre = "Fiction", Publisher = "Adventure Press", PublicationYear = 2023, AuthorId = 1 },
                new Book { Id = "2", Title = "Science and Technology", Author = "Jane Smith", Description = "A comprehensive guide to modern science", Genre = "Non-Fiction", Publisher = "Science Books", PublicationYear = 2022, AuthorId = 2 },
                new Book { Id = "3", Title = "Mystery of the Lost City", Author = "Bob Johnson", Description = "A thrilling mystery novel", Genre = "Mystery", Publisher = "Mystery House", PublicationYear = 2023, AuthorId = 1 },
                new Book { Id = "4", Title = "Programming Fundamentals", Author = "Alice Brown", Description = "Learn programming from scratch", Genre = "Educational", Publisher = "Tech Press", PublicationYear = 2024, AuthorId = 2 },
                new Book { Id = "5", Title = "Love and Life", Author = "Charlie Wilson", Description = "A romantic story about life", Genre = "Romance", Publisher = "Romance Books", PublicationYear = 2023, AuthorId = 1 }
            };

            _context.Books.AddRange(testBooks);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        [Fact]
        public void GetAllBooks_ShouldReturnAllBooks()
        {
            // Act
            var books = _bookRepository.GetAllBooks();

            // Assert
            books.Should().NotBeNull();
            books.Should().HaveCount(5); // Based on the static data in BookRepository
            books.Should().Contain(b => b.Title == "The Great Adventure");
            books.Should().Contain(b => b.Title == "Science and Technology");
            books.Should().Contain(b => b.Title == "Mystery of the Lost City");
            books.Should().Contain(b => b.Title == "Programming Fundamentals");
            books.Should().Contain(b => b.Title == "Love and Life");
        }

        [Fact]
        public void GetBookById_WithValidId_ShouldReturnBook()
        {
            // Arrange
            var validId = "1";

            // Act
            var book = _bookRepository.GetBookById(validId);

            // Assert
            book.Should().NotBeNull();
            book!.Id.Should().Be(validId);
            book.Title.Should().Be("The Great Adventure");
            book.Author.Should().Be("John Smith");
            book.Genre.Should().Be("Fiction");
        }

        [Fact]
        public void GetBookById_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var invalidId = "999";

            // Act
            var book = _bookRepository.GetBookById(invalidId);

            // Assert
            book.Should().BeNull();
        }

        [Fact]
        public void AddBook_WithValidBook_ShouldAddBook()
        {
            // Arrange
            var newBook = TestDataBuilder.CreateBook("6", "New Book", "New Author", "New Description", "New Genre", "New Publisher", 2024);

            // Act
            _bookRepository.AddBook(newBook);

            // Assert
            var addedBook = _bookRepository.GetBookById("6");
            addedBook.Should().NotBeNull();
            addedBook!.Title.Should().Be("New Book");
            addedBook.Author.Should().Be("New Author");
        }

        [Fact]
        public void UpdateBook_WithValidId_ShouldUpdateBook()
        {
            // Arrange
            var bookId = "1";
            var updatedBook = TestDataBuilder.CreateBook(bookId, "Updated Title", "Updated Author", "Updated Description", "Updated Genre", "Updated Publisher", 2024);

            // Act
            var result = _bookRepository.UpdateBook(bookId, updatedBook);

            // Assert
            result.Should().BeTrue();
            var book = _bookRepository.GetBookById(bookId);
            book.Should().NotBeNull();
            book!.Title.Should().Be("Updated Title");
            book.Author.Should().Be("Updated Author");
        }

        [Fact]
        public void UpdateBook_WithInvalidId_ShouldReturnFalse()
        {
            // Arrange
            var invalidId = "999";
            var updatedBook = TestDataBuilder.CreateBook(invalidId, "Updated Title", "Updated Author", "Updated Description", "Updated Genre", "Updated Publisher", 2024);

            // Act
            var result = _bookRepository.UpdateBook(invalidId, updatedBook);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void DeleteBook_WithValidId_ShouldDeleteBook()
        {
            // Arrange
            var bookId = "1";

            // Act
            var result = _bookRepository.DeleteBook(bookId);

            // Assert
            result.Should().BeTrue();
            var book = _bookRepository.GetBookById(bookId);
            book.Should().BeNull();
        }

        [Fact]
        public void DeleteBook_WithInvalidId_ShouldReturnFalse()
        {
            // Arrange
            var invalidId = "999";

            // Act
            var result = _bookRepository.DeleteBook(invalidId);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void GetBooksWithFilter_WithNoFilters_ShouldReturnAllBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest();

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.TotalCount.Should().Be(5);
            result.PageNumber.Should().Be(1);
            result.PageSize.Should().Be(10);
        }

        [Fact]
        public void GetBooksWithFilter_WithIdFilter_ShouldReturnMatchingBook()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(id: "1");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Id.Should().Be("1");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithTitleFilter_ShouldReturnMatchingBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(title: "Adventure");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Title.Should().Contain("Adventure");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithAuthorFilter_ShouldReturnMatchingBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(author: "John");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Author.Should().Contain("John");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithGenreFilter_ShouldReturnMatchingBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(genre: "Fiction");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Genre.Should().Be("Fiction");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithPublisherFilter_ShouldReturnMatchingBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(publisher: "Adventure");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().Publisher.Should().Contain("Adventure");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithPublicationYearFilter_ShouldReturnMatchingBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(publicationYear: 2020);

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().PublicationYear.Should().Be(2020);
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public void GetBooksWithFilter_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(pageNumber: 2, pageSize: 2);

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(2);
            result.TotalCount.Should().Be(5);
            result.PageNumber.Should().Be(2);
            result.PageSize.Should().Be(2);
        }

        [Fact]
        public void GetBooksWithFilter_WithSorting_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "title", sortOrder: "desc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInDescendingOrder(b => b.Title);
        }

        [Fact]
        public void GetBooksWithFilter_WithSortingById_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "id", sortOrder: "asc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(b => b.Id);
        }

        [Fact]
        public void GetBooksWithFilter_WithSortingByAuthor_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "author", sortOrder: "desc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInDescendingOrder(b => b.Author);
        }

        [Fact]
        public void GetBooksWithFilter_WithSortingByGenre_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "genre", sortOrder: "asc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(b => b.Genre);
        }

        [Fact]
        public void GetBooksWithFilter_WithSortingByPublisher_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "publisher", sortOrder: "desc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInDescendingOrder(b => b.Publisher);
        }

        [Fact]
        public void GetBooksWithFilter_WithSortingByPublicationYear_ShouldReturnSortedBooks()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "publicationyear", sortOrder: "asc");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(b => b.PublicationYear);
        }

        [Fact]
        public void GetBooksWithFilter_WithInvalidSortBy_ShouldUseDefaultSorting()
        {
            // Arrange
            var filter = TestDataBuilder.CreateBookFilterRequest(sortBy: "invalid");

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.Data.Should().BeInAscendingOrder(b => b.Id);
        }

        [Fact]
        public void GetBooksWithFilter_WithEmptyFilters_ShouldReturnAllBooks()
        {
            // Arrange
            var filter = new BookFilterRequest
            {
                Id = null,
                Title = null,
                Author = null,
                Genre = null,
                Publisher = null,
                PublicationYear = null,
                PageNumber = 1,
                PageSize = 10,
                SortBy = null,
                SortOrder = "asc"
            };

            // Act
            var result = _bookRepository.GetBooksWithFilter(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(5);
            result.TotalCount.Should().Be(5);
        }
    }
}
