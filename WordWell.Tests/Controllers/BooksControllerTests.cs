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
    /// Unit tests for the BooksController class
    /// These tests verify that the BooksController works correctly
    /// </summary>
    public class BooksControllerTests
    {
        private readonly Mock<IBookRepository> _mockBookRepository;
        private readonly Mock<ILogger<BooksController>> _mockLogger;
        private readonly BooksController _booksController;

        public BooksControllerTests()
        {
            _mockBookRepository = new Mock<IBookRepository>();
            _mockLogger = MockLoggerHelper.CreateMockLogger<BooksController>();
            _booksController = new BooksController(_mockBookRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public void GetBooks_WithNoFilters_ShouldReturnAllBooks()
        {
            // Arrange
            var books = TestDataBuilder.CreateTestBooks();
            var pagedResult = TestDataBuilder.CreatePagedResult(books, books.Count, 1, 10);

            _mockBookRepository.Setup(x => x.GetBooksWithFilter(It.IsAny<BookFilterRequest>()))
                .Returns(pagedResult);

            // Act
            var result = _booksController.GetBooks();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<PagedResult<Book>>();
        }

        [Fact]
        public void GetBooks_WithFilters_ShouldReturnFilteredBooks()
        {
            // Arrange
            var books = TestDataBuilder.CreateTestBooks();
            var filteredBooks = books.Where(b => b.Author.Contains("John")).ToList();
            var pagedResult = TestDataBuilder.CreatePagedResult(filteredBooks, filteredBooks.Count, 1, 10);

            _mockBookRepository.Setup(x => x.GetBooksWithFilter(It.IsAny<BookFilterRequest>()))
                .Returns(pagedResult);

            // Act
            var result = _booksController.GetBooks(author: "John");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetBooks_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockBookRepository.Setup(x => x.GetBooksWithFilter(It.IsAny<BookFilterRequest>()))
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.GetBooks();

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
            objectResult.Value.Should().Be("An error occurred while processing your request");
        }

        [Fact]
        public void SearchBooksByAuthor_WithValidAuthor_ShouldReturnMatchingBooks()
        {
            // Arrange
            var books = TestDataBuilder.CreateTestBooks();
            var searchResults = books.Where(b => b.Author.Contains("John")).ToList();

            _mockBookRepository.Setup(x => x.GetAllBooks()).Returns(books);

            // Act
            var result = _booksController.SearchBooksByAuthor("John");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<Book>>();
        }

        [Fact]
        public void SearchBooksByAuthor_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockBookRepository.Setup(x => x.GetAllBooks())
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.SearchBooksByAuthor("John");

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void SearchBooksByPublisher_WithValidPublisher_ShouldReturnMatchingBooks()
        {
            // Arrange
            var books = TestDataBuilder.CreateTestBooks();
            var searchResults = books.Where(b => b.Publisher.Contains("Adventure")).ToList();

            _mockBookRepository.Setup(x => x.GetAllBooks()).Returns(books);

            // Act
            var result = _booksController.SearchBooksByPublisher("Adventure");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<Book>>();
        }

        [Fact]
        public void SearchBooksByPublisher_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockBookRepository.Setup(x => x.GetAllBooks())
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.SearchBooksByPublisher("Adventure");

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void SearchBooksByTitle_WithValidTitle_ShouldReturnMatchingBooks()
        {
            // Arrange
            var books = TestDataBuilder.CreateTestBooks();
            var searchResults = books.Where(b => b.Title.Contains("Adventure")).ToList();

            _mockBookRepository.Setup(x => x.GetAllBooks()).Returns(books);

            // Act
            var result = _booksController.SearchBooksByTitle("Adventure");

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<List<Book>>();
        }

        [Fact]
        public void SearchBooksByTitle_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockBookRepository.Setup(x => x.GetAllBooks())
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.SearchBooksByTitle("Adventure");

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void GetBookById_WithValidId_ShouldReturnBook()
        {
            // Arrange
            var bookId = "1";
            var book = TestDataBuilder.CreateBook(bookId, "Test Book", "Test Author", "Test Description", "Fiction", "Test Publisher", 2023);

            _mockBookRepository.Setup(x => x.GetBookById(bookId)).Returns(book);

            // Act
            var result = _booksController.GetBookById(bookId);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<Book>();
        }

        [Fact]
        public void GetBookById_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var bookId = "999";

            _mockBookRepository.Setup(x => x.GetBookById(bookId)).Returns((Book?)null);

            // Act
            var result = _booksController.GetBookById(bookId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be($"Book with ID {bookId} not found.");
        }

        [Fact]
        public void GetBookById_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var bookId = "1";

            _mockBookRepository.Setup(x => x.GetBookById(bookId))
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.GetBookById(bookId);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void CreateBook_WithValidBook_ShouldReturnCreated()
        {
            // Arrange
            var book = TestDataBuilder.CreateBook("6", "New Book", "New Author", "New Description", "Fiction", "New Publisher", 2024);

            _mockBookRepository.Setup(x => x.GetBookById(book.Id)).Returns((Book?)null);
            _mockBookRepository.Setup(x => x.AddBook(It.IsAny<Book>()));

            // Act
            var result = _booksController.CreateBook(book);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            createdResult!.Value.Should().BeOfType<Book>();
        }

        [Fact]
        public void CreateBook_WithExistingId_ShouldReturnConflict()
        {
            // Arrange
            var book = TestDataBuilder.CreateBook("1", "New Book", "New Author", "New Description", "Fiction", "New Publisher", 2024);
            var existingBook = TestDataBuilder.CreateBook("1", "Existing Book", "Existing Author", "Existing Description", "Fiction", "Existing Publisher", 2023);

            _mockBookRepository.Setup(x => x.GetBookById(book.Id)).Returns(existingBook);

            // Act
            var result = _booksController.CreateBook(book);

            // Assert
            result.Should().BeOfType<ConflictObjectResult>();
            var conflictResult = result as ConflictObjectResult;
            conflictResult!.Value.Should().Be($"Book with ID {book.Id} already exists.");
        }

        [Fact]
        public void CreateBook_WithEmptyTitle_ShouldReturnBadRequest()
        {
            // Arrange
            var book = TestDataBuilder.CreateBook("6", "", "New Author", "New Description", "Fiction", "New Publisher", 2024);

            // Act
            var result = _booksController.CreateBook(book);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().Be("ID and Title are required.");
        }

        [Fact]
        public void CreateBook_WithEmptyId_ShouldReturnBadRequest()
        {
            // Arrange
            var book = TestDataBuilder.CreateBook("", "New Book", "New Author", "New Description", "Fiction", "New Publisher", 2024);

            // Act
            var result = _booksController.CreateBook(book);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().Be("ID and Title are required.");
        }

        [Fact]
        public void CreateBook_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var book = TestDataBuilder.CreateBook("6", "New Book", "New Author", "New Description", "Fiction", "New Publisher", 2024);

            _mockBookRepository.Setup(x => x.GetBookById(book.Id))
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.CreateBook(book);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void UpdateBook_WithValidBook_ShouldReturnOk()
        {
            // Arrange
            var bookId = "1";
            var book = TestDataBuilder.CreateBook(bookId, "Updated Book", "Updated Author", "Updated Description", "Fiction", "Updated Publisher", 2024);

            _mockBookRepository.Setup(x => x.UpdateBook(bookId, book)).Returns(true);

            // Act
            var result = _booksController.UpdateBook(bookId, book);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeOfType<Book>();
        }

        [Fact]
        public void UpdateBook_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var bookId = "999";
            var book = TestDataBuilder.CreateBook(bookId, "Updated Book", "Updated Author", "Updated Description", "Fiction", "Updated Publisher", 2024);

            _mockBookRepository.Setup(x => x.UpdateBook(bookId, book)).Returns(false);

            // Act
            var result = _booksController.UpdateBook(bookId, book);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be($"Book with ID {bookId} not found.");
        }

        [Fact]
        public void UpdateBook_WithEmptyTitle_ShouldReturnBadRequest()
        {
            // Arrange
            var bookId = "1";
            var book = TestDataBuilder.CreateBook(bookId, "", "Updated Author", "Updated Description", "Fiction", "Updated Publisher", 2024);

            // Act
            var result = _booksController.UpdateBook(bookId, book);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult!.Value.Should().Be("Title is required.");
        }

        [Fact]
        public void UpdateBook_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var bookId = "1";
            var book = TestDataBuilder.CreateBook(bookId, "Updated Book", "Updated Author", "Updated Description", "Fiction", "Updated Publisher", 2024);

            _mockBookRepository.Setup(x => x.UpdateBook(bookId, book))
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.UpdateBook(bookId, book);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }

        [Fact]
        public void DeleteBook_WithValidId_ShouldReturnNoContent()
        {
            // Arrange
            var bookId = "1";

            _mockBookRepository.Setup(x => x.DeleteBook(bookId)).Returns(true);

            // Act
            var result = _booksController.DeleteBook(bookId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public void DeleteBook_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var bookId = "999";

            _mockBookRepository.Setup(x => x.DeleteBook(bookId)).Returns(false);

            // Act
            var result = _booksController.DeleteBook(bookId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be($"Book with ID {bookId} not found.");
        }

        [Fact]
        public void DeleteBook_WithException_ShouldReturnInternalServerError()
        {
            // Arrange
            var bookId = "1";

            _mockBookRepository.Setup(x => x.DeleteBook(bookId))
                .Throws(new Exception("Database error"));

            // Act
            var result = _booksController.DeleteBook(bookId);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }
    }
}
