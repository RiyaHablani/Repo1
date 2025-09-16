using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordWell.Data;
using WordWell.Models;

namespace WordWell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookRepository bookRepository, ILogger<BooksController> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get books with search and filtering
        /// </summary>
        /// <param name="id">Filter by book ID (partial match)</param>
        /// <param name="title">Filter by title (partial match)</param>
        /// <param name="author">Filter by author (partial match)</param>
        /// <param name="genre">Filter by genre (partial match)</param>
        /// <param name="publisher">Filter by publisher (partial match)</param>
        /// <param name="publicationYear">Filter by exact publication year</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <param name="sortBy">Sort by field (id, title, author, genre, publisher, publicationyear)</param>
        /// <param name="sortOrder">Sort order (asc or desc, default: asc)</param>
        /// <returns>Paginated and filtered list of books</returns>
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public ActionResult<PagedResult<Book>> GetBooks(
            [FromQuery] string? id = null,
            [FromQuery] string? title = null,
            [FromQuery] string? author = null,
            [FromQuery] string? genre = null,
            [FromQuery] string? publisher = null,
            [FromQuery] int? publicationYear = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = "asc")
        {
            try
            {
                _logger.LogInformation("Getting books with filters - Page: {PageNumber}, Size: {PageSize}, Author: {Author}", 
                    pageNumber, pageSize, author);

                var filter = new BookFilterRequest
                {
                    Id = id,
                    Title = title,
                    Author = author,
                    Genre = genre,
                    Publisher = publisher,
                    PublicationYear = publicationYear,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    SortBy = sortBy,
                    SortOrder = sortOrder
                };

                var result = _bookRepository.GetBooksWithFilter(filter);
                _logger.LogInformation("Successfully retrieved {Count} books", result.Data.Count);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting books");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Search books by author (partial match)
        /// </summary>
        /// <param name="author">Author name to search for</param>
        /// <returns>List of books containing the author name</returns>
        [HttpGet("search/author")]
        public ActionResult<List<Book>> SearchBooksByAuthor([FromQuery] string author)
        {
            try
            {
                _logger.LogInformation("Searching books by author: {Author}", author);
                var books = _bookRepository.GetAllBooks();
                var searchResults = books.Where(b => b.Author.ToLower().Contains(author.ToLower())).ToList();
                _logger.LogInformation("Found {Count} books by author: {Author}", searchResults.Count, author);
                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching books by author");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Search books by publisher (partial match)
        /// </summary>
        /// <param name="publisher">Publisher name to search for</param>
        /// <returns>List of books containing the publisher name</returns>
        [HttpGet("search/publisher")]
        public ActionResult<List<Book>> SearchBooksByPublisher([FromQuery] string publisher)
        {
            try
            {
                _logger.LogInformation("Searching books by publisher: {Publisher}", publisher);
                var books = _bookRepository.GetAllBooks();
                var searchResults = books.Where(b => b.Publisher.ToLower().Contains(publisher.ToLower())).ToList();
                _logger.LogInformation("Found {Count} books by publisher: {Publisher}", searchResults.Count, publisher);
                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching books by publisher");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Search books by title (partial match)
        /// </summary>
        /// <param name="title">Title to search for</param>
        /// <returns>List of books containing the title</returns>
        [HttpGet("search/title")]
        public ActionResult<List<Book>> SearchBooksByTitle([FromQuery] string title)
        {
            try
            {
                _logger.LogInformation("Searching books by title: {Title}", title);
                var books = _bookRepository.GetAllBooks();
                var searchResults = books.Where(b => b.Title.ToLower().Contains(title.ToLower())).ToList();
                _logger.LogInformation("Found {Count} books by title: {Title}", searchResults.Count, title);
                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching books by title");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }


        // GET: api/books/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public ActionResult<Book> GetBookById(string id)
        {
            try
            {
                _logger.LogInformation("Getting book by ID: {Id}", id);
                var book = _bookRepository.GetBookById(id);
                if (book == null)
                {
                    _logger.LogWarning("Book not found with ID: {Id}", id);
                    return NotFound($"Book with ID {id} not found.");
                }
                _logger.LogInformation("Successfully retrieved book with ID: {Id}", id);
                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting book with ID: {Id}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        // POST: api/books
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<Book> CreateBook([FromBody] Book book)
        {
            try
            {
                _logger.LogInformation("Creating new book with ID: {Id}, Title: {Title}", book.Id, book.Title);
                
                if (string.IsNullOrEmpty(book.Id) || string.IsNullOrEmpty(book.Title))
                {
                    _logger.LogWarning("Validation failed: ID and Title are required");
                    return BadRequest("ID and Title are required.");
                }

                var existingBook = _bookRepository.GetBookById(book.Id);
                if (existingBook != null)
                {
                    _logger.LogWarning("Book creation failed: Book with ID {Id} already exists", book.Id);
                    return Conflict($"Book with ID {book.Id} already exists.");
                }

                _bookRepository.AddBook(book);
                _logger.LogInformation("Successfully created book with ID: {Id}", book.Id);
                return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating book");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        // PUT: api/books/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<Book> UpdateBook(string id, [FromBody] Book book)
        {
            try
            {
                _logger.LogInformation("Updating book with ID: {Id}", id);
                
                if (string.IsNullOrEmpty(book.Title))
                {
                    _logger.LogWarning("Validation failed: Title is required for book update");
                    return BadRequest("Title is required.");
                }

                var success = _bookRepository.UpdateBook(id, book);
                if (!success)
                {
                    _logger.LogWarning("Book update failed: Book with ID {Id} not found", id);
                    return NotFound($"Book with ID {id} not found.");
                }

                _logger.LogInformation("Successfully updated book with ID: {Id}", id);
                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating book with ID: {Id}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        // DELETE: api/books/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult DeleteBook(string id)
        {
            try
            {
                _logger.LogInformation("Deleting book with ID: {Id}", id);
                
                var success = _bookRepository.DeleteBook(id);
                if (!success)
                {
                    _logger.LogWarning("Book deletion failed: Book with ID {Id} not found", id);
                    return NotFound($"Book with ID {id} not found.");
                }

                _logger.LogInformation("Successfully deleted book with ID: {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting book with ID: {Id}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }
}
